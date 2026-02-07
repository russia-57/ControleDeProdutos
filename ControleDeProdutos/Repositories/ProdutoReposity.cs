using ControleDeProdutos.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDeProdutos.Repositories
{
    /// <summary>
    /// Repositório para acesso a banco de dados e 
    /// execução de operações com a tabela de Produto
    /// </summary>
    public class ProdutoRepository
    {
        public void Inserir(Produto produto)
        {
            //Armazenar a string de conexão do banco de dados
            var connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDAaula03;Integrated Security=True;";

            //Abrir conexão com o banco de dados
            using (var connection = new SqlConnection(connectionString))
            {
                //Escrevendo o comando SQL que será executado no banco de dados
                var query = """
                        INSERT INTO PRODUTOS(NOME, PRECO, QUANTIDADE, CATEGORIA)
                        VALUES(@NOME, @PRECO, @QUANTIDADE, @CATEGORIA)
                    """;

                //Executando o comando SQL no banco de dados
                connection.Execute(query, new
                {
                    @NOME = produto.Nome,
                    @PRECO = produto.Preco,
                    @QUANTIDADE = produto.Quantidade,
                    @CATEGORIA = produto.Categoria.ToString()
                });
            

            }
        }
    }
}
