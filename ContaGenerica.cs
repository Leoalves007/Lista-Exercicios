using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Exercicios01
{
    public class ContaGenerica
    {
        public string? Banco { get; set; }
        public int Agencia { get; set; }
        public int Conta { get; set; }
        private decimal Saldo { get; set; }

        public ContaGenerica(string banco, int agencia, int conta, decimal saldo)
        {
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Saldo = saldo;
        }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
            {
                Saldo += (int)valor;
                Console.WriteLine($"Depósito de R${valor} realizado com sucesso.");
            }
        }

        public void Sacar(decimal valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= (int)valor;
                Console.WriteLine($"Saque de R${valor} realizado com sucesso.");
            }
        }

        internal void Exibir()
        {
            Console.WriteLine($"Banco: {Banco}\nAgência: {Agencia}\nConta: {Conta}\nSaldo: {Saldo:C}");
        }
    }

}