namespace SistemasVeiculosMVC.Models
{
    public class Moto : Veiculo
    {
        public Moto() {}

        public Moto(string ModeloConstrutor, int AnoConstrutor) : base(ModeloConstrutor, AnoConstrutor)
        {}

        public override double CalcularRevisao()
        {
            return Custo = 300;
        }
    }
}