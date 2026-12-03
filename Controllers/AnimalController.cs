using Microsoft.AspNetCore.Mvc;
using ProjetoCadastroMVC.Models;
using ProjetoCadastroMVC.Repository;

namespace ProjetoCadastroMVC.Controllers
{
    public class AnimalController : Controller
    {
        private readonly IAnimalRepository animalRep;

        public AnimalController(IAnimalRepository animalReposi)
        {
            animalRep = animalReposi;
        }

        public IActionResult Index()
        {
            List<Animal> listaAnimais = animalRep.BuscarTodos();
            return View(listaAnimais);
        }

        public IActionResult Criar()
        {
            ViewBag.TipoTela = "Criar";
            return View("~/Views/Animal/CriarEditar.cshtml");
        }

        public IActionResult Editar(int id)
        {
            Animal? animal = animalRep.BuscarPorId(id);
            ViewBag.TipoTela = "Editar";
            return View("~/Views/Animal/CriarEditar.cshtml", animal);
        }

        [HttpPost]
        public IActionResult Criar(Animal animal)
        {
            animalRep.Adicionar(animal);
            return RedirectToAction("Index");
        }

        /*
         * GET pra exibir, POST pra qualquer mudança de estado.
         * <form> HTML não sabe mandar outros métodos HTTP.
         * 
         * Listar / Exibir	GET
           Criar	        POST
           Editar	        POST
           Deletar	        POST
         */

        [HttpPost]
        public IActionResult Editar(Animal animal)
        {
            animalRep.Atualizar(animal);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Excluir(Animal animal)
        {
            animalRep.Excluir(animal.Id);
            return RedirectToAction("Index");
        }


    }
}