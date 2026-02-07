using ControleDeProdutos.Emums;
using ControleDeProdutos.Entities;
using ControleDeProdutos.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDeProdutos.Controllers
{
    /// <summary>
    /// Classe controladora para capturar os dados do produto
    /// informado pelo usuário e envia-lo para o repositório
    /// </summary>
    public class ProdutoController
    {
        public void CadastrarProduto()
        {
            //Criando um objeto da classe Produto
            var produto = new Produto();

            Console.Write("NOME DO PRODUTO......: ");
            produto.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("PREÇO................: ");
            produto.Preco = decimal.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("QUANTIDADE...........: ");
            produto.Quantidade = int.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("CATEGORIA............: ");
            produto.Categoria = Enum.Parse<Categoria>(Console.ReadLine() ?? string.Empty);

            //crinado um objeto da classe prodotosRepository
            var produtoRepository = new ProdutoRepository();
            produtoRepository.Inserir(produto);

            Console.WriteLine("\nproduto cadastrado com sucesso!");
        }
    }
}
