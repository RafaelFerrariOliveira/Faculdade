using System.Collections.Generic;
using System.Linq;

namespace Estudante
{
    public class ClienteRepository
    {
        private readonly AppDbContext _context = new AppDbContext();
        public void Adicionar(Cliente c)
        {
            bool emailJaExiste = _context.Clientes
                .Any(x => x.Email == c.Email);

            if (emailJaExiste)
            {
                throw new Exception("Já existe um cliente com esse e-mail.");
            }
            _context.Clientes.Add(c);
            _context.SaveChanges();
        }

        public List<Cliente> Listar()
        {
            return _context.Clientes.ToList();
        }

        public Estudante BuscarPorId(int id)
        {
            return _context.Estudantes.FirstOrDefault(e => e.Id == id);
        }

        public void Atualizar(Cliente cliente)
        {
            var existente = _context.Clientes.Find(cliente.Id);
            if (existente != null)
            {
                existente.Nome = cliente.Nome;
                existente.Email = cliente.Email;
                _context.SaveChanges();
            }
        }

        public void Remover(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }
        }

        

    }
}