using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExemploExplorando.Interfaces
{
    public interface ICalculadora
    {
        int somar(int a, int b);
        int subtrair(int a, int b);
        int multiplicar(int a, int b);
        int dividir(int a, int b)
        {
            return a / b;
        }
    }
}