Console.WriteLine("---Calculadora---\n");

Console.Write("Digite um número: ");
int num = int.Parse(Console.ReadLine());
Console.Write("Digite o segundo número: ");
int num2 = int.Parse(Console.ReadLine());

int soma, sub, mult, div, rest;

// Operadores Aritmeticos

Console.WriteLine($"O resultado da soma é: {num + num2}");
Console.WriteLine($"O resultado da subtraçao é: {num - num2}");
Console.WriteLine($"O resultado da multiplicaçao é: {num * num2}");
Console.WriteLine($"O resultado da divisao é: {(double)num / num2}");  // cast
Console.WriteLine($"O resultado da resto da divisao é: {num % num2}\n");  // operador modulo

Console.WriteLine("Aperte ENTER para sair...");
Console.ReadKey();
