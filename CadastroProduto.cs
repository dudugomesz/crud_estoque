using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MySql.Data;
using MySql;
using MySql.Data.MySqlClient;

namespace CadastroProduto
{
    class Program
    {
        static string conexao = "Server=127.0.0.1;Port=3306;Database=CadastrarProduto;Uid=root;Pwd=;";


        static void Main(string[] args)
        {
            List<Produto> produtos = new List<Produto>();
            string continuar = "s";

            while (continuar.ToLower() == "s")
            {
                Console.WriteLine("=============================");
                Console.WriteLine("            MENU");
                Console.WriteLine("=============================");
                Console.WriteLine("[1] CADASTRAR PRODUTO");
                Console.WriteLine("[5] SAIR");
                Console.WriteLine("=============================");

                Console.Write("Escolha uma opção:");
                int opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Produto novoProduto = Cadastroproduto();
                        produtos.Add(novoProduto);
                        InserirProduto(novoProduto);
                        Console.WriteLine("\nProduto cadastrado com sucesso!\n");
                        break;

                    case 5:
                        continuar = "n";
                        break;
                }
            }
        }

        public static Produto Cadastroproduto()
        {
            Produto produto = new Produto();
            Console.WriteLine("=================");
            Console.WriteLine("Cadastro Produto");
            Console.WriteLine("=================");

            Console.Write("Insira o nome do produto:");
            produto.Nome = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(produto.Nome))
            {
                Console.WriteLine("Erro: nome do produto não pode estar vazio!");
                return null;
            }

            Console.Write("Insira a quantidade:");
            produto.qtd = Convert.ToInt32(Console.ReadLine());
            if (produto.qtd < 0)
            {
                Console.WriteLine("Erro: quantidade não pode ser negativa!");
                return null;
            }   



            Console.Write("Insira a categoria:");
            produto.categoria = Console.ReadLine();

            Console.Write("Insira o preço:");
            produto.preco = Console.ReadLine();

            Console.Write("\nDeseja voltar ao cadastro? (s/n): ");
            string continuar = Console.ReadLine();

            return produto;
        }

        static void InserirProduto(Produto produto)
        {
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                conn.Open();

                string queryProduto = @"INSERT INTO Produto (nome, qtd, categoria, preco)
                                                  VALUES (@nome, @qtd, @categoria, @preco);
                                                  SELECT LAST_INSERT_ID();"
                ;

                MySqlCommand cmdProduto = new MySqlCommand(queryProduto, conn);
                cmdProduto.Parameters.AddWithValue("@nome", produto.Nome);
                cmdProduto.Parameters.AddWithValue("@qtd", produto.qtd);
                cmdProduto.Parameters.AddWithValue("@categoria", produto.categoria);
                cmdProduto.Parameters.AddWithValue("@preco", produto.preco);

                int produtoID = Convert.ToInt32(cmdProduto.ExecuteScalar());
                conn.Close();
                Console.WriteLine("\nPacote cadastrado com sucesso!\n");
            }
        }
    }


    public class Produto
    {
        public string Nome { get; set; }
        public int qtd { get; set; }
        public string categoria { get; set; }
        public string preco { get; set; }
    }



}


