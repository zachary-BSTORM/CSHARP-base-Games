using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JeuxPierrePapierCiseaux
{
    public static class Game
    {
        public static void StartGame()
        {
            Console.Clear();
            int pointJoueur = 0;
            int pointIA = 0;
            string[] tableauIA = new string[3];
            tableauIA[0] = "pierre";
            tableauIA[1] = "papier";
            tableauIA[2] = "ciseaux";

            bool winner = false;

            while (!winner)
            {
                int aleatoire = Tools.ToolsInput.RandomNumber(3);
                string resultIA = tableauIA[aleatoire];
                Console.Clear();
                Console.WriteLine("Selectionnez 1 = pierre, 2 = papier ou 3 = ciseaux");
                Console.WriteLine($"Ennemi : {pointIA} | Joueur : {pointJoueur}");
                int choix = Tools.ToolsInput.GetInt();

                switch (choix)
                {
                    case 1:
                        if((choix == 1) && (resultIA == "pierre"))
                        {
                            AfficherResultat("pierre", "pierre");
                            Console.WriteLine("égalité");
                        }
                        else
                        if ((choix == 1) && (resultIA == "papier"))
                        {
                            AfficherResultat("pierre", "papier");
                            Console.WriteLine("l'ordinateur gagne un point");
                            pointIA++;
                        }
                        else
                        if ((choix == 1) && (resultIA == "ciseaux"))
                        {
                            AfficherResultat("pierre", "ciseaux");
                            Console.WriteLine("Vous gagnez un point");
                            pointJoueur++;
                        }
                        break;
                    case 2:
                        if ((choix == 2) && (resultIA == "pierre"))
                        {
                            AfficherResultat("papier", "pierre");
                            Console.WriteLine("Vous gagnez un point");
                            pointJoueur++;
                        }
                        else
                        if ((choix == 2) && (resultIA == "papier"))
                        {
                            AfficherResultat("papier", "papier");
                            Console.WriteLine("égalité");
                        }
                        else
                        if ((choix == 2) && (resultIA == "ciseaux"))
                        {
                            AfficherResultat("papier", "ciseaux");
                            Console.WriteLine("l'ordinateur gagne un point");
                            pointIA++;
                        }
                        break;
                    case 3:
                        if ((choix == 3) && (resultIA == "pierre"))
                        {
                            AfficherResultat("ciseaux", "pierre");
                            Console.WriteLine("l'ordinateur gagne un point");
                            pointIA++;
                        }
                        else
                         if ((choix == 3) && (resultIA == "papier"))
                        {
                            AfficherResultat("ciseaux", "papier");
                            Console.WriteLine("Vous gagnez un point");
                            pointJoueur++;
                        }
                        else
                        if ((choix == 3) && (resultIA == "ciseaux"))
                        {
                            AfficherResultat("ciseaux", "ciseaux");
                            Console.WriteLine("égalité");
                        }
                        break;

                }
                Console.ReadLine();
                if (pointJoueur == 3)
                {
                    Console.WriteLine("Vous avez gagné");
                    Console.ReadLine();
                    winner = true;
                }
                if(pointIA == 3)
                {
                    Console.WriteLine("l'ordinateur a gagné");
                    Console.ReadLine();
                    winner = true;
                }
            }
        }

        public static void AfficherResultat(string joueur , string ennemi)
        {
            Console.WriteLine($" Joueur : {joueur} | {ennemi} : Ennemi");
        }
    }
}
