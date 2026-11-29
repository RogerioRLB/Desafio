
//faça um programa em c# que leia 6 caracteres e grave em um vetor na ordem inserida
//imprima o vetor da primeira ate ultima posiçao e da ultima ate a primeira.  

char[] caracteres = new char[6];



void EntradaDeCaracteres()
{
    for (int i = 0; i < caracteres.Length; i++)
    {
        Console.Write($"Digite o {i + 1}º caractere: ");
        caracteres[i] = Console.ReadKey().KeyChar;
        Console.WriteLine();
    }
}

void ImprimirVetor()
{
    Console.WriteLine("\nVetor na ordem inserida:");
    for (int i = 0; i < caracteres.Length; i++)
    {
        Console.Write(caracteres[i] + " ");
    }
    Console.WriteLine("\n\nVetor da última até a primeira posição:");
    for (int i = caracteres.Length - 1; i >= 0; i--)
    {
        Console.Write(caracteres[i] + " ");
    }
}

EntradaDeCaracteres();
ImprimirVetor();


