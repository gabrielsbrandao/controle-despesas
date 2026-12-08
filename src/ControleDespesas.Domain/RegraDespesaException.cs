namespace ControleDespesas.Domain;

public sealed class RegraDespesaException : Exception
{
    public RegraDespesaException(string mensagem) : base(mensagem)
    {
    }
}
