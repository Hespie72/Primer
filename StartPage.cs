using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
Console.OutputEncoding = Encoding.UTF8;

namespace Primer
{
    public class StartPage
    {
        public static void Main()
        {
            var result = modul.CalculateRectangle(5, 3);

            Console.WriteLine($"Площадь: {result.area}");
            Console.WriteLine($"Периметр: {result.perimeter}");
            modul.monetca();
            modul.Data();
            modul.kalkulatoor();
        }
    }
}