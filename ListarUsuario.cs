using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ListarUsuarios
    {
        public static void Lis_U()
        {
            Console.Clear();

            if (Program.Usuarios.Count == 0)
            {
                while (true)
                {
                    Console.WriteLine("Nenhum usuário cadastrado.");
                    Console.WriteLine("Deseja cadastrar um usuário agora? ");
                    Console.WriteLine("1 - Sim! ");
                    Console.WriteLine("2 - Não! ");

                    string opcao = Console.ReadLine();

                    if (opcao == "1")
                    {
                        Console.Clear();
                        CadastrarUsuario.Cad_U();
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

            Console.WriteLine("Lista de Usuários:\n");
            // u = usuario
            for (int u = 0; u < Program.Usuarios.Count; u++)
            {
                Console.WriteLine("Usuário: " + Program.Usuarios[u].Nome);
            }

            Console.WriteLine("\nPressione uma tecla para voltar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}




