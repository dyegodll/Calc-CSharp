using System;

namespace CalcCSharp
{
    //divisão | multiplicação | adição | subtração | potenciação | seno | cosseno | tangente
    public class Calculadora
    {
        private void ColorResult1(string msg, double valor, double result)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{msg} {valor}° = {result}\n");
            Console.ResetColor();
        }

        private void ColorResult2(string msg, double x, double y, double result)
        {
            while(x <= 0 || y <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tValor Numérico Inválido para a Operação! Tente Novamente...\n");
                Console.ResetColor();
                x = LerNumero("Valor X = ");
                y = LerNumero("Valor Y = ");
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n{msg} {x} / {y} = {result}\n");
            Console.ResetColor();
        }

        private double LerNumero(string msg)
        {
            Console.Write($"{msg}");
            double z;

            while(!double.TryParse(Console.ReadLine(), out z))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tO Valor Precisa ser Númerico para a Operação! Tente Novamente...\n");
                Console.ResetColor();
                Console.Write($"{msg}");
            }

            return z; 
        }

        public void Dividir()
        {
            Console.WriteLine("Informe os 2 Valores Numéricos para a Divisão: ");
            double x = LerNumero("Valor X = "); 
            double y = LerNumero("Valor Y = ");
            double result = Math.Round(x/y, 2);
            ColorResult2("Resultado da Divisão:", x, y, result);
        }

        public void Adicionar()
        {
            Console.WriteLine("Informe os 2 Valores Numéricos para a Adição: ");
            double x = LerNumero("Valor X = "); 
            double y = LerNumero("Valor Y = ");
            double result = Math.Round(x+y, 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n{x} + {y} = {result}\n");
            Console.ResetColor();
        }
        public void Subtrair()
        {
            Console.WriteLine("Informe os 2 Valores Numéricos para a Subtração: ");
            double x = LerNumero("Valor X = "); 
            double y = LerNumero("Valor Y = ");
            double result = Math.Round(x-y, 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n{x} - {y} = {result}\n");
            Console.ResetColor();
        }
        public void Multiplicar()
        {
            Console.WriteLine("Informe os 2 Valores Numéricos para a Multiplicação: ");
            double x = LerNumero("Valor X = "); 
            double y = LerNumero("Valor Y = ");
            double result = Math.Round(x*y, 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n{x} * {y} = {result}\n");
            Console.ResetColor();
        }

        public void Potencia()
        {
            Console.WriteLine("Informe os Valores Numéricos para a Potenciação: ");
            double x = LerNumero("N = "); 
            double y = LerNumero("Potência(^) = ");
            double result = Math.Round(Math.Pow(x, y), 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n{x} ^ {y} = {result}\n");
            Console.ResetColor();
        }

        public void Seno()
        {
            Console.WriteLine("Informe o Valor do Grau para o Cálculo do Ângulo Seno: ");
            double grau = LerNumero("N° = ");
            double radianos = grau * Math.PI/180;
            double seno = Math.Round(Math.Sin(radianos), 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\nSeno {grau}° = {seno}\n");
            Console.ResetColor();
        }
        
        public void Cosseno()
        {
            Console.WriteLine("Informe o Valor do Grau para o Cálculo do Ângulo Cosseno: ");
            double grau = LerNumero("N° = ");
            double radianos = grau * Math.PI/180;
            double coss = Math.Round(Math.Cos(radianos), 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\nCoss {grau}° = {coss}\n");
            Console.ResetColor();
        }

        public void Tangente()
        {
            Console.WriteLine("Informe o Valor do Grau para o Cálculo do Ângulo Tangente: ");
            double grau = LerNumero("N° = ");
            double radianos = grau * Math.PI/180;
            double tang = Math.Round(Math.Tan(radianos), 2);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\nTang {grau}° = {tang}\n");
            Console.ResetColor();
        }
    }
}