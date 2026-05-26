using System;
using System.Collections.Generic;
using System.Linq;

class Ingresso
{
    public string NomeCliente { get; set; }
    public string Filme { get; set; }
    public int NumeroPoltrona { get; set; }
    public double Valor { get; set; }
    public bool MeiaEntrada { get; set; }
}

class Program
{
    static void Main()
    {
        List<Ingresso> ingressos = new List<Ingresso>();

        int opcao = 0;

        while (opcao != 3)
        {
            Console.WriteLine("\n=== CINEMA ===");
            Console.WriteLine("1 - Cadastrar ingresso");
            Console.WriteLine("2 - Listar ingressos vendidos");
            Console.WriteLine("3 - Sair");

            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:

                    Ingresso novo = new Ingresso();

                    Console.Write("Nome do cliente: ");
                    novo.NomeCliente = Console.ReadLine();

                    Console.Write("Nome do filme: ");
                    novo.Filme = Console.ReadLine();

                    Console.Write("Número da poltrona: ");
                    novo.NumeroPoltrona = int.Parse(Console.ReadLine());

                    bool poltronaOcupada = ingressos.Any(i =>
                        i.Filme.ToLower() == novo.Filme.ToLower() &&
                        i.NumeroPoltrona == novo.NumeroPoltrona);

                    if (poltronaOcupada)
                    {
                        Console.WriteLine("Essa poltrona já foi vendida para esse filme.");
                        break;
                    }

                    Console.Write("Valor do ingresso: ");
                    novo.Valor = double.Parse(Console.ReadLine());

                    Console.Write("É meia entrada? (s/n): ");
                    string resposta = Console.ReadLine().ToLower();

                    novo.MeiaEntrada = resposta == "s";

                    ingressos.Add(novo);

                    Console.WriteLine("Ingresso cadastrado com sucesso!");
                    break;

                case 2:

                    if (ingressos.Count == 0)
                    {
                        Console.WriteLine("Nenhum ingresso vendido.");
                    }
                    else
                    {
                        foreach (Ingresso i in ingressos)
                        {
                            Console.WriteLine("\nCliente: " + i.NomeCliente);
                            Console.WriteLine("Filme: " + i.Filme);
                            Console.WriteLine("Poltrona: " + i.NumeroPoltrona);
                            Console.WriteLine("Valor: R$ " + i.Valor.ToString("F2"));
                            Console.WriteLine("Tipo: " + (i.MeiaEntrada ? "Meia" : "Inteira"));
                        }
                    }

                    break;

                case 3:
                    Console.WriteLine("Sistema encerrado.");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }
}