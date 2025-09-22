using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmkerenOefening
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*******************************");
            Console.WriteLine("Welkom bij de Omkeer-applicatie!");
            Console.WriteLine("*******************************\n");

            Console.Write("Typ een zin of woord dat je wilt omkeren: ");
            string input = Console.ReadLine();

            Console.WriteLine("\n*******************************************");
            Console.WriteLine("Kies een manier om de tekst om te keren:");
            Console.WriteLine("*******************************************");
            Console.WriteLine("1: Gebruik een for-loop");
            Console.WriteLine("2: Gebruik een while-loop");
            Console.WriteLine("3: Gebruik een do-while-loop");
            Console.WriteLine("4: Gebruik recursie");
            Console.Write("Welke optie kies je? (1-4): ");
            string keuze = Console.ReadLine();

            string resultaat = "";
            int index = 0;

            switch (keuze)
            {
                case "1":
                    for (index = 0; index < input.Length; index++)
                        resultaat = input[index] + resultaat;
                    Console.WriteLine("\nHier is je tekst omgekeerd met een for-loop:");
                    Console.WriteLine(resultaat);
                    break;

                case "2":
                    index = 0;
                    while (index < input.Length)
                    {
                        resultaat = input[index] + resultaat;
                        index++;
                    }
                    Console.WriteLine("\nHier is je tekst omgekeerd met een while-loop:");
                    Console.WriteLine(resultaat);
                    break;

                case "3":
                    index = 0;
                    if (input.Length > 0)
                    {
                        do
                        {
                            resultaat = input[index] + resultaat;
                            index++;
                        } while (index < input.Length);
                    }
                    Console.WriteLine("\nHier is je tekst omgekeerd met een do-while-loop:");
                    Console.WriteLine(resultaat);
                    break;

                case "4":
                    string ReverseRecursively(string str)
                    {
                        if (str.Length <= 1)
                            return str;
                        return str[str.Length - 1] + ReverseRecursively(str.Substring(0, str.Length - 1));
                    }

                    resultaat = ReverseRecursively(input);
                    Console.WriteLine("\nHier is je tekst omgekeerd met recursie:");
                    Console.WriteLine(resultaat);
                    break;

                default:
                    Console.WriteLine("\nOngeldige keuze.");
                    break;
            }
        }
    }
}
