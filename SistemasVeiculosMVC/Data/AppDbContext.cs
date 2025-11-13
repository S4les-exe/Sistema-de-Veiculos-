using Microsoft.EntityFrameworkCore;
using SistemasVeiculosMVC.Models;

namespace SistemasVeiculosMVC.Data 
{
    public class AppDbContext : DbContext
    {
        //recebendo as opcoes de configuracao do banco 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        //recebe as opcoes de configuracoes do banco 
        
        //direciona a classe Veiculo para a TabelaVeiculo no Banco de dados
        public DbSet<Veiculo> TabelaVeiculo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Veiculo>()
            .HasDiscriminator<string>("Tipo") // vai diferenciar por meio do tipo do curso
            .HasValue<Carro>("Carro") // pega a classe tecnico e e vai jogar cadastrado como Tecnico 
            .HasValue<Moto>("Moto"); 
        }
    }
}
//BAIXAR AS BIBLIOTECAS **