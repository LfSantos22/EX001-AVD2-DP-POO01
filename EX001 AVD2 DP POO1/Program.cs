using System;
using BancoModelo.Domain;
using BancoModelo.Services;

namespace BancoModelo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                var cliente = new Cliente(
                    nome: "Maria Silva",
                    ano: 1990,
                    cpf: "12345678901"
                );

                var agencia = new Agencia();

                var contaCorrente = new ContaCorrente(cliente, numero: 1001);
                var contaPoupanca = new ContaPoupanca(cliente, numero: 2001, taxaRendimento: 0.01f, diaAniversario: 10);
                var contaEspecial = new ContaEspecial(cliente, saldo: 500m, numero: 3001, limite: 1000m);

                agencia.InserirConta(contaCorrente);
                agencia.InserirConta(contaPoupanca);
                agencia.InserirConta(contaEspecial);

                contaCorrente.Depositar(200m);
                contaPoupanca.Depositar(1000m);
                contaEspecial.Sacar(200m);

                contaCorrente.Transferir(contaPoupanca, 50m);

                Console.WriteLine($"Total de contas cadastradas na agência: {agencia.TotalContas}");
                Console.WriteLine($"Total de saldos na agência: {agencia.CalcularTotal():C}");

                Console.WriteLine();
                Console.WriteLine($"Saldo Conta Corrente   ({contaCorrente.Numero}): {contaCorrente.Saldo:C}");
                Console.WriteLine($"Saldo Conta Poupança   ({contaPoupanca.Numero}): {contaPoupanca.Saldo:C}");
                Console.WriteLine($"Saldo Conta Especial   ({contaEspecial.Numero}): {contaEspecial.Saldo:C}");

                Console.WriteLine("\nPressione qualquer tecla para sair...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao executar o sistema: " + ex.Message);
                Console.ReadKey();
            }
        }
    }
}
