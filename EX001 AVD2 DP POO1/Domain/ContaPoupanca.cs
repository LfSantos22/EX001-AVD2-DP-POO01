using System;

namespace BancoModelo.Domain
{
    public class ContaPoupanca : Conta
    {
        public float TaxaRendimento { get; private set; }
        public int DiaAniversario { get; private set; }
        public decimal RendimentoAcumulado { get; private set; }

        public ContaPoupanca(
            Cliente titular,
            long numero,
            float taxaRendimento,
            int diaAniversario)
            : base(titular, numero)
        {
            TaxaRendimento = taxaRendimento;
            DiaAniversario = diaAniversario;
            RendimentoAcumulado = 0m;
        }

        public void AplicarRendimentoSeAniversario()
        {
            if (DateTime.Now.Day == DiaAniversario)
            {
                decimal rendimento = Saldo * (decimal)TaxaRendimento;
                RendimentoAcumulado += rendimento;
                Saldo += rendimento;
            }
        }
    }
}
