using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JeuDeMemoire
{
    public static class MemoryGame
    {
        public static void Start()
        {
            List<string> mots = new List<string>();
            bool win = false;
            int points = 0;
            while (!win)
            {
                Console.Clear();
                Console.WriteLine($"Entrez un mot a ajouter | {points} points");
                mots.Add(Console.ReadLine());

                foreach (string mot in mots)
                {
                    Console.WriteLine($"Entrez le mot {mots.IndexOf(mot) + 1}, il y en a actuellement {mots.Count()} dans la liste");
                    string proposition = Console.ReadLine();
                    if(proposition == mot)
                    {
                        points++;
                        Console.WriteLine($" le mot {mots.IndexOf(mot) + 1} est correct vous avez {points} points ");
                    }
                    else
                    {
                        Console.WriteLine($"Perdu avec {mots.Count} mots et {points} points");
                        win = true;
                        Console.ReadLine();
                        break;
                    }
                }

            }

        }
    }
}
