// See https://aka.ms/new-console-template for more information
using ControleDeProdutos.Controllers;

Console.WriteLine("\ncadastro de produtos:\n");

//crinado um objeto da classe de controle
var produtoController = new ProdutoController();

//Executando o cadastro de produto
produtoController.CadastrarProduto();

//pausar a execução
Console.ReadKey();
