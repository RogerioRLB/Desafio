

Console.WriteLine("***Media***\n");


Console.Write("Digite a primeira nota: ");
double nota1 = double.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
double nota2 = double.Parse(Console.ReadLine());

Console.Write("Digite a terceira nota: ");
double nota3 = double.Parse(Console.ReadLine());

double media = (nota1 + nota2 + nota3) / 3;

Console.WriteLine($"Nota 1: {nota1}, Nota 2: {nota2}, Nota 3: {nota3} \nE sua media foi: {media}\n");
Console.WriteLine($"Media: {(nota1 + nota2 + nota3) / 3}\n");

if (media < 5)
{
    Console.WriteLine("Reprovado");
}
else if (media < 8)
{
    Console.WriteLine("Recuperação");
}
else
{
    Console.WriteLine("Aprovado");
}


Console.WriteLine();
Console.WriteLine("Aperte Enter para sair...");


Console.ReadKey();
