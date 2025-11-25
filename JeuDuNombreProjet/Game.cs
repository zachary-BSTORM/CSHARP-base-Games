using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace JeuDuNombreProjet
{
    public static class Game
    {
        public static void StartGame()
        {
            Console.Clear();
            bool win = false;
            int borneMax = 0;
            int nombreEssais = 0;
            int nombreCoup = 0;
            int nombreATrouver = 0;
            int inputUser = 0;

            Console.WriteLine("Bienvenue dans le jeu du nombre");

            Console.WriteLine("Entrez la borne maximum");
            borneMax = ToolsInput.GetInt();

            Console.WriteLine("Combien d'essai voulez-vous");
            nombreEssais = ToolsInput.GetInt();

            nombreATrouver = ToolsInput.RandomNumber(borneMax);

            while((!win) && (nombreEssais > 0) )
            {
              Console.WriteLine($"Entrez votre proposition entre 1 et {borneMax} - Essai = {nombreEssais}");
              inputUser = ToolsInput.GetInt();
                nombreEssais--;
                nombreCoup++;
                //nombreEssais = nombreEssais - 1;

                if(nombreATrouver == inputUser)
                {
                    Console.WriteLine($"Vous avez gagné en {nombreCoup}");
                    win = true;
                    Console.ReadLine();
                }
                else
                    if(nombreATrouver < inputUser)
                {
                    Console.WriteLine("la valeur est plus petite");
                }
                else
                if(nombreATrouver > inputUser)
                {
                    Console.WriteLine("la valeur est plus grande");
                }
            }
        }
    }
}
