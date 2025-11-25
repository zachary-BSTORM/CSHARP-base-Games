using DemoOO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.New
{
   public static class ListPokemon
    {
        // liste statique pour la rendre accessible partout
        public static List<Pokemon> pokemons = new List<Pokemon>()
        {
            new Pokemon()
            {
                Name = "Salameche",
                Type = "Feu",
                Hp = 100,
                Level = 5,
                Atk = 52,
                Defense = 43,
                Speed = 65,
                SpecialAttack = 60,
                SpecialDefense = 50,
            },
            new Pokemon()
            {
                Name = "Pikachu",
                Type = "Électrik",
                Hp = 100,
                Level = 5,
                Atk = 55,
                Defense = 40,
                Speed = 90,
                SpecialAttack = 50,
                SpecialDefense = 50,
            },
            new Pokemon()
            {
                Name = "Bulbizarre",
                Type = "Plante",
                Hp = 100,
                Level = 5,
                Atk = 49,
                Defense = 49,
                Speed = 45,
                SpecialAttack = 65,
                SpecialDefense = 65,
            },
            new Pokemon()
            {
                Name = "Carapuce",
                Type = "Eau",
                Hp = 100,
                Level = 5,
                Atk = 48,
                Defense = 65,
                Speed = 43,
                SpecialAttack = 50,
                SpecialDefense = 64,
            },
            new Pokemon()
            {
                Name = "Roucool",
                Type = "Normal/Vol",
                Hp = 100,
                Level = 5,
                Atk = 45,
                Defense = 40,
                Speed = 56,
                SpecialAttack = 35,
                SpecialDefense = 35,
            },
            new Pokemon()
            {
                Name = "Rattata",
                Type = "Normal",
                Hp = 100,
                Level = 5,
                Atk = 56,
                Defense = 35,
                Speed = 72,
                SpecialAttack = 25,
                SpecialDefense = 35,
            },
            new Pokemon()
            {
                Name = "Miaouss",
                Type = "Normal",
                Hp = 100,
                Level = 5,
                Atk = 45,
                Defense = 35,
                Speed = 90,
                SpecialAttack = 40,
                SpecialDefense = 40,
            },
            new Pokemon()
            {
                Name = "Psykokwak",
                Type = "Eau",
                Hp = 100,
                Level = 5,
                Atk = 52,
                Defense = 48,
                Speed = 55,
                SpecialAttack = 65,
                SpecialDefense = 50,
            },
            new Pokemon()
            {
                Name = "Abra",
                Type = "Psy",
                Hp = 100,
                Level = 5,
                Atk = 20,
                Defense = 15,
                Speed = 90,
                SpecialAttack = 105,
                SpecialDefense = 55,
            },
            new Pokemon()
            {
                Name = "Machoc",
                Type = "Combat",
                Hp = 100,
                Level = 5,
                Atk = 80,
                Defense = 50,
                Speed = 35,
                SpecialAttack = 35,
                SpecialDefense = 35,
            },
            new Pokemon()
            {
                Name = "Evoli",
                Type = "Normal",
                Hp = 100,
                Level = 5,
                Atk = 55,
                Defense = 50,
                Speed = 55,
                SpecialAttack = 45,
                SpecialDefense = 65,
            },
            new Pokemon()
            {
                Name = "Caninos",
                Type = "Feu",
                Hp = 100,
                Level = 5,
                Atk = 70,
                Defense = 45,
                Speed = 60,
                SpecialAttack = 70,
                SpecialDefense = 50,
            },
            new Pokemon()
            {
                Name = "Nidoran",
                Type = "Poison",
                Hp = 100,
                Level = 5,
                Atk = 57,
                Defense = 40,
                Speed = 50,
                SpecialAttack = 40,
                SpecialDefense = 40,
            },
            new Pokemon()
            {
                Name = "Fantominus",
                Type = "Spectre/Poison",
                Hp = 100,
                Level = 5,
                Atk = 35,
                Defense = 30,
                Speed = 80,
                SpecialAttack = 100,
                SpecialDefense = 35,
            },
            new Pokemon()
            {
                Name = "Onix",
                Type = "Roche/Sol",
                Hp = 100,
                Level = 5,
                Atk = 45,
                Defense = 160,
                Speed = 70,
                SpecialAttack = 30,
                SpecialDefense = 45,
            },
            new Pokemon()
            {
                Name = "Abo",
                Type = "Poison",
                Hp = 100,
                Level = 5,
                Atk = 60,
                Defense = 44,
                Speed = 55,
                SpecialAttack = 40,
                SpecialDefense = 54,
            },
            new Pokemon()
            {
                Name = "Ponyta",
                Type = "Feu",
                Hp = 100,
                Level = 5,
                Atk = 85,
                Defense = 55,
                Speed = 90,
                SpecialAttack = 65,
                SpecialDefense = 65,
            },
            new Pokemon()
            {
                Name = "Taupiqueur",
                Type = "Sol",
                Hp = 100,
                Level = 5,
                Atk = 55,
                Defense = 25,
                Speed = 95,
                SpecialAttack = 35,
                SpecialDefense = 45,
            },
            new Pokemon()
            {
                Name = "Voltorbe",
                Type = "Électrik",
                Hp = 100,
                Level = 5,
                Atk = 30,
                Defense = 50,
                Speed = 100,
                SpecialAttack = 55,
                SpecialDefense = 55,
            },
            new Pokemon()
            {
                Name = "Saquedeneu",
                Type = "Plante",
                Hp = 100,
                Level = 5,
                Atk = 55,
                Defense = 115,
                Speed = 60,
                SpecialAttack = 100,
                SpecialDefense = 40,
            },
        };


        // methode pour renvoyer un pokemon aléatoire
        public static Pokemon PokemonAleatoire()
        {
            Random random = new Random();
            int aleatoire = random.Next(1,pokemons.Count +1);
            return pokemons[aleatoire];
        }
    }
}
