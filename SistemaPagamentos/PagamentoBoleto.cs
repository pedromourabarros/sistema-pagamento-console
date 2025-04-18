// Classe para pagamento com boleto
public class PagamentoBoleto : Pagamento
{
    public string CodigoBarras { get; set; }

    // Método para processar o pagamento com boleto
    public override void ProcessarPagamento()
    {
        Console.WriteLine($"Processando pagamento de R$ {Valor:F2} via Boleto (Cod Barra: {CodigoBarras}) na data {DateTime.Now:dd/MM/yyyy}.");
    }
}
