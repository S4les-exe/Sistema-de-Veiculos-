namespace SistemasVeiculosMVC.Models
{
    public class Carro : Veiculo
    {
        public Carro() {}

        public Carro(string ModeloConstrutor, int AnoConstrutor) : base (ModeloConstrutor, AnoConstrutor){}

        public override double CalcularRevisao()
        {
            return Custo = 500;
        }
    }
}