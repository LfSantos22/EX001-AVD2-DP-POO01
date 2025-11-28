using System;

namespace BancoModelo.Domain
{
    public class Cliente
    {
        public string Email { get; set; }
        public int AnoNascimento { get; private set; }
        public string Nome { get; private set; }
        public string Cpf { get; private set; }

        public Cliente(string nome, int ano, string cpf)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(nome));

            if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
                throw new ArgumentException("CPF deve ter exatamente 11 dígitos.", nameof(cpf));

            if (!long.TryParse(cpf, out _))
                throw new ArgumentException("CPF deve conter apenas números.", nameof(cpf));

            int anoAtual = DateTime.Now.Year;
            int idade = anoAtual - ano;

            if (idade < 18)
                throw new ArgumentException("O cliente deve ser maior de 18 anos.", nameof(ano));

            Nome = nome;
            AnoNascimento = ano;
            Cpf = cpf;
        }
    }
}
