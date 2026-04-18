using System;
using System.Collections.Generic;



namespace Estudante
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Tarefa 01
            // using (var context = new AppDbContext())
            // {
            //     context.Database.EnsureCreated();
            // }

            // var repo = new EstudanteRepository();

            // Console.WriteLine("=== INSERINDO ESTUDANTE ===");

            // var novoEstudante = new Estudante
            // {
            //     Nome = "João Silva",
            //     Idade = 22
            // };


            // repo.Adicionar(novoEstudante);
            // Console.WriteLine("Estudante inserido com sucesso.\n");

            // Console.WriteLine("=== LISTANDO ESTUDANTES ===");

            // var lista = repo.Listar();
            // foreach (var e in lista)
            // {
            //     Console.WriteLine($"{e.Id} - {e.Nome} - {e.Idade}");
            // }

            // Console.WriteLine();

            // Console.WriteLine("=== BUSCANDO ESTUDANTE POR ID ===");

            // var estudante = repo.BuscarPorId(1);
            // if (estudante != null)
            // {
            //     Console.WriteLine($"Encontrado: {estudante.Nome} - {estudante.Idade}");
            // }
            // else
            // {
            //     Console.WriteLine("Estudante não encontrado.");
            // }

            // Console.WriteLine();

            // Console.WriteLine("=== ATUALIZANDO ESTUDANTE ===");

            // var estudanteAtualizado = new Estudante
            // {
            //     Id = 1,
            //     Nome = "Maria Oliveira",
            //     Idade = 25
            // };

            // repo.Atualizar(estudanteAtualizado);
            // Console.WriteLine("Estudante atualizado.\n");

            // Console.WriteLine("=== LISTANDO APÓS ATUALIZAÇÃO ===");

            // lista = repo.Listar();
            // foreach (var e in lista)
            // {
            //     Console.WriteLine($"{e.Id} - {e.Nome} - {e.Idade}");
            // }

            // Console.WriteLine();

            // Console.WriteLine("=== REMOVENDO ESTUDANTE ===");

          
            // Console.WriteLine("=== LISTA FINAL ===");

            // lista = repo.Listar();
            // foreach (var e in lista)
            // {
            //     Console.WriteLine($"{e.Id} - {e.Nome} - {e.Idade}");
            // }

            // Console.WriteLine("\n=== FIM DA EXECUÇÃO ===");

        
        PedidoRepository repoPedido = new PedidoRepository();

            
            Pedido pedido = new Pedido
            {
                Data = DateTime.Now
            };

            
            pedido.Itens.Add(new ItemPedido
            {
                Produto = "Notebook",
                Quantidade = 1
            });

            pedido.Itens.Add(new ItemPedido
            {
                Produto = "Mouse",
                Quantidade = 2
            });

            pedido.Itens.Add(new ItemPedido
            {
                Produto = "Teclado",
                Quantidade = 1
            });

           
            repoPedido.Adicionar(pedido);

            Console.WriteLine("Pedido inserido com sucesso!");

            
            var pedidos = repoPedido.ListarComItens();

            foreach (var p in pedidos)
            {
                Console.WriteLine($"\nPedido {p.Id} - {p.Data}");

                foreach (var item in p.Itens)
                {
                    Console.WriteLine($" - {item.Produto} | Qtd: {item.Quantidade}");
                }

                int total = repoPedido.CalcularTotalItens(p.Id);
                Console.WriteLine($"Total de itens: {total}");
            }
        }
            
           

        }
    }
