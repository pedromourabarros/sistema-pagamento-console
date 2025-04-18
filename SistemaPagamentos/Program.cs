using System;

class Program
{
    static void Main(string[] args)
    {
        string opcao;

        // Loop para manter o menu até o usuário escolher sair
        do
        {
            Console.Clear();
            Menu.ExibirMenu();
            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    // Pagamento com cartão
                    Console.Write("Informe o número do cartão: ");
                    string numeroCartao = Console.ReadLine();

                    Console.Write("Informe o valor do pagamento: ");
                    decimal valorCartao = decimal.Parse(Console.ReadLine());

                    Pagamento pagamentoCartao = new PagamentoCartao
                    {
                        NumeroCartao = numeroCartao,
                        Valor = valorCartao
                    };

                    pagamentoCartao.ProcessarPagamento();
                    break;

                case "2":
                    // Pagamento com boleto
                    Console.Write("Informe o código de barras: ");
                    string codigoBarras = Console.ReadLine();

                    Console.Write("Informe o valor do pagamento: ");
                    decimal valorBoleto = decimal.Parse(Console.ReadLine());

                    Pagamento pagamentoBoleto = new PagamentoBoleto
                    {
                        CodigoBarras = codigoBarras,
                        Valor = valorBoleto
                    };

                    pagamentoBoleto.ProcessarPagamento();
                    break;

                case "3":
                    // Sai do sistema
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

            if (opcao != "3")
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcao != "3");
    }
}
