Console.WriteLine("*** LOTERIA ***\n");

Console.Write("Qual o valor do premio? ");
double premio = double.Parse(Console.ReadLine());

Console.Write("Qual valor da primeira aposta? ");
double aposta1 = double.Parse(Console.ReadLine())
    ;
Console.Write("Qual o valor da segunda aposta? ");
double aposta2  = double.Parse(Console.ReadLine());

Console.Write("Qual o valor da terceira aposta? ");
double aposta3  = double.Parse(Console.ReadLine());

double valoraposta = aposta1 + aposta2 + aposta3;

Console.WriteLine($"Amigo 1: {aposta1 / valoraposta * premio}");
Console.WriteLine($"Amigo 2: {aposta2 / valoraposta * premio}");
Console.WriteLine($"Amigo 3: {aposta3 / valoraposta * premio}");

Console.WriteLine();
Console.WriteLine("Aperte ENTER para sair....");
Console.ReadKey();
