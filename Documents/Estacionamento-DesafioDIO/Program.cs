using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("      Sistema de Estacionamento");
        Console.WriteLine("====================================");

        Console.Write("Digite o preço inicial: ");
        decimal precoInicial = decimal.Parse(Console.ReadLine());

        Console.Write("Digite o preço por hora: ");
        decimal precoPorHora = decimal.Parse(Console.ReadLine());

        // Cria o estacionamento com os preços informados
        Estacionamento estacionamento = new Estacionamento(precoInicial, precoPorHora);

        bool exibirMenu = true;

        while (exibirMenu)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("            MENU PRINCIPAL");
            Console.WriteLine("====================================");
            Console.WriteLine("1 - Adicionar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("4 - Encerrar");
            Console.WriteLine("====================================");

            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    estacionamento.AdicionarVeiculo();
                    break;

                case "2":
                    estacionamento.RemoverVeiculo();
                    break;

                case "3":
                    estacionamento.ListarVeiculos();
                    break;

                case "4":
                    Console.WriteLine("Encerrando o sistema. Até logo!");
                    exibirMenu = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

            if (exibirMenu)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}
