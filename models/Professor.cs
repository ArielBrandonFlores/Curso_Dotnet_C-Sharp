using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExemploExplorando.models
{
    public sealed class Professor : Pessoa
    {
        public Professor(string nome) : base(nome)
        {
        }
        public decimal Salario { get; set; }

        public override void Apresentar()
        {
            // Exibe uma mensagem no console com o nome completo, idade e salário do professor
            Console.WriteLine($"Olá, meu nome é {NomeCompleto}, tenho {Idade} anos e meu salário é {Salario}.");
        }
    }
}