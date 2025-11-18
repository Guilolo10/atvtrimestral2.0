using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; 

namespace atvtrismestral
{
    internal class Program
    {
        static string conexaoString = "server=localhost;user=root;password='';database=atvtrismestral";
        private static MySqlConnection conexao;

        public static void Cadastrar(MySqlConnection conexao)
            {
                Console.WriteLine("Digite o nome do paciente: ");
                string nome = Console.ReadLine();

                Console.WriteLine("Digite a idade do paciente: ");
                int idade = int.Parse(Console.ReadLine());

                Console.WriteLine("É preferencial? (s/n) ");
                string pref = Console.ReadLine().ToLower();
                bool preferencial = (pref == "s");

                string sql = "INSERT INTO pacientes (nome, idade, preferencial) VALUES (@nome, @idade, @pref)";

                MySqlCommand comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@nome", nome);
                comando.Parameters.AddWithValue("@idade", idade);
                comando.Parameters.AddWithValue("@pref", preferencial);

                comando.ExecuteNonQuery();
                Console.WriteLine("Paciente cadastrado com sucesso!");
            }

            static void Listar(MySqlConnection conexao)
            {
                string sql = "SELECT id, nome, idade, preferencial FROM pacientes ORDER BY id";

                MySqlCommand comando = new MySqlCommand(sql, conexao);
                MySqlDataReader leitor = comando.ExecuteReader();
                Console.WriteLine("Lista de pacientes:");

                while (leitor.Read())
                {                                                           //booleano é os dois pnts
                    string tipo = (bool)leitor["Preferencial"] ? "Preferencial" : "Normal";
                    Console.WriteLine($"{leitor["Id"]} - {leitor["Nome"]} ({leitor["Idade"]} anos) - {tipo}");
                                                    // gets e sets, leitor é get e o dentro do colchete é set
                }

                leitor.Close();
            }

            static void Atender(MySqlConnection conexao)
            {
                string sql = "SELECT id, nome, idade, preferencial FROM pacientes ORDER BY preferencial DESC, id LIMIT 1";

                MySqlCommand comando = new MySqlCommand(sql, conexao);
                MySqlDataReader leitor = comando.ExecuteReader();

                if (!leitor.Read())
                {
                    Console.WriteLine("Nenhum paciente na fila.");
                    return;
                }

                int id = (int)leitor["Id"];
                string nome = (string)leitor["Nome"];
                leitor.Close();

                string deleteSql = "DELETE FROM pacientes WHERE id = @id";
                MySqlCommand deleteComando = new MySqlCommand(deleteSql, conexao);
                deleteComando.Parameters.AddWithValue("@id", id);
                deleteComando.ExecuteNonQuery();

                Console.WriteLine($"Atendendo paciente: {nome}");



            }
            static void Alterar(MySqlConnection conexao)
            {
                Console.WriteLine("Digite o ID do paciente que deseja alterar: ");
                int id = int.Parse(Console.ReadLine());

                Console.WriteLine("Digite o novo nome do paciente: ");
                string nome = Console.ReadLine();

                Console.WriteLine("Digite a nova idade do paciente: ");
                int idade = int.Parse(Console.ReadLine());

                Console.WriteLine("É preferencial? (s/n) ");
                string pref = Console.ReadLine().ToLower();
                bool preferencial = (pref == "s");

                string sql = "UPDATE pacientes SET nome = @nome, idade = @idade, preferencial = @pref WHERE id = @id";

                MySqlCommand comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@nome", nome);
                comando.Parameters.AddWithValue("@idade", idade);
                comando.Parameters.AddWithValue("@pref", preferencial);
                comando.Parameters.AddWithValue("@id", id);
                int alterados = comando.ExecuteNonQuery();
            //usado para executar instruçoes SQL que não retornam resultados, tipo insert, delete e update =)

            if (alterados > 0)
                {
                    Console.WriteLine("Dados do paciente alterados com sucesso!");
                }
                else
                {
                    Console.WriteLine("Paciente não encontrado.");
                }

            }
        }
    }


