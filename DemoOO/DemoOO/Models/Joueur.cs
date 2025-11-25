using DemoOO.NewInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.Models
{
    // Classe pour Définir le joueur
    public class Joueur : IPlayer
    {
        public string Name { get; set; }

        public Dictionary<int , Pokemon> PokemonsJoueur = new Dictionary<int , Pokemon>();

        // indexeur pour géré la liste de pokémon du joueurs
        public Pokemon this[int id]
        {
            get
            {
                return PokemonsJoueur[id];
            }
            set
            {
                PokemonsJoueur[id] = value;
            }
        }
    }
}
