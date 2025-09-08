using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class DevolverLivro
    {
        public static void Dev_L()
        {
            // --- Verifica se tem usuarios cadastrados ---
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
            // --- Verifica livros cadastrados---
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
                for (int idu = 0; idu < Program.Usuarios.Count; idu++)
                {
                    Console.WriteLine($"ID: {idu + 1} - {Program.Usuarios[idu].Nome}");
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

                // Pergunta se quer locar

                if (User.LivrosEmprestado.Count == 0)
                {
                    Console.WriteLine($"\nLivros do usuário '{User.Nome}': nenhum livro emprestado!");
                    Console.WriteLine("Deseja locar um livro?");
                    Console.WriteLine("1 - Sim, \n2 - Não");
                    
                    string opcaolocar = Console.ReadLine();
                    if (opcaolocar == "1")
                    {
                        Console.Clear();
                        EmprestarLivro.Emp_L();
                        return;
                    }
                    else if (opcaolocar == "2")
                    {
                        Console.Clear();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Opção inválida! Digite 1 ou 2.");
                        Console.ReadKey();
                        Console.Clear();
                        return;
                    }
                }
                // Mostra os livros do usuário e pede para devolver
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Usuários cadastrados:\n");
                    Console.WriteLine($"ID: {ID_U + 1} - {User.Nome}\n");

                    Console.WriteLine("Livros do usuário:");
                    for (int lu = 0; lu < User.LivrosEmprestado.Count; lu++)
                    {
                        Console.WriteLine($"ID: {lu + 1} - {User.LivrosEmprestado[lu].Titulo}");
                    }
                    Console.Write("\nDigite o ID do livro a devolver: ");
                    string entradaLivro = Console.ReadLine();

                    if (!int.TryParse(entradaLivro, out int idLivro) || idLivro < 1 || idLivro > User.LivrosEmprestado.Count)
                    {
                        Console.WriteLine("ID do livro inválido!");
                        Console.ReadKey();
                        continue;
                    }
                    // Devolve o livro válido
                    Livro livroSelecionado = User.LivrosEmprestado[idLivro - 1];
                    livroSelecionado.Disponivel = true;
                    User.LivrosEmprestado.Remove(livroSelecionado);

                    Console.WriteLine($"\nLivro '{livroSelecionado.Titulo}' devolvido com sucesso!");
                    // perguntar se quer devolver outro livro ---
                    if (User.LivrosEmprestado.Count > 0)
                    {
                        while (true)
                        {
                            Console.WriteLine("\nDeseja devolver mais algum livro?");
                            Console.WriteLine("1 - Sim, \n2 - Não");
                            string opcaomais = Console.ReadLine();

                            if (opcaomais == "1")
                            {
                                break;
                            }
                            else if (opcaomais == "2")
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
                    else
                    {
                        Console.WriteLine("\nO usuário não tem mais livros emprestados.");
                        Console.ReadKey();
                        Console.Clear();
                        return;
                    }
                }
              
            }
        }
    }
}










































