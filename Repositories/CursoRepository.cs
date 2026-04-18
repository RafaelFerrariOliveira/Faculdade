using System.Collections.Generic;
using System.Linq;

namespace Estudante
{
    public class CursoRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Adicionar(Curso c)
        {
            _context.Cursos.Add(c);
            _context.SaveChanges();
        }

        public List<Curso> Listar()
        {
            return _context.Cursos
            .OrderBy(c => c.Nome)
            .ToList();
        }

        public List<Curso> FiltrarPorCargaHoraria(int cargaHoraria)
        {
            return _context.Cursos
                .Where(c => c.CargaHoraria >= cargaHoraria)
                .ToList();
        }
    }
}