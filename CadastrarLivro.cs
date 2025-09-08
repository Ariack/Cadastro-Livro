using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class CadastrarLivro
    {
        public static void Cad_L()
        {
            while (true) // Loop para cadastro de livro
            {
                Console.Clear();
                Console.WriteLine("-Cadastro de Livros- ");
                Console.WriteLine("Nome do novo Livro: ");
                string Livro = Console.ReadLine();

                Livro Novo_L = new Livro();
                Novo_L.Titulo = Livro;
                Novo_L.Disponivel = true;
                Program.livros.Add(Novo_L);

                Console.Clear();
                Console.WriteLine("Novo livro '" + Novo_L.Titulo + "' cadastrado! \n");
                Console.WriteLine("Pressione uma tecla para continuar...");
                Console.ReadKey();
                Console.Clear();

                // Loop interno para confirmar se quer novo cadastro
                while (true)
                {
                    Console.WriteLine("Deseja fazer um novo cadastro de livro?");
                    Console.WriteLine("1 - Sim!");
                    Console.WriteLine("2 - Não!");
                    string opcao = Console.ReadLine();

                    if (opcao == "1")
                    {
                        break;
                    }
                    else if (opcao == "2")
                    {
                        Console.Clear();
                        return;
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

        }
      
    }
}


