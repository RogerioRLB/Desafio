int[] num = new int[5];
int[] inverso = new int[5];
int[] pares = new int[5];
int[] impares = new int[5];
int cont = 0;
void Numeros()
{
    while (cont < num.Length)
    {
        Console.Write("Digite os numeros: ");
        num[cont] = int.Parse(Console.ReadLine());
        cont++;
    }
}

void Inversa()
{
    Console.WriteLine("\nVetor inverso:");
    cont = 4;
    int i = 0;
    while (cont >= 0)
    {
        inverso[i] = num[cont];
        Console.Write($"[{inverso[i]}]");
        i++;
        cont--;
    }
}


void Pares()
{
    Console.WriteLine("\nNúmeros pares:");
    cont = 0;
    int i = 0;
    while (cont < num.Length)
    {
        if (num[cont] % 2 == 0)
        {
            pares[i] = num[cont];
            Console.Write($"[{pares[i]}]");
            i++;
        }
        cont++;

    }
}


void Impares()
{
    Console.WriteLine("\nNúmeros ímpares:");
    cont = 0;
    int i = 0;
    while (cont < num.Length)
    {
        if (num[cont] % 2 != 0)
        {
            impares[i] = num[cont];
            Console.Write($"[{impares[i]}]");
            i++;
        }
        cont++;

    }

}
Numeros();
Inversa();
Pares();
Impares();




