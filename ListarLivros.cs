using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ListarLivros
    {
        public static void Lis_L()
        {
            Console.Clear();

            if (Program.livros.Count == 0)
            {
                while (true)
                {
                    Console.WriteLine("Nenhum livro cadastrado.");
                    Console.WriteLine("Deseja cadastrar um livro agora? ");
                    Console.WriteLine("1 - Sim! ");
                    Console.WriteLine("2 - Não! ");

                    string opcao = Console.ReadLine();

                    if (opcao == "1")
                    {
                        Console.Clear();
                        CadastrarLivro.Cad_L();
                        return;
                    }
                    else if (opcao == "2")
                    {
                        Console.Clear(); return;
                    }
                    else
                    {
                        Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                        Console.WriteLine("Pressione uma tecla para continuar...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }

            }

            Console.WriteLine("Lista de livros:\n");
            // u = usuario
            for (int u = 0; u < Program.livros.Count; u++)
            {
                Console.WriteLine("Livro: " + Program.livros[u].Titulo);
            }

            Console.WriteLine("\nPressione uma tecla para voltar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}

    

