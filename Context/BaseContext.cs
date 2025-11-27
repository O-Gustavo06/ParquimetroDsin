using Microsoft.EntityFrameworkCore;
using ParquimetroDsin.Entities;

namespace ParquimetroDsin.Context
{ 
    public class BaseContext : DbContext
    {
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Vaga> Vagas { get; set; }
        public DbSet<Veiculo> Veiculos { get; set; }

        public BaseContext(DbContextOptions<BaseContext> options) : base(options)
        { 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>()
                .HasKey(ticket => ticket.Id);

            modelBuilder.Entity<Usuario>()
                .HasKey(usuario => usuario.Id);
        
            modelBuilder.Entity<Vaga>()
                .HasKey(vaga => vaga.Id);
        
            modelBuilder.Entity<Veiculo>()
                .HasKey(veiculo => veiculo.Id);
        
            modelBuilder.Entity<Ticket>()
                .HasOne(ticket => ticket.Usuario)
                .WithMany(usuario => usuario.Tickets)
                .HasForeignKey(ticket => ticket.UsuarioId);

            modelBuilder.Entity<Veiculo>()
                .HasOne(veiculo => veiculo.Usuario)
                .WithMany(usuario => usuario.Veiculos)
                .HasForeignKey(veiculo => veiculo.UsuarioId);

            base.OnModelCreating(modelBuilder);
        }
    }
}




