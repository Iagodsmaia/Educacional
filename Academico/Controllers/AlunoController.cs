using Academico.Models;
using Academico.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class AlunoController : Controller
    {
        private readonly IAlunoRepository _alunoRepository;

        public AlunoController(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository;
        }

        public IActionResult Index()
        {
            var alunos = _alunoRepository.GetAll();
            return View(alunos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _alunoRepository.Add(aluno);
                return RedirectToAction(nameof(Index));
            }

            return View(aluno);
        }

        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = _alunoRepository.GetById(id.Value);
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = _alunoRepository.GetById(id.Value);
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Aluno aluno)
        {
            if (id != aluno.AlunoID || !_alunoRepository.Exists(id))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _alunoRepository.Update(aluno);
                return RedirectToAction(nameof(Index));
            }

            return View(aluno);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = _alunoRepository.GetById(id.Value);
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_alunoRepository.Exists(id))
            {
                _alunoRepository.Delete(id);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
