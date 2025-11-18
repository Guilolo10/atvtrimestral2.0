using MySql.Data.MySqlClient;
using System;

namespace atvtrismestral
{
    internal static class ProgramHelpers
    {

        static void Main(string[] args)
        {
            using (MySqlConnection conexao = new MySqlConnection(conexaoString)) ;
            conexao.Open();

            string opcao = "";
            while (opcao != "q")
            {
                Console.WriteLine("1- Cadastrar paciente");
                Console.WriteLine("2- Listar pacientes");
                Console.WriteLine("3- Atender paciente");
                Console.WriteLine("4- alterar dados do paciente");
                Console.WriteLine("q- Sair");
                Console.WriteLine("Escolha uma opcao: ");
                opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    Cadastrar(conexao);
                }
                else if (opcao == "2")
                {
                    Listar(conexao);
                }
                else if (opcao == "3")
                {
                    Atender(conexao);
                }
                else if (opcao == "4")
                {
                    Alterar(conexao);
                }


            }
    }
}