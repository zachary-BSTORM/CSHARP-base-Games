using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace BaseDeJeu.MenuAffichage
{
    static class Menu
    {
        public static int AfficherMenu()
        {
            Console.Clear();
            Console.WriteLine("1 - jeu du nombre");
            Console.WriteLine("2 - jeu de dés");
            Console.WriteLine("3 - pierre papier ciseaux");
            Console.WriteLine("4 - jeu de memoire");
            Console.WriteLine("5 - pokemon");
            Console.WriteLine("99 - Quitter");

            int choice = ToolsInput.GetInt();

            return choice;
        }
    }
}
