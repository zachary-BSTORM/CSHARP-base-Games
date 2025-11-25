using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tools
{
    public static class ToolsInput
    {
        public static int GetInt()
        {
            bool isCorrect = false;
            int result = 0;

            while (!isCorrect)
            {
                Console.WriteLine("Entrez votre choix ");
                isCorrect = int.TryParse(Console.ReadLine(), out result);
            }
            return result;
        }

        public static int RandomNumber(int borneMax)
        {
            Random random = new Random();
            int result = random.Next(1, borneMax);

            return result;
        }

        public static int RandomNumberSix()
        {
            Random random = new Random();
            int result = random.Next(1, 7);

            return result;
        }

        public static void AffichageTableauDe(int[] a , int[] b)
        {
            int totalA = 0;
            int totalB = 0;
            totalA = a[0] + a[1] + a[2] + a[3] + a[4];
            totalB = b[0] + b[1] + b[2] + b[3] + b[4];
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Adversaire = 1er:{a[0]} - 2iem:{a[1]} - 3iem:{a[2]} - 4iem:{a[3]} - 5iem:{a[4]} Total={totalA}");

            Console.SetCursorPosition(0, 3);
            Console.WriteLine($" Joueur = 1er {b[0]} - 2iem {b[1]} - 3iem {b[2]} - 4iem {b[3]} - 4iem {b[4]} Total={totalB}");
        }
    }
}
