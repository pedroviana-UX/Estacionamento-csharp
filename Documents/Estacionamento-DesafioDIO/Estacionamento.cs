using System;
using System.Collections.Generic;

public class Estacionamento
{
    // Preço inicial cobrado 
    private decimal precoInicial;

    // Preço por hora 
    private decimal precoPorHora;

    // Lista que guarda as placas
    private List<string> veiculos = new List<string>();

    // Construtor — executado quando criamos um Estacionamento no Program.cs
    public Estacionamento(decimal precoInicial, decimal precoPorHora)
    {
        this.precoInicial = precoInicial;
        this.precoPorHora = precoPorHora;
    }

    // Método para adicionar veículo
    public void AdicionarVeiculo()
    {
        Console.WriteLine("Digite a placa do veículo para estacionar:");
        string placa = Console.ReadLine();

        veiculos.Add(placa);
        Console.WriteLine("Veículo adicionado com sucesso!");
    }

    // Método para listar veículos
    public void ListarVeiculos()
    {
        if (veiculos.Count > 0)
        {
            Console.WriteLine("Veículos estacionados:");
            foreach (var v in veiculos)
                Console.WriteLine($"- {v}");
        }
        else
        {
            Console.WriteLine("Nenhum veículo estacionado.");
        }
    }

    // Método para remover veículo
    public void RemoverVeiculo()
    {
        Console.WriteLine("Digite a placa do veículo para remover:");
        string placa = Console.ReadLine();

        if (veiculos.Contains(placa))
        {
            Console.WriteLine("Digite o número de horas que o veículo permaneceu:");
            int horas = int.Parse(Console.ReadLine());

            decimal valorTotal = precoInicial + (precoPorHora * horas);

            veiculos.Remove(placa);

            Console.WriteLine($"O veículo {placa} foi removido. Total a pagar: R${valorTotal}");
        }
        else
        {
            Console.WriteLine("Placa não encontrada.");
        }
    }
}
