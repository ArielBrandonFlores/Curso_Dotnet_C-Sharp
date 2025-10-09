using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExemploExplorando.models
{
    public class Aluno : Pessoa
    {
        public Aluno(string nome) : base(nome)
        {
        }
        public int nota { get; set; }
        
        public sealed override void Apresentar()
        {
            // Exibe uma mensagem no console com o nome completo, idade e nota do aluno
            Console.WriteLine($"Olá, meu nome é {NomeCompleto}, tenho {Idade} anos e minha nota é {nota}.");
        }
    }
}