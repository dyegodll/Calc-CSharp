using System;

namespace CalcCSharp
{
    //divisão | multiplicação | adição | subtração | potenciação | seno | cosseno | tangente | raíz quadrada
    public class Calculadora
    {
        private void ColorResultSen(string msg, double angle)
        {
            while(angle <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tValor Numérico Inválido para a Operação! ☻ Tente Novamente...\n");
                Console.ResetColor();
                return;
            }
            double radianos = angle * Math.PI/180;
            double sen = Math.Round(Math.Sin(radianos), 2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{msg} = {sen}°\n");
            Console.ResetColor();
        }

        private void ColorResultCos(string msg, double angle)
        {
            while(angle <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tValor Numérico Inválido para a Operação! ☻ Tente Novamente...\n");
                Console.ResetColor();
                return;
            }
            double radianos = angle * Math.PI/180;
            double cos = Math.Round(Math.Cos(radianos), 2);
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"\n{msg} = {cos}°\n");
            Console.ResetColor();
        }

        private void ColorResultTang(string msg, double angle)
        {
            while(angle <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tValor Numérico Inválido para a Operação! ☻ Tente Novamente...\n");
                Console.ResetColor();
                return;
            }
            double radianos = angle * Math.PI/180;
            double tang = Math.Round(Math.Tan(radianos), 2);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n{msg} = {tang}°\n");
            Console.ResetColor();
        }

        private void ColorResult1N(string msg, double n)
        {
            while(n <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tValor Numérico Inválido para a Operação! ☻ Tente Novamente...\n");
                Console.ResetColor();
                return;
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{msg}\n");
            Console.ResetColor();
        }

        private void ColorResult2N(string msg, double x, double y)
        {
            while(x <= 0 || y <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tValor Numérico Inválido para a Operação! ☻ Tente Novamente...\n");
                Console.ResetColor();
                return;
            }
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n{msg}\n");
            Console.ResetColor();
        }

        private double LerNumero(string msg)
        {
            Console.Write($"{msg}");
            double z;
            while(!double.TryParse(Console.ReadLine(), out z))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\tO Valor Precisa ser Númerico para a Operação! ☻ Tente Novamente...\n");
                Console.ResetColor();
                Console.Write($"{msg}");
            }
            return z; 
        }

        public void Dividir()
        {
            Console.WriteLine("Informe 2 Números(x e y) para a Divisão: ");
            double x = LerNumero("x = "); 
            double y = LerNumero("y = ");
            double result = Math.Round(x/y, 2);
            ColorResult2N($"{x} ÷ {y} = {result}", x, y);
        }

        public void Adicionar()
        {
            Console.WriteLine("Informe 2 Números(x e y) para a Adição: ");
            double x = LerNumero("x = "); 
            double y = LerNumero("y = ");
            double result = Math.Round(x+y, 2);
            ColorResult2N($"{x} + {y} = {result}", x, y);
        }
        public void Subtrair()
        {
            Console.WriteLine("Informe 2 Números(x e y) para a Subtração: ");
            double x = LerNumero("x = "); 
            double y = LerNumero("y = ");
            double result = Math.Round(x-y, 2);
            ColorResult2N($"{x} - {y} = {result}", x, y);
        }
        public void Multiplicar()
        {
            Console.WriteLine("Informe 2 Números(x e y) para a Multiplicação: ");
            double x = LerNumero("x = "); 
            double y = LerNumero("y = ");
            double result = Math.Round(x*y, 2);
            ColorResult2N($"{x} * {y} = {result}", x, y);
        }

        public void Potencia()
        {
            Console.WriteLine("Informe o Número(n) e a Potência(^) para o Cálculo: ");
            double x = LerNumero("n = "); 
            double y = LerNumero("(^) = ");
            double result = Math.Round(Math.Pow(x, y), 2);
            ColorResult2N($"{x} ^ {y} = {result}", x, y);
        }

        public void Seno()
        {
            Console.WriteLine("Informe o Ângulo(°) para o Cálculo do Seno: ");
            double angle = LerNumero("n° = ");
            ColorResultSen($"Sen ({angle})°", angle);
        }
        
        public void Cosseno()
        {
            Console.WriteLine("Informe o Ângulo(°) para o Cálculo do Cosseno: ");
            double angle = LerNumero("n° = ");
            ColorResultCos($"Cos ({angle})°", angle);
        }

        public void Tangente()
        {
            Console.WriteLine("Informe o Ângulo(°) para o Cálculo da Tangente: ");
            double angle = LerNumero("n° = ");
            ColorResultTang($"Tan ({angle})°", angle);
        }

        public void RaizQuadrada()
        {
            System.Console.WriteLine("Informe o Número(n) para o Cálculo da Raíz Quadrada:");
            double n = LerNumero("n = ");
            double raiz = Math.Round(Math.Sqrt(n), 2);
            ColorResult1N($"\nRaíz Quadrada de {n} = {raiz}", n);
        }

    }
}