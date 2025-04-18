// Classe base para os tipos de pagamento
public abstract class Pagamento
{
    public decimal Valor { get; set; }

    // Método abstrato que será implementado nas classes filhas
    public abstract void ProcessarPagamento();
}
