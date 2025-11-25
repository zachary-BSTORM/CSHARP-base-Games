using DemoOO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.NewInterface
{
    // interface pour obliger l'utilisation d'une propriétés et d'un indexeur
    public interface IPlayer
    {
        string Name { get; set; }

        // indexeur dans l'interface
        Pokemon this[int id] { get; set; }

    }
}
