using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace JeuDeDes
{
    public static class Game
    {

        public static void StartGame()
        {
            Console.Clear();
            int[] tableauIA = new int[5];

            int[] tableaujoueur = new int[5];

                Console.WriteLine("C'est parti l'ennemi commence");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Appuyer sur enter pour voir le tirage ennemi");
                Console.ReadLine();
                Console.Clear();
                Console.SetCursorPosition(0, 6);
                tableauIA[i] = ToolsInput.RandomNumberSix();
                Console.WriteLine($"l'ennemi a eu {tableauIA[i]} au {i+1} tour");
                Tools.ToolsInput.AffichageTableauDe(tableauIA, tableaujoueur);
                Console.ReadLine();

            }

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("A votre tour");
                Console.WriteLine("Appuyer sur enter pour Lancer le dé");
                Console.ReadLine();
                Console.Clear();
                tableaujoueur[i] = ToolsInput.RandomNumberSix();
                Console.SetCursorPosition(0, 6);
                Console.WriteLine($"vous avez eu {tableaujoueur[i]} au {i + 1} tour");
                Tools.ToolsInput.AffichageTableauDe(tableauIA, tableaujoueur);
                Console.ReadLine();
            }

            int resultIA = 0;
            int resultJoueur = 0;

            for (int i = 0; i < 5; i++)
            {
                resultIA += tableauIA[i];
                resultJoueur += tableaujoueur[i];
            }

            if (resultIA > resultJoueur)
            {
                Console.SetCursorPosition(0, 10);
                Console.WriteLine("l'ennemi a gagné");
                Console.ReadLine();
            }
            else if (resultIA < resultJoueur)
            {
                Console.SetCursorPosition(0, 10);
                Console.WriteLine("vous avez gagné");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("égalité");
                Console.ReadLine();
            }
        }   


    }
}
