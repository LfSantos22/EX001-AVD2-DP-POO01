namespace BancoModelo.Domain
{
    public class ContaCorrente : Conta
    {
        public ContaCorrente(Cliente titular, long numero)
            : base(titular, numero)
        {
        }

        public ContaCorrente(Cliente titular, decimal saldo, long numero)
            : base(titular, saldo, numero)
        {
        }
    }
}
