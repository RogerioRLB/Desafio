Console.WriteLine("Poasições");

int[] num = new int[0];
int cont = 0;
int quantidade = 0;
int x = 0;
int y = 1;
int soma = 0;

Console.Write("Digite a quantidade de posições: ");
quantidade = int.Parse(Console.ReadLine());

num = new int[quantidade];

while (cont < quantidade)
{
    num[cont] = x;
    soma = x + y;
    x = y;
    y = soma;
    cont++;
}
cont = 0;
while (cont < quantidade)
{
    Console.WriteLine($"[{num[cont]}]");
    cont++;
}
