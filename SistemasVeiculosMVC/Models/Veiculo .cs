using System.ComponentModel.DataAnnotations;

namespace SistemasVeiculosMVC.Models
{
    public abstract class Veiculo 
    {
        public double Custo { get; set; }

        [Key]
        public int Id { get; set; }

        [Required]
        public string Modelo { get; set; } = string.Empty;
        
        [Range(1900, 2026)]
        public int Ano { get; set; }

        public Veiculo() {}

        public Veiculo(string ModeloConstrutor, int AnoConstrutor)
        {
            Modelo = ModeloConstrutor;
            Ano = AnoConstrutor; 
        }

        public abstract double CalcularRevisao();

        public void ExibirResumo()
        {
            Console.WriteLine("********Resumo Veiculo********");
            Console.WriteLine($"Modelo do Veiculo: {Modelo}");
            Console.WriteLine($"Ano: {Ano}");
        }
    }
}