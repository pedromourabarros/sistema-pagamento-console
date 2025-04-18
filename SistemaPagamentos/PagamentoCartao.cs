// Classe para pagamento com cartão
public class PagamentoCartao : Pagamento
{
    public string NumeroCartao { get; set; }

    // Método para processar o pagamento com cartão
    public override void ProcessarPagamento()
    {
        Console.WriteLine($"Processando pagamento de R$ {Valor:F2} via Cartão (Número: {NumeroCartao}) na data {DateTime.Now:dd/MM/yyyy}.");
    }
}
