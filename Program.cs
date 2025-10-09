using ExemploExplorando.models;
using ExemploExplorando.Interfaces;

Console.WriteLine("Hello, World!");
Aluno aluno = new Aluno("Ariel");
aluno.Idade = 20;
aluno.nota = 10;
aluno.Apresentar();
Professor professor = new Professor("Brandon");
professor.Idade = 40;
professor.Salario = 400000;
professor.Apresentar();

ContaCorrente conta = new ContaCorrente();
conta.Creditar(100);
conta.ExibirSaldo();

Computador computador = new Computador();
computador.ToString();

Calculadora calc = new Calculadora();
Console.WriteLine($"Soma: {calc.somar(10, 20)}");
calc.subtrair(20, 10);
calc.multiplicar(10, 20);

