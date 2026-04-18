using System.Collections.Generic;
using System.Linq;

namespace Estudante
{
    public class ProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository()
        {
            _context = new AppDbContext();
        }

       
        public void Adicionar(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }

        
        public List<Produto> Listar()
        {
            return _context.Produtos.ToList();
        }

       
        public Produto BuscarPorId(int id)
        {
            return _context.Produtos.FirstOrDefault(p => p.Id == id);
        }

        
        public void Atualizar(Produto produto)
        {
            _context.Produtos.Update(produto);
            _context.SaveChanges();
        }

        
        public void Remover(int id)
        {
            var produto = BuscarPorId(id);
            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
            }
        }

        
        public List<Produto> ListarPorPrecoMinimo(double valorMinimo)
        {
            return _context.Produtos
                .Where(p => p.Preco > valorMinimo)
                .ToList();
        }
    }
}