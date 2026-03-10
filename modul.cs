using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Primer
{
    internal class modul
    {
        public static void kalkulatoor()
        {
            while (true) 
            {

                try
                {
                    Console.WriteLine("Sisesta Täispileti hind (€): ");
                    double Pilet = double.Parse(Console.ReadLine());
                    if (Pilet >= 0)
                    {
                        Console.WriteLine("Sisesta mitu Täiskasvanute arv: ");
                        int inimesed = int.Parse(Console.ReadLine());
                        Console.WriteLine("Siseta mitu Laste arv: ");
                        int last = int.Parse(Console.ReadLine());
                        if ((inimesed <= 0) && (last <= 0))
                        {
                            Console.WriteLine("Palun sisesta õige arv!!!");
                        }
                        else if (last != 0 && inimesed != 0)
                        {
                            double vastu1 = Pilet * inimesed;
                            double vastu2 = (Pilet * 0.5) * last;
                            Console.WriteLine($"Täiskasvanute pilet hind: {vastu1} laste pilet hind {vastu2}");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Sisesta õige arv");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Palun sisesta arv>0");
                    }
                }
                catch (Exception p)
                {

                    Console.WriteLine(p);
                }
            }
        }
        public static void Data()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Sisesta oma Sünnipäev (2026-03-10): ");
                    string datasunni = Console.ReadLine();
                    int count = datasunni.Length;
                    if (count == 10 && datasunni[4] == '-' && datasunni[7] == '-')
                    {
                        string vastus1 = datasunni.Substring(0, 4);
                        string vastus2 = datasunni.Substring(5, 2);
                        string vastus3 = datasunni.Substring(8, 2);
                        Console.WriteLine($"year-{vastus1} month-{vastus2} day-{vastus3}");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Palun sisesta 10 pikkus arv '-'ga (2026-03-10) ");
                    }
                }
                catch (Exception m)
                {

                    Console.WriteLine(m);
                }

            }
        }
        public static void monetca()
        {
            List<int> monetci = new List<int>();
            int kull = 0;
            Random rnd = new Random();
            for (int i = 0; i < 9; i++)
            {
                int result = rnd.Next(0,2);
                monetci.Add(result);
                if (result == 1)
                {
                    kull++;
                }
            }
            foreach (int i in monetci) 
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(kull);
        }

        public static (double area, double perimeter) CalculateRectangle(double length, double width)
        {
            double area = length * width;
            double perimeter = 2 * (length + width);

            return (area, perimeter);
        }

    }
}
