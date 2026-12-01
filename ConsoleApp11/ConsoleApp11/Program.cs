
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

class Program
{
    static void Main()
    {
        List<Produto> produtos = new List<Produto>
        {
            new Produto
            {
                Id = 1,
                Nome = "Notebook",
                Preco = 3500,
                Estoque = 10,
                Fornecedor = "Dell",
                CodigoInterno = "NOTE001"
            },

            new Produto
            {
                Id = 2,
                Nome = "Mouse",
                Preco = 80,
                Estoque = 50,
                Fornecedor = null,
                CodigoInterno = "MOU002"
            },

            new Produto
            {
                Id = 3,
                Nome = "Teclado",
                Preco = 150,
                Estoque = 30,
                Fornecedor = "Logitech",
                CodigoInterno = "TEC003"
            }
        };


        JsonSerializerSettings configuracoes =
            new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

        string json = JsonConvert.SerializeObject(
            produtos,
            Formatting.Indented,
            configuracoes);

        File.WriteAllText("produtos.json", json);

        Console.WriteLine("Arquivo produtos.json criado com sucesso!");


        string conteudo = File.ReadAllText("produtos.json");

        List<Produto> lista =
            JsonConvert.DeserializeObject<List<Produto>>(conteudo);

        Console.WriteLine("\nProdutos cadastrados:");

        foreach (var produto in lista)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine("ID: " + produto.Id);
            Console.WriteLine("Nome: " + produto.Nome);
            Console.WriteLine("Preço: " + produto.Preco);
            Console.WriteLine("Estoque: " + produto.Estoque);
            Console.WriteLine("Fornecedor: " + produto.Fornecedor);
        }


        Console.WriteLine("\nTestando validação:");

        string jsonInvalido = @"[
    {
        ""Id"": 4,
        ""Estoque"": 5,
        ""Fornecedor"": ""Samsung""
    }
]";

        try
        {
            List<Produto> teste =
                JsonConvert.DeserializeObject<List<Produto>>(
                    jsonInvalido);

            Console.WriteLine("JSON válido!");
        }
        catch (JsonSerializationException ex)
        {
            Console.WriteLine("Erro: campo obrigatório ausente!");
            Console.WriteLine(ex.Message);
        }



    }
}
