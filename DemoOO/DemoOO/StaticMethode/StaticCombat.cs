using DemoOO.Models;
using DemoOO.New;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.StaticMethode
{
    public static class StaticCombat
    {
        //public static void StartCombat(Pokemon p1,Pokemon p2)
        //{
        //    bool victory = false;
        //    while (!victory)
        //    {
        //        Console.Clear();
        //        AffichageStatic.AffichageStats(p1);
        //        AffichageStatic.AffichageStatsP2(p2);
        //        Console.WriteLine();
                
        //        p1.Attack(p2);
        //        p2.Attack(p1);
        //        Console.ReadLine();


        //        if (p1.Hp < 0)
        //        {
        //            Console.WriteLine($"{p2.Name} a gagné le combat");
        //            victory = true;
        //        }

        //        if (p2.Hp < 0)
        //        {
        //            Console.WriteLine($"{p1.Name} a gagné le combat");
        //            victory = true;
        //        }

        //    }
        //}

        public static void StartCombat(Joueur j, Ennemi e)
        {
            bool victory = false;
            int compteurPokemonJ = 1;
            int compteurPokemonE = 1;
            bool joueurWin = false;
            bool EnnemiWin = false;

            while (!victory)
            {

                // Vérifier si le Pokémon du joueur est KO et le changer immédiatement
                if (j.PokemonsJoueur[compteurPokemonJ].Hp <= 0)
                {
                    if (compteurPokemonJ < j.PokemonsJoueur.Count)
                    {
                        compteurPokemonJ++; // Changement immédiat
                        continue; // Passe directement au tour suivant
                    }
                    else
                    {
                        EnnemiWin = true; // Le joueur n'a plus de Pokémon, il perd
                    }
                }

                // Vérifier si le Pokémon de l'ennemi est KO et le changer immédiatement
                if (e.pokemonEnnemis[compteurPokemonE].Hp <= 0)
                {
                    if (compteurPokemonE < e.pokemonEnnemis.Count)
                    {
                        // Changement immédiat
                        compteurPokemonE++;

                        // Passe directement au tour suivant  continue ici permet de sauter à l'itération suivante
                        // de la boucle immédiatement. Cela signifie que la boucle va directement recommencer au début,
                        // sans exécuter le reste du code qui se trouve après
                        continue; 
                    }
                    else
                    {
                        // L'ennemi n'a plus de Pokémon, il perd
                        joueurWin = true;
                    }
                }

                // Vérifier si le combat est terminé après avoir changé les Pokémon
                if (joueurWin)
                {
                    Console.WriteLine($"{j.Name} a gagné le combat");
                    Console.ReadLine();
                    break;
                }

                if (EnnemiWin)
                {
                    Console.WriteLine($"{e.Name} a gagné le combat");
                    Console.ReadLine();

                    // Rétablir les HP des Pokémon de l'ennemi
                    for (int i = 1; i <= e.pokemonEnnemis.Count; i++) // Correction pour index à 1
                    {
                        e.pokemonEnnemis[i].Hp = 100;
                    }
                    break;
                }

                // Affichage des stats
                Console.Clear();
                AffichageStatic.AffichageStats(j.PokemonsJoueur[compteurPokemonJ]);
                AffichageStatic.AffichageStatsP2(e.pokemonEnnemis[compteurPokemonE]);
                Console.WriteLine();

                // Exécution des attaques seulement si les Pokémon ont encore des HP
                if (j.PokemonsJoueur[compteurPokemonJ].Hp > 0)
                {
                    j.PokemonsJoueur[compteurPokemonJ].Attack(e.pokemonEnnemis[compteurPokemonE]);
                    // Empêcher les HP de passer sous 0
                    if (e.pokemonEnnemis[compteurPokemonE].Hp < 0)
                    {
                        e.pokemonEnnemis[compteurPokemonE].Hp = 0;
                    }
                }

                if (e.pokemonEnnemis[compteurPokemonE].Hp > 0)
                {
                    e.pokemonEnnemis[compteurPokemonE].Attack(j.PokemonsJoueur[compteurPokemonJ]);
                    // Empêcher les HP de passer sous 0
                    if (j.PokemonsJoueur[compteurPokemonJ].Hp < 0)
                    {
                        j.PokemonsJoueur[compteurPokemonJ].Hp = 0;
                    }
                }

                AffichageStatic.AffichageStats(j.PokemonsJoueur[compteurPokemonJ]);
                AffichageStatic.AffichageStatsP2(e.pokemonEnnemis[compteurPokemonE]);
                Console.ReadLine();
            }
        }



    }
}
