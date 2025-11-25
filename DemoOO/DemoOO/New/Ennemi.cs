using DemoOO.Models;
using DemoOO.NewInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.New
{

    // utilisation de l'interface pour obligé a implémenter l'indexeur
    public class Ennemi : IPlayer
    {
        public string Name { get; set; }
        
        public Dictionary<int,Pokemon> pokemonEnnemis = new Dictionary<int,Pokemon>();
        public Pokemon this[int id] 
        { 
            get
            {
                return pokemonEnnemis[id];
            }
            set
            {
                pokemonEnnemis[id] = value;
            }
        }
    }
}
