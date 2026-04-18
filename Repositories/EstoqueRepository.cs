using System.Collections.Generic;
using System.Linq;

namespace Estudante
{
    public class EstoqueRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

         public void Adicionar(ItemEstoque i)
        {
            _context.ItemEstoques.Add(i);
            _context.SaveChanges();
        }

        public void BaixaEstoque(int itemId, int Quantidade)
        {
            var item = _context.ItemEstoques.FirstOrDefault(i => i.Id == itemId);

            if(item == null)
                throw new Exception("Item não encontrado");
            
            if(Quantidade <= 0)
                throw new Exception("Quantidade Invalida");

            if(item.Quantidade < Quantidade)
                throw new Exception("Estoque Insuficiente");

            item.Quantidade -= Quantidade;

            _context.SaveChanges();
        }

         public List<ItemEstoque> Listar()
        {
            return _context.ItemEstoques.ToList();
        }
    }
}