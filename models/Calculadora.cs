using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;
using ExemploExplorando.Interfaces;

namespace ExemploExplorando.models
{
    public class Calculadora : ICalculadora
    {
        public int multiplicar(int a, int b)
        {
            Console.WriteLine($"Multiplicação de {a} * {b}");
            return a * b;
        }

        public int somar(int a, int b)
        {
            Console.WriteLine($"Soma de {a} + {b}");
            return a + b;
        }

        public int subtrair(int a, int b)
        {
            Console.WriteLine($"Subtração de {a} - {b}");
            return a - b;
        }
    }
}