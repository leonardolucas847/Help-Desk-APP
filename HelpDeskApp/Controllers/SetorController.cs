using HelpDeskApp.Models;
using HelpDeskApp.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskApp.Controllers
{
    public class SetorController : Controller
    {
        private readonly ListaServicos _repository;
        private object alert;

        public SetorController(ListaServicos repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            var problemas = _repository.ListarTodosSetores();
            return View(problemas);
        }
        public IActionResult FormEditar(int id)
        {
            var setor = _repository.BuscarPorId(id);
            if (setor == null)
            {
                return NotFound(); // Setor não encontrado
            }

            return View("Editar", setor); // Passa o setor para a view de edição
        }
        
        public IActionResult Criar()
        {
            return View(); // procura Views/Setor/Criar.cshtml
        }
        public IActionResult CriarSetor(Setor problema)
        {
            if (ModelState.IsValid)
            {
                var cham = new Setor()
                {
                    Nome = problema.Nome,
                    Localizacao = problema.Localizacao,
                };
                _repository.AdicionarSetor(cham);
            }
            return RedirectToAction("Index");

        }
        [HttpPost]
        public IActionResult Excluir(int id)
        {
            _repository.ExcluirSetor(id);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Editar(string localizacao, string nome, int id)
        {
            _repository.EditarSetor(localizacao, nome, id);
            return RedirectToAction("Index");
        }
    }
}
