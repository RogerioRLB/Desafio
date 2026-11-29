string[] caracter = new string[10];
string[] novo = new string[20];
int cont = 0;

while (cont < caracter.Length)
{
    Console.Write("Digite um caracter: ");
    caracter[cont] = Console.ReadLine();
    cont++;
}

cont = 0;

while (cont < caracter.Length)
{
    novo[cont] = caracter[cont];
    cont++;
}

cont = 0;
while (cont < caracter.Length)
{
    novo[cont + 10] = ((int)caracter[cont][0]).ToString();

    cont++;
}
