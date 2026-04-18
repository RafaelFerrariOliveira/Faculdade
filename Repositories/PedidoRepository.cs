using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Estudante
{
    public class PedidoRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Adicionar(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            _context.SaveChanges();
        }

        public List<Pedido> ListarComItens()
        {
            return _context.Pedidos
                .Include(p => p.Itens)
                .OrderBy(p => p.Id)
                .ToList();
                 
        }

        public int CalcularTotalItens(int pedidoId)
        {
            return _context.ItemPedidos
                .Where(i => i.PedidoId == pedidoId)
                .Sum(i => i.Quantidade);
        }
    }
}