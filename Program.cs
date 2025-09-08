using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
	class Livro
	{
		public string Titulo;
		public bool Disponivel;
	}
	//----------------//
	class Usuario
	{
		public string Nome;
		public List<Livro> LivrosEmprestado = new List<Livro>();
	}
    //----------------//
    class Program
    {
        public static List<Livro> livros = new List<Livro>();
        public static List<Usuario> Usuarios = new List<Usuario>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("|--------Biblioteca--------|");
                Console.WriteLine("|Escolha uma opção:        |");
                Console.WriteLine("|                          |");
                Console.WriteLine("|1 - Cadastrar Usuário     |");
                Console.WriteLine("|2 - Listar Usuários       |");
                Console.WriteLine("|3 - Cadastrar Livro       |");
                Console.WriteLine("|4 - Listar Livros         |");
                Console.WriteLine("|5 - Locar Livro           |");
                Console.WriteLine("|6 - Devolver Livro        |");
                Console.WriteLine("|7 - Sair                  |");
                Console.WriteLine("|--------------------------|");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": Console.Clear(); CadastrarUsuario.Cad_U(); break;
                    case "2": Console.Clear(); ListarUsuarios.Lis_U(); break;
                    case "3": Console.Clear();CadastrarLivro.Cad_L(); break;
                    case "4": Console.Clear();ListarLivros.Lis_L(); break;
                    case "5": Console.Clear();EmprestarLivro.Emp_L(); break;
                    case "6": Console.Clear();DevolverLivro.Dev_L(); break;
                    case "7": return;
                    default: Console.WriteLine("Opção inválida!"); 
                    Console.WriteLine("Pressione uma tecla para continuar...");
                    Console.ReadKey(); 
                    Console.Clear();
                    break;
                }
            }
        }
    }   
}
