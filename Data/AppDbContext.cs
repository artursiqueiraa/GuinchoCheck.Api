using GuinchoCheck.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GuinchoCheck.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Atendimento> Atendimentos { get; set; } = null!;
        public DbSet<ChecklistItem> ChecklistItens { get; set; } = null!;
        public DbSet<Dano> Danos { get; set; } = null!;
        public DbSet<Foto> Fotos { get; set; }
        public DbSet<Veiculo> Veiculos { get; set; } = null!;
        public DbSet<StatusLog> StatusLogs { get; set; } = null!;
        public DbSet<PerfilAcesso> PerfisAcesso { get; set; } = null!;
        public DbSet<LogAuditoria> LogsAuditoria { get; set; } = null!;
        public DbSet<LogErro> LogsErros { get; set; } = null!;

        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor? _httpContextAccessor;

        public AppDbContext(DbContextOptions<AppDbContext> options, Microsoft.AspNetCore.Http.IHttpContextAccessor? httpContextAccessor = null) : base(options) 
        { 
            _httpContextAccessor = httpContextAccessor;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditEntries = new List<LogAuditoria>();
            var entries = ChangeTracker.Entries().Where(e => e.Entity is not LogAuditoria && e.Entity is not LogErro && (e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)).ToList();

            uint? usuarioId = null;
            if (_httpContextAccessor?.HttpContext?.User?.Identity?.IsAuthenticated == true)
            {
                var email = _httpContextAccessor.HttpContext.User.Identity.Name;
                var u = await Usuarios.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
                if (u != null) usuarioId = u.Id;
            }

            foreach (var entry in entries)
            {
                var auditEntry = new LogAuditoria
                {
                    TabelaAlterada = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name,
                    Acao = entry.State.ToString(),
                    UsuarioId = usuarioId,
                    DataHora = DateTime.UtcNow
                };

                var oldValues = new System.Collections.Generic.Dictionary<string, object?>();
                var newValues = new System.Collections.Generic.Dictionary<string, object?>();

                foreach (var property in entry.Properties)
                {
                    if (property.IsTemporary) continue;
                    
                    if (entry.State == EntityState.Added)
                    {
                        newValues[property.Metadata.Name] = property.CurrentValue;
                    }
                    else if (entry.State == EntityState.Deleted)
                    {
                        oldValues[property.Metadata.Name] = property.OriginalValue;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        if (property.IsModified)
                        {
                            oldValues[property.Metadata.Name] = property.OriginalValue;
                            newValues[property.Metadata.Name] = property.CurrentValue;
                        }
                    }
                }

                if (oldValues.Count > 0) auditEntry.ValoresAntigos = System.Text.Json.JsonSerializer.Serialize(oldValues);
                if (newValues.Count > 0) auditEntry.ValoresNovos = System.Text.Json.JsonSerializer.Serialize(newValues);
                
                var pk = entry.Metadata.FindPrimaryKey();
                if (pk != null && entry.State != EntityState.Added)
                {
                    var pkValues = pk.Properties.Select(p => entry.Property(p.Name).CurrentValue).ToArray();
                    auditEntry.RegistroId = string.Join(",", pkValues);
                }

                auditEntries.Add(auditEntry);
            }

            if (auditEntries.Count > 0)
            {
                LogsAuditoria.AddRange(auditEntries);
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Atendimento>()
                .Property(a => a.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Atendimento>()
                .Property(a => a.TipoVeiculo)
                .HasConversion<string>();

            modelBuilder.Entity<Atendimento>()
                .Property(a => a.EstadoPneus)
                .HasConversion<string>();

            modelBuilder.Entity<Dano>()
                .Property(d => d.Tipo)
                .HasConversion<string>();

            modelBuilder.Entity<Dano>()
                .Property(d => d.VeiculoView)
                .HasConversion<string>();
        }
    }
}
