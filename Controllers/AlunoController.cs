using Microsoft.AspNetCore.Mvc;
using CatalogoUninove.Models;

namespace CatalogoUninove.Controllers
{
    public class AlunoController : Controller
    {
        // GET: Exibe o formulário de cadastro limpo
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        // POST: Recebe os dados do formulário e valida
        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {
            // Se as validações do Model falharem, volta para o formulário mostrando os erros
            if (!ModelState.IsValid)
            {
                return View(aluno);
            }

            // Se tudo estiver correto, manda para a tela de Confirmação levando os dados do aluno
            return View("Confirmacao", aluno);
        }
    }
}