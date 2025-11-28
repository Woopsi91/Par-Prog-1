// See https://aka.ms/new-console-template for more information

using System;

namespace PP1Oppgave1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===============================");
            Console.WriteLine("Velkommen til KonverteringsApp");

            while (true)
            {
                Console.WriteLine("===============================");
                Console.WriteLine();
                Console.WriteLine("Velg en konvertering:");
                Console.WriteLine("1) Celsius til Fahrenheit");
                Console.WriteLine("2) Kilo til Pund");
                Console.WriteLine("3) NOK til USD");
                Console.WriteLine("x) Quit programmet");


                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Skriv inn temperatur: ");
                        if (double.TryParse(Console.ReadLine(), out double C))
                        {
                            double result = CelsiusToFahrenheit(C);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"{C}°C = {result}°F"); // F = (C x 9/5) + 32
                            Console.ResetColor();

                        }
                        break;

                    case "2":
                        Console.Write("Skriv inn vekt: "); // 1kg = 2.205lbs
                        if (double.TryParse(Console.ReadLine(), out double W))
                        {
                            double result = VektConvert(W);
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine($"{W}Kg = {result} Lbs");
                            Console.ResetColor();
                        }
                        break;

                    case "3": // NOK til USD
                        Console.Write("Skriv inn Mengde NOK: ");
                        if (double.TryParse(Console.ReadLine(), out double V))
                        {
                            double result = ValutaConvert(V);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"{V}NOK = {result} USD");
                            Console.ResetColor();
                        }
                        break;

                    case "x": // Quit programmet

                        Console.Write("Press <Enter> to exit");
                        while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
                        Environment.Exit(0);
                        break;

                }
            }
        }


        public static double CelsiusToFahrenheit(double C) // Console.Write("${C}°C = {F}°F");
        {
            return (C * 9 / 5) + 32;
        }


        public static double VektConvert(double W)
        {
            return (W * 2.205);
        }
        public static double ValutaConvert(double V)
        {
            return (V * 0.098);
        }

    }
}