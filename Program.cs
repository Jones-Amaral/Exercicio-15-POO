abstract class Pagamento
{
    public decimal valor;
    public abstract void Processar();
    public void EmitirRecibo()
    {
        System.Console.WriteLine($"Valor pago - {valor}");
        System.Console.WriteLine("Pagamento efetuado com sucesso!");
    }
    public Pagamento(decimal v) { this.valor = v; }
}
class PagamentoPix : Pagamento
{
    public override void Processar()
    {
        System.Console.WriteLine($"Pagamento por pix sendo efetuado...");
        if (valor <= 0)
            throw new ValorInvalidoException("Valor menor ou igual a zero!");
    }
    public PagamentoPix(decimal v) : base(v) { }

}
class PagamentoCartao : Pagamento
{
    public sealed override void Processar()
    {
        System.Console.WriteLine($"Pagamento por cartão sendo efetuado...");
        if (valor <= 0)
            throw new ValorInvalidoException("Valor menor ou igual a zero!");
    }
    public PagamentoCartao(decimal v) : base(v) { }
}
public class ValorInvalidoException : Exception
{
    public ValorInvalidoException(string mensagem) : base(mensagem) { }
}
class Program
{
    static void Main()
    {
        List<Pagamento> listaPagamentos = new List<Pagamento>();
        Pagamento p1, p2, p3;
        p1 = new PagamentoPix(10);
        p2 = new PagamentoCartao(-10);
        p3 = new PagamentoCartao(410);
        listaPagamentos.Add(p1);
        listaPagamentos.Add(p2);
        listaPagamentos.Add(p3);
        int count = 0;
        foreach (Pagamento p in listaPagamentos)
        {
            System.Console.WriteLine($"Pagamento {count + 1}");
            try
            {
                p.Processar();
                p.EmitirRecibo();
            }
            catch (ValorInvalidoException ex)
            {
                System.Console.WriteLine($"Erro: {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Erro: {ex.Message}");
            }
            finally
            {
                System.Console.WriteLine("Processamento Finalizado");
            }
            count++;
            System.Console.WriteLine("------------------------------");
        }
    }
}