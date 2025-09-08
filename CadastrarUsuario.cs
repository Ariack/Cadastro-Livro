using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
internal class CadastrarUsuario
{
    public static void Cad_U()
    {
            
            while (true) // Loop para cadastro de usuários
            {
                Console.Clear();
                Console.WriteLine("-Cadastro de usuários- ");
                Console.WriteLine("Nome do novo usuário: ");
                string nome = Console.ReadLine();

                Usuario NU = new Usuario();
                NU.Nome = nome;
                Program.Usuarios.Add(NU);
                
                Console.Clear();
                Console.WriteLine("Novo usuário '" + NU.Nome + "' cadastrado! \n");
                Console.WriteLine("Pressione uma tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
                // Loop interno para confirmar se quer novo cadastro
                while (true)
                {
                    Console.WriteLine("Deseja fazer um novo cadastro de usuario?");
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







