using BaseDeJeu.MenuAffichage;
using DemoOO.Models;
using DemoOO.New;

namespace BaseDeJeu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenue ");

            bool continuePlaying = true;
            
            while(continuePlaying)
            {
                Console.Clear();
                int choice = Menu.AfficherMenu();

                switch(choice)
                {
                    case 1:
                        JeuDuNombreProjet.Game.StartGame();
                        break;

                    case 2:
                        JeuDeDes.Game.StartGame();
                        break;
                    case 3:
                        JeuxPierrePapierCiseaux.Game.StartGame();
                        break;
                    case 4:
                        JeuDeMemoire.MemoryGame.Start();
                        break;
                    case 5:
                        Joueur joueur1 = new Joueur()
                        {
                            Name = "Joueur 1"
                        };

                        Ennemi ennemi = new Ennemi()
                        {
                            Name = "La team rocket",
                        };


                        Pokemon pikachu = new Pokemon()
                        {
                            Name = "pikachu",
                            Type = "Electric",
                            Level = 5,
                            Hp = 100,
                            Atk = 55,
                            Defense = 40,
                            Speed = 90,
                            SpecialAttack = 50,
                            SpecialDefense = 50,
                        };
                        Pokemon salameche = new Pokemon()
                        {
                            Name = "salameche",
                            Type = "Charmander",
                            Level = 5,
                            Hp = 100,
                            Atk = 55,
                            Defense = 43,
                            Speed = 65,
                            SpecialAttack = 50,
                            SpecialDefense = 50,
                        };

                        Pokemon pikachu2 = new Pokemon()
                        {
                            Name = "pikachu",
                            Type = "Electric",
                            Level = 5,
                            Hp = 100,
                            Atk = 55,
                            Defense = 40,
                            Speed = 90,
                            SpecialAttack = 50,
                            SpecialDefense = 50,
                        };
                        Pokemon salameche2 = new Pokemon()
                        {
                            Name = "salameche",
                            Type = "Feu",
                            Level = 5,
                            Hp = 100,
                            Atk = 55,
                            Defense = 43,
                            Speed = 65,
                            SpecialAttack = 50,
                            SpecialDefense = 50,
                        };


                        joueur1[1] = pikachu;
                        joueur1[2] = salameche;
                        joueur1[3] = ListPokemon.PokemonAleatoire();


                        ennemi[1] = salameche2;
                        ennemi[2] = pikachu2;
                        ennemi[3] = ListPokemon.PokemonAleatoire();
                        GameStarting.Start(joueur1, ennemi);
                        break;
                    case 99:
                        continuePlaying = false;
                        break;

                }
            }
            Console.WriteLine("A bientôt");
        }
    }
}
