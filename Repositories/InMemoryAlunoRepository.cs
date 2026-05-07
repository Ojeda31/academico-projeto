using Academico.Models;

namespace Academico.Repositories;

public class InMemoryAlunoRepository : IAlunoRepository
{
    private static readonly List<Aluno> _alunos = new()
    {
        new Aluno
        {
            Id = 1,
            Nome = "Ana Souza",
            Matricula = "2026001",
            Email = "ana.souza@email.com",
            Telefone = "(24) 99999-1111",
            Cep = "27200-000",
            Endereco = "Rua A, 100",
            Complemento = "Bloco 1",
            Cidade = "Volta Redonda",
            Estado = "RJ"
        }
    };

    private static int _nextId = 2;

    public IEnumerable<Aluno> GetAll() => _alunos.OrderBy(a => a.Nome).ToList();

    public Aluno? GetById(int id) => _alunos.FirstOrDefault(a => a.Id == id);

    public void Add(Aluno aluno)
    {
        aluno.Id = _nextId++;
        _alunos.Add(aluno);
    }

    public void Update(Aluno aluno)
    {
        var existing = GetById(aluno.Id);
        if (existing is null) return;

        existing.Nome = aluno.Nome;
        existing.Matricula = aluno.Matricula;
        existing.Email = aluno.Email;
        existing.Telefone = aluno.Telefone;
        existing.Cep = aluno.Cep;
        existing.Endereco = aluno.Endereco;
        existing.Complemento = aluno.Complemento;
        existing.Cidade = aluno.Cidade;
        existing.Estado = aluno.Estado;
    }

    public void Delete(int id)
    {
        var aluno = GetById(id);
        if (aluno is not null)
        {
            _alunos.Remove(aluno);
        }
    }
}
