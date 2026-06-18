using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercícios_POO_dia_14_do_05.Models
{
    public class SistemaLoja
    {
        public List<Produto> Produtos { get; set; } = new List<Produto>();

    public void CadastrarProduto(Produto produto)
    {
        Produtos.Add(produto);
        Console.WriteLine("Produto cadastrado com sucesso.");
    }

    public void MostrarProdutos()
    {
        Console.WriteLine("Lista de produtos:");

        foreach (Produto produto in Produtos)
        {
            Console.WriteLine($"Produto: {produto.Nome} - Preço: R${produto.Preco}");
        }
    }
}
}