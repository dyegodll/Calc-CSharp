using CalcCSharp;

Console.BackgroundColor = ConsoleColor.DarkYellow;
Console.ForegroundColor = ConsoleColor.Black;
Console.WriteLine("\n\t*** Calculadora ***\n");
Console.ResetColor();

Calculadora calc = new();

while (true)
{
    Console.WriteLine("1 - Somar");
    Console.WriteLine("2 - Subtrair");
    Console.WriteLine("3 - Dividir");
    Console.WriteLine("4 - Multiplicar");
    Console.WriteLine("5 - Potência");
    Console.WriteLine("6 - Seno");
    Console.WriteLine("7 - Cosseno");
    Console.WriteLine("8 - Tangente");
    Console.WriteLine("9 - Raiz Quadrada");
    Console.WriteLine("0 - Sair");

    Console.Write("\nEscolha: ");
    var opcao = Console.ReadLine();

    Console.Clear();

    switch (opcao)
    {
        case "1": calc.Adicionar(); break;
        case "2": calc.Subtrair(); break;
        case "3": calc.Dividir(); break;
        case "4": calc.Multiplicar(); break;
        case "5": calc.Potencia(); break;
        case "6": calc.Seno(); break;
        case "7": calc.Cosseno(); break;
        case "8": calc.Tangente(); break;
        case "9": calc.RaizQuadrada(); break;
        case "0": return;
        default: Console.WriteLine("Opção inválida\n"); break;
    }
}