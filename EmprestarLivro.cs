using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class EmprestarLivro
{
    public static void Emp_L()
    {
        Console.Clear();

        // --- Verifica se há usuários cadastrados ---
        while (Program.Usuarios.Count == 0)
        {
            Console.WriteLine("Nenhum usuário cadastrado.");
            Console.WriteLine("Deseja cadastrar um usuário agora?");
            Console.WriteLine("1 - Sim, \n2 - Não");
            
            string opcao1 = Console.ReadLine();

            if (opcao1 == "1")
            {
                Console.Clear();
                CadastrarUsuario.Cad_U(); 
            }
            else if (opcao1 == "2")
            {
                Console.Clear();
                break; 
            }
            else
            {
                Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                Console.WriteLine("Pressione uma tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        // --- Verifica livros ---
        while (Program.livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro cadastrado.");
            Console.WriteLine("Deseja cadastrar um livro agora?");
            Console.WriteLine("1 - Sim, \n2 - Não");
            
            string opcao2 = Console.ReadLine();

            if (opcao2 == "1")
            {
                Console.Clear();
                CadastrarLivro.Cad_L();
            }
            else if (opcao2 == "2")
            {
                Console.Clear();
                return; 
            }
            else
            {
                Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                Console.ReadKey();
                Console.Clear();
            }
        }
        // --- Seleção do usuário ---
        int ID_U;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Usuários cadastrados:\n");
            for (int i = 0; i < Program.Usuarios.Count; i++)
            {
                Console.WriteLine($"ID: {i + 1} - {Program.Usuarios[i].Nome}");
            }

            Console.Write("\nDigite o ID do usuário: ");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out ID_U))
            {
                Console.WriteLine("Digite apenas números!");
                Console.ReadKey();
                continue; 
            }
            if (ID_U < 1 || ID_U > Program.Usuarios.Count)
            {
                Console.WriteLine("Usuário inválido!");
                Console.ReadKey();
                continue;
            }

            ID_U -= 1;
            Usuario User = Program.Usuarios[ID_U];
            // --- Aqui checa se o usuário já tem 3 livros ---
            if (User.LivrosEmprestado.Count >= 3)
            {
                while (true)
                {
                    Console.Clear() ;
                    Console.WriteLine("Usuário já possui 3 livros emprestados!");
                    Console.WriteLine("O que deseja fazer?");
                    Console.WriteLine("1 - Devolver algum livro");
                    Console.WriteLine("2 - Sair para o menu principal");
                    string opcaoLimite = Console.ReadLine();
                    if (opcaoLimite == "1")
                    {
                        DevolverLivro.Dev_L(); // chama devolução, passando o usuário
                        break;
                    }
                    else if (opcaoLimite == "2")
                    {
                        Console.Clear();
                        return; 
                    }
                    else
                    {
                        Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                        Console.ReadKey();
                        Console.Clear();
                    }

                }
                                
            }

            break; 
        }

        Usuario UserSelecionado = Program.Usuarios[ID_U];
               

        // --- Seleção do livro ---
        int ID_L;
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Usuário: {ID_U + 1} - {UserSelecionado.Nome}\n");
            Console.WriteLine("Livros disponíveis:\n");
            for (int id = 0; id < Program.livros.Count; id++)
            {
                string status = Program.livros[id].Disponivel ? "Disponível" : "Indisponível";
                Console.WriteLine($"ID:{id + 1} - {Program.livros[id].Titulo} ({status})");
                
            }

            Console.Write("\nDigite o ID do livro: ");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out ID_L))
            {
                Console.WriteLine("Digite apenas números!");
                Console.ReadKey();
                continue;
            }
            if (ID_L < 1 || ID_L >= Program.livros.Count)
            {
                Console.WriteLine("Livro inválido!");
                Console.ReadKey();
                continue;
            }
            ID_L -= 1;

            Livro UserL = Program.livros[ID_L];
            if (!UserL.Disponivel)
            {
                Console.WriteLine("Livro não disponível!");
                Console.ReadKey();
                continue;
            }
            // Verifica se usuário já tem 3 livros
            if (UserSelecionado.LivrosEmprestado.Count >= 3)
            {
                Console.WriteLine($"\nO usuário '{UserSelecionado.Nome}' já possui 3 livros emprestados!");
                while (true)
                {
                    Console.WriteLine("Deseja devolver algum livro ou sair?");
                    Console.WriteLine("1 - Devolver livro\n2 - Sair");

                    string opcaoLimite = Console.ReadLine();
                    if (opcaoLimite == "1")
                    {
                        DevolverLivro.Dev_L(); 
                        break; 
                    }
                    else if (opcaoLimite == "2")
                    {
                        Console.Clear();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                continue; 
            }
            // --- Empréstimo válido ---

            UserL.Disponivel = false;
            UserSelecionado.LivrosEmprestado.Add(UserL);
            Console.WriteLine($"\nLivro '{UserL.Titulo}' emprestado para '{UserSelecionado.Nome}'!");
            
            // --- Pergunta se quer pegar outro livro ---
                       
            if (UserSelecionado.LivrosEmprestado.Count >= 3)
            {
                Console.WriteLine("\nO usuário já possui 3 livros emprestados!");
                while (true)
                {
                    Console.WriteLine("Deseja devolver algum livro ou sair?");
                    Console.WriteLine("1 - Devolver livro");
                    Console.WriteLine("2 - Sair");

                    string opcao3 = Console.ReadLine();

                    if (opcao3 == "1")
                    {
                        // Chama o método de devolver livro
                        DevolverLivro.Dev_L();
                        break; 
                    }
                    else if (opcao3 == "2")
                    {
                        Console.Clear();
                        return; 
                    }
                    else
                    {
                        Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
            else
            {
                // Pergunta se quer pegar outro livro
                Console.WriteLine("Deseja pegar outro livro? (1 - Sim / 2 - Não)");
                string opcao4 = Console.ReadLine();

                if (opcao4 == "1")
                {
                    continue; 
                }
                else if (opcao4 == "2")
                {
                    Console.Clear();
                    return;
                }
                else
                {
                    Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                    Console.ReadKey();
                    Console.Clear();
                }

            }
        }
    }
}