using GuinchoCheck.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "GuinchoCheck API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Insira o token JWT com o prefixo 'Bearer '",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        new string[] { }
    }});
});

// Configure Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configure JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    try { db.Database.ExecuteSqlRaw("ALTER TABLE usuarios DROP COLUMN perfil"); } catch { }
    try { db.Database.ExecuteSqlRaw("ALTER TABLE usuarios ADD COLUMN perfil_id INT UNSIGNED NOT NULL DEFAULT 1"); } catch { }
    try { db.Database.ExecuteSqlRaw("ALTER TABLE usuarios ADD COLUMN endereco VARCHAR(255) NULL"); } catch { }
    
    // Novas colunas de rastreamento no Atendimento
    try { db.Database.ExecuteSqlRaw("ALTER TABLE atendimentos ADD COLUMN cliente_id INT UNSIGNED NULL"); } catch { }
    try { db.Database.ExecuteSqlRaw("ALTER TABLE atendimentos ADD COLUMN hash_rastreio VARCHAR(100) NULL"); } catch { }
    try { db.Database.ExecuteSqlRaw("ALTER TABLE atendimentos ADD COLUMN lat_atual DOUBLE NULL"); } catch { }
    try { db.Database.ExecuteSqlRaw("ALTER TABLE atendimentos ADD COLUMN lng_atual DOUBLE NULL"); } catch { }

    try {
        db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS veiculos (
            id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
            usuario_id INT UNSIGNED NOT NULL,
            placa VARCHAR(10) NOT NULL,
            tipo_veiculo INT NOT NULL DEFAULT 0,
            marca VARCHAR(60) NULL,
            modelo VARCHAR(60) NULL,
            cor VARCHAR(40) NULL,
            ano SMALLINT UNSIGNED NULL,
            ativo BOOLEAN NOT NULL DEFAULT 1,
            criado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
            FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
        )");
    } catch { }

    try {
        db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS perfis_acesso (
            id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
            nome VARCHAR(50) NOT NULL,
            permissoes_json TEXT NOT NULL
        )");
    } catch { }

    try {
        db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS logs_auditoria (
            id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
            tabela_alterada VARCHAR(100) NOT NULL,
            registro_id VARCHAR(255) NOT NULL,
            acao VARCHAR(20) NOT NULL,
            usuario_id INT UNSIGNED NULL,
            valores_antigos LONGTEXT NULL,
            valores_novos LONGTEXT NULL,
            data_hora DATETIME NOT NULL
        )");
    } catch { }

    try {
        db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS logs_erros (
            id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
            mensagem TEXT NOT NULL,
            stack_trace LONGTEXT NULL,
            caminho_url VARCHAR(255) NULL,
            possivel_solucao TEXT NULL,
            data_hora DATETIME NOT NULL
        )");
    } catch { }

    try { db.Database.ExecuteSqlRaw("INSERT IGNORE INTO perfis_acesso (id, nome, permissoes_json) VALUES (1, 'Admin', '[\"*\"]')"); } catch { }
    try { db.Database.ExecuteSqlRaw("INSERT IGNORE INTO perfis_acesso (id, nome, permissoes_json) VALUES (2, 'Guincheiro', '[\"atendimentos:ler\", \"atendimentos:criar\", \"atendimentos:editar\"]')"); } catch { }
    try { db.Database.ExecuteSqlRaw("INSERT IGNORE INTO perfis_acesso (id, nome, permissoes_json) VALUES (3, 'Cliente', '[\"cliente:ler\"]')"); } catch { }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (Exception ex)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GuinchoCheck.Api.Data.AppDbContext>();
        
        var logErro = new GuinchoCheck.Api.Models.LogErro
        {
            Mensagem = ex.Message,
            StackTrace = ex.StackTrace,
            CaminhoUrl = context.Request.Path,
            PossivelSolucao = "Tente verificar os dados enviados ou contate o suporte caso o erro persista.",
            DataHora = DateTime.UtcNow
        };
        db.LogsErros.Add(logErro);
        await db.SaveChangesAsync();

        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { 
            Message = "Ocorreu um erro interno no servidor.", 
            LogId = logErro.Id 
        });
    }
});

app.MapControllers();

app.Run();
