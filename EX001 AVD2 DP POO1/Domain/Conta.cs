using System;

namespace BancoModelo.Domain
{
    public class Conta
    {
        protected const decimal TarifaSaque = 0.10m;

        public long Numero { get; private set; }
        public decimal Saldo { get; protected set; }
        public Cliente Titular { get; private set; }

        public Conta(Cliente titular, long numero)
            : this(titular, 10m, numero)
        {
        }

        public Conta(Cliente titular, decimal saldo, long numero)
        {
            Titular = titular ?? throw new ArgumentNullException(nameof(titular));

            if (numero <= 999)
                throw new ArgumentException("Número da conta deve ser maior que 999.", nameof(numero));

            Numero = numero;
            Saldo = saldo;
        }

        public virtual bool Sacar(decimal valor)
        {
            if (valor <= 0)
                return false;

            decimal totalDebito = valor + TarifaSaque;

            if (Saldo < totalDebito)
                return false;

            Saldo -= totalDebito;
            return true;
        }

        public virtual void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor do depósito deve ser positivo.", nameof(valor));

            Saldo += valor;
        }

        public virtual bool Transferir(Conta destino, decimal valor)
        {
            if (destino == null)
                throw new ArgumentNullException(nameof(destino));

            if (!Sacar(valor))
                return false;

            destino.Depositar(valor);
            return true;
        }
    }
}
