namespace BancoModelo.Domain
{
    public class ContaEspecial : Conta
    {
        public decimal Limite { get; private set; }

        public ContaEspecial(Cliente titular, long numero, decimal limite)
            : base(titular, numero)
        {
            Limite = limite;
        }

        public ContaEspecial(Cliente titular, decimal saldo, long numero, decimal limite)
            : base(titular, saldo, numero)
        {
            Limite = limite;
        }

        public override bool Sacar(decimal valor)
        {
            if (valor <= 0)
                return false;

            decimal totalDebito = valor + TarifaSaque;

            if (Saldo + Limite < totalDebito)
                return false;

            Saldo -= totalDebito;
            return true;
        }
    }
}
