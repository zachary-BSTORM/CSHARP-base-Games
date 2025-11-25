using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.New
{
    public static class Tools
    {
        // recuperation d'un numero avec boucle 
        public static int GetNumber()
        {   // gestion de la boucle
            bool isCorrect = false;
            // valeur a renvoyer
            int value = 0;
            // boucle tant que la valeur n'est pas correct
            while (!isCorrect)
            {
                Console.WriteLine("entrez un nombre ");

                isCorrect = int.TryParse(Console.ReadLine(),out value);

            }// renvoie de la valeur
                return value;
        }

        // retourne un nombre aléatoire entre 1 et 10
        public static int AleatoireNumberOneToTen()
        {
            Random random = new Random();
            return random.Next(1, 11);
        }


        // retourne un nombre aléatoire entre 1 et value
        // ( utiliser pour récupérer un pokemon dans la liste statique ) 
        public static int AleatoireNumberOneToX(int value)
        {
            Random random = new Random();
            return random.Next(1, value + 1);
        }
    }
}
