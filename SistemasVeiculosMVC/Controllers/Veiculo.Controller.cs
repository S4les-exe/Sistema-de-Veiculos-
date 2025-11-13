using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemasVeiculosMVC.Data;
using SistemasVeiculosMVC.Models;


namespace SistemasVeiculosMVC.Data
{
    public class VeiculoController : Controller
    {
        private readonly AppDbContext _context; //_context eh a classe de dbcontext        
        public VeiculoController(AppDbContext contextConstrutor)
        {
            _context = contextConstrutor;
        }

        // Listar 
        public async Task<IActionResult> Index()
        {
            var lista = await _context.TabelaVeiculo.ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Criar() => View();

        [HttpPost] //vai ser tipo um insert
        public async Task<IActionResult> Criar(string ModeloConstrutor, int AnoConstrutor, string TipoVeiculo)
        {
            Veiculo? novoVeiculo = null; 

            if(TipoVeiculo == "Carro")
            {
                novoVeiculo = new Carro(ModeloConstrutor, AnoConstrutor);
            }
            else if(TipoVeiculo == "Moto")
            {
                novoVeiculo= new Moto(ModeloConstrutor, AnoConstrutor);
            }
            else
            {
                return BadRequest("Tipo de Veiculo invalido!");
            }

            _context.TabelaVeiculo.Add(novoVeiculo);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        //Excluir 
        public async Task<IActionResult> Deletar(int id)
        {
            var Veiculo = await _context.TabelaVeiculo.FindAsync(id);

            if(Veiculo == null) return NotFound(); // registro nao encontrado

            _context.TabelaVeiculo.Remove(Veiculo);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}