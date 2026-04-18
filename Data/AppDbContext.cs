using Microsoft.EntityFrameworkCore;
namespace Estudante
{
    public class AppDbContext : DbContext
    {
        public DbSet<Estudante> Estudantes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<ItemEstoque> ItemEstoques { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItemPedidos { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseMySql("server=localhost;database=estudante;user=system_faculdade;password=123456",
        ServerVersion.AutoDetect("server=localhost;database=estudante;user=system_faculdade;password=123456"));

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Professor>()
        .HasMany(p => p.Cursos)
        .WithOne(c => c.Professores)
        .HasForeignKey(c => c.ProfessorId);
}

    

    }


}
