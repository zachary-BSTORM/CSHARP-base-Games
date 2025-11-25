using DemoOO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.StaticMethode
{
    static class AffichageStatic
    {
        public static void AffichageStats(Pokemon p)
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"|Name {p.Name} ");
            Console.SetCursorPosition(0, 1);
            Console.WriteLine($"|Hp : {p.Hp}|");
            Console.SetCursorPosition(0, 2);
            Console.WriteLine($"|Atk {p.Atk} ");
            Console.SetCursorPosition(0, 3);
            Console.WriteLine($"|Speed : {p.Speed} |");
            Console.SetCursorPosition(0, 4);
            Console.WriteLine($"|Def : {p.Defense}|");
            Console.SetCursorPosition(0, 5);
            Console.WriteLine($"| Type : {p.Type}|");
        }

        public static void AffichageStatsP2(Pokemon p)
        {
            Console.SetCursorPosition(24, 0);
            Console.WriteLine($"|Name {p.Name} ");
            Console.SetCursorPosition(24, 1);
            Console.WriteLine($"|Hp : {p.Hp}|");
            Console.SetCursorPosition(24, 2);
            Console.WriteLine($"|Atk {p.Atk} ");
            Console.SetCursorPosition(24, 3);
            Console.WriteLine($"|Speed : {p.Speed} |");
            Console.SetCursorPosition(24, 4);
            Console.WriteLine($"|Def : {p.Defense}|");
            Console.SetCursorPosition(24, 5);
            Console.WriteLine($"| Type : {p.Type}|");
        }




    }
}
