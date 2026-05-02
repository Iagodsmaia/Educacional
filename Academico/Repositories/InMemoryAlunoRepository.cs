using Academico.Models;

namespace Academico.Repositories
{
    public class InMemoryAlunoRepository : IAlunoRepository
    {
        private static readonly List<Aluno> alunos = new List<Aluno>();
        private static int proximoId = 1;

        public List<Aluno> GetAll()
        {
            return alunos;
        }

        public Aluno? GetById(int id)
        {
            return alunos.FirstOrDefault(a => a.AlunoID == id);
        }

        public void Add(Aluno aluno)
        {
            aluno.AlunoID = proximoId++;
            alunos.Add(aluno);
        }

        public void Update(Aluno aluno)
        {
            var alunoExistente = GetById(aluno.AlunoID);
            if (alunoExistente != null)
            {
                alunoExistente.Nome = aluno.Nome;
                alunoExistente.Email = aluno.Email;
                alunoExistente.Telefone = aluno.Telefone;
                alunoExistente.Endereco = aluno.Endereco;
                alunoExistente.Complemento = aluno.Complemento;
                alunoExistente.Bairro = aluno.Bairro;
                alunoExistente.Municipio = aluno.Municipio;
                alunoExistente.Uf = aluno.Uf;
                alunoExistente.Cep = aluno.Cep;
            }
        }

        public void Delete(int id)
        {
            var aluno = GetById(id);
            if (aluno != null)
            {
                alunos.Remove(aluno);
            }
        }

        public bool Exists(int id)
        {
            return alunos.Any(a => a.AlunoID == id);
        }
    }
}
