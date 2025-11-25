using DemoOO.Models;
using DemoOO.StaticMethode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.New
{
    public static class GameStarting
    {
    //    public static void Start(Joueur joueur1,Joueur joueur2)
    //    {
    //        bool gameStop = false;


    //        while (!gameStop)
    //        {
    //            int choice = StaticMenu.AfficheMenu();

    //            switch(choice)
    //            {
    //                case 1:
    //                    StaticMenu.SacPokeball(joueur1);
    //                    break;
    //                case 2:
    //                    StaticMenu.UtilisePotion(joueur1);
    //                    break;
    //                case 3:
    //                    StaticMenu.ChasserPokemon(joueur1);
    //                    break;
    //                case 4:
    //                    StaticCombat.StartCombat(joueur1[1], joueur2[1]);

    //                    break;
    //                case 5:
    //                    Console.WriteLine("A bientôt");
    //                    gameStop = true;
    //                    break;
    //            }
    //        }
    //    }



        public static void Start(Joueur joueur, Ennemi ennemi)
        {
            // booleen pour gérer la continuité du jeu
            bool gameStop = false;

            // boucle du jeu
            while (!gameStop)
            {
                // Recuperation du choix joueur
                int choice = StaticMenu.AfficheMenu();

                // Execution du choix joueur
                switch (choice)
                {
                    case 1:
                        StaticMenu.SacPokeball(joueur);
                        break;
                    case 2:
                        StaticMenu.UtilisePotion(joueur);
                        break;
                    case 3:
                        StaticMenu.ChasserPokemon(joueur);
                        break;
                    case 4:
                        //StaticCombat.StartCombat(joueur1[1], joueur2[1]);
                        StaticCombat.StartCombat(joueur, ennemi);

                        break;
                    case 5:
                        // Arrêt du jeu
                        Console.WriteLine("A bientôt");
                        gameStop = true;
                        break;
                }
            }
        }
    }
}
