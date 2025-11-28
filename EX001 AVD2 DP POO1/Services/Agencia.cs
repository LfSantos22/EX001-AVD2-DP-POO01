using System;
using System.Collections.Generic;
using BancoModelo.Domain;

namespace BancoModelo.Services
{
    public class Agencia
    {
        private readonly List<Conta> _contas = new List<Conta>();

        public void InserirConta(Conta conta)
        {
            if (conta == null)
                throw new ArgumentNullException(nameof(conta));

            _contas.Add(conta);
        }

        public int TotalContas => _contas.Count;

        public double CalcularTotal()
        {
            decimal total = 0m;

            foreach (var conta in _contas)
            {
                total += conta.Saldo;
            }

            return (double)total;
        }
    }
}
