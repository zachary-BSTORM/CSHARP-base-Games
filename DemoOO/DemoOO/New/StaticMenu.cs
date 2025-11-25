using DemoOO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.New
{
    class StaticMenu
    {
        public static int AfficheMenu()
        {
            // nettoyage de la console
            Console.Clear();

            // variable qui récuperera la selection du joueur
            int number = 0;
            
            // Affichage du menu avec position par defaut 
            while((number == 0) || (number > 5))
            {
                Console.SetCursorPosition(0, 10);
                Console.WriteLine("Faites votre choix");
                Console.SetCursorPosition(0, 11);
                Console.WriteLine("1 - Sac de pokeballs");
                Console.SetCursorPosition(0, 12);
                Console.WriteLine("2 - Utiliser une potion");
                Console.SetCursorPosition(0, 13);
                Console.WriteLine("3 - chasser un nouveau pokemon");
                Console.SetCursorPosition(0, 14);
                Console.WriteLine("4 - Combattre un joueur");
                Console.SetCursorPosition(0, 15);
                Console.WriteLine("5 - Quitter");

                // Récupération du choix du joueur
                number = Tools.GetNumber();
            }

            // renvoie la selection du joueur
            return number;
        }

        public static void SacPokeball(Joueur j)
        {
            // nettoyer la console
            Console.Clear();

            // variable pour géré l'affichage des pokemons dela liste les un en dessous des autres
            int i = 0;

            // Affichage des pokemons du joueurs
            foreach (var item in j.PokemonsJoueur)
            {
                // Utilisation de la variable pour definir la position du curseur
                Console.SetCursorPosition(0, i); 
                Console.WriteLine($" {item.Key} - {item.Value.Name} - lvl{item.Value.Level} :Hp:{item.Value.Hp}");
                i++;
            }

                // Utilisation de la variable pour definir la position du curseur
            Console.SetCursorPosition(0, i);
            
            // Message et readline avant de quitter
            Console.WriteLine("Appuyer sur une touche pour quitter le sac");
            Console.ReadLine();
        }

        public static void UtilisePotion(Joueur j)
        {
            // nettoyage de la console
            Console.Clear();

            // parcourir les pokemon du joueurs pour rétablir les pv à 100
            foreach (var item in j.PokemonsJoueur)
            {
                item.Value.initHp();
                //item.Value.Hp = 100;
            }

            // Affichage et readline avant de quitter
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("Vos pokemons sont en pleine santé");
            Console.ReadLine();
        }

        public static void ChasserPokemon(Joueur j)
        {
            // nettoyer la console
            Console.Clear();

            // Valeur representant le pokemon sauvage
            int pokemonValue = Tools.AleatoireNumberOneToTen();

            // Affichage Lancé du dé
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("Lancer les dés si votre nombre est plus grand vous gagner le pokemon!");
            Console.SetCursorPosition(0, 2);
            Console.WriteLine("Appuyer sur enter");
            Console.ReadLine();
            
            // variable Répresentant la valeur du joueur 
            int joueurValue = Tools.AleatoireNumberOneToTen();

            // Situation ou l'on gagne un pokemon
            if(joueurValue > pokemonValue)
            {
                Console.SetCursorPosition(0, 6);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" Vous avez eu {joueurValue} le pokemon vaut {pokemonValue}");
                Console.WriteLine("Vous gagner le pokemon");

                // Récupération d'un pokemon aléatoire dans la liste static
                j[j.PokemonsJoueur.Count + 1] = ListPokemon.pokemons[Tools.AleatoireNumberOneToX(ListPokemon.pokemons.Count)];
                Console.ForegroundColor= ConsoleColor.White;
                Console.ReadLine();
            }
            
            // Situation ou l'on ne gagne pas le pokemon
            if(pokemonValue >= joueurValue)
            {
                Console.SetCursorPosition(0, 6);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" Vous avez eu {joueurValue} le pokemon vaut {pokemonValue}");
                Console.SetCursorPosition(0, 8);
                Console.WriteLine("Vous avez echoué dommage");
                Console.ForegroundColor= ConsoleColor.White;
                Console.ReadLine() ;
            }
        }
    }
}
