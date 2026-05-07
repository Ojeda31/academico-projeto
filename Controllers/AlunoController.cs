using Academico.Models;
using Academico.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers;

public class AlunoController : Controller
{
    private readonly IAlunoRepository _repository;

    public AlunoController(IAlunoRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var alunos = _repository.GetAll();
        return View(alunos);
    }

    public IActionResult Details(int id)
    {
        var aluno = _repository.GetById(id);
        if (aluno is null) return NotFound();
        return View(aluno);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Aluno aluno)
    {
        if (!ModelState.IsValid) return View(aluno);

        _repository.Add(aluno);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var aluno = _repository.GetById(id);
        if (aluno is null) return NotFound();
        return View(aluno);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Aluno aluno)
    {
        if (id != aluno.Id) return BadRequest();
        if (!ModelState.IsValid) return View(aluno);

        _repository.Update(aluno);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var aluno = _repository.GetById(id);
        if (aluno is null) return NotFound();
        return View(aluno);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _repository.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
