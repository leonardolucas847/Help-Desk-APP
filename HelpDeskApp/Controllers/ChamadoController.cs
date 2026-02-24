using Microsoft.AspNetCore.Mvc;
using HelpDeskApp.Models;
using HelpDeskApp.Repositorio;


namespace HelpDeskApp.Controllers
{

    public class ChamadoController : Controller
    {
            private readonly ListaServicos _repository;

        public ChamadoController(ListaServicos repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Criar()
        {
            var setores = _repository.ListarTodosSetores();
            ViewBag.Setores = setores;
            return View();
        }

        [HttpPost]
        public IActionResult Criar(ChamadoSetorViewModel problema)
        {
            var setores = _repository.ListarTodosSetores();
            ViewBag.Setores = setores;
            Console.WriteLine(!ModelState.IsValid);
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var erro in item.Value.Errors)
                    {
                        Console.WriteLine($"Campo: {item.Key}");
                        Console.WriteLine($"Erro: {erro.ErrorMessage}");
                    }
                }

                ViewBag.Setores = _repository.ListarTodosSetores();
                return View(problema);
            }


         
            var cham = new Chamado()
            {
                Titulo = problema.Titulo,
                Solicitante = problema.Solicitante,
                Prioridade = problema.Prioridade,
                SetorId = problema.SetorId,
            };
            _repository.Adicionar(cham);
            
            return RedirectToAction("Index");

        }

        public IActionResult Index(string filtro)
        {
            var problemas = _repository.ListarTodos();
            var setores = _repository.ListarTodosSetores();
            ViewBag.Setores = setores;

            if (!string.IsNullOrEmpty(filtro))
            {
                problemas = problemas.Where(c => c.Prioridade == filtro).ToList();
            }

            ViewBag.Filtro = filtro;
            return View(problemas);
        }

        [HttpPost]
        public IActionResult Concluir(int id, bool resolvido)
        {
            _repository.Concluir(resolvido, id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Excluir(int id)
        {
            _repository.Excluir(id);
            return RedirectToAction("Index");
        }

    }
}

