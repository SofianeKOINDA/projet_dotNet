using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exo5PGCD
{
    // Classe principale qui contient le programme
    internal class Program
    {
        // Point d'entrée du programme
        static void Main(string[] args)
        {
            // ------------ Lecture du premier nombre ------------
            System.Console.Write("Entrez le premier nombre : ");
            // On récupère une chaîne et on la convertit en entier
            int p = Int32.Parse(System.Console.ReadLine());
           
            System.Console.Write("Entrez le deuxième nombre : ");
            int q = Int32.Parse(System.Console.ReadLine());

            // ------------ Vérification des valeurs ------------
            // Si l'un des 2 nombres est nul => pas de PGCD
            if (p * q != 0)
                System.Console.WriteLine("Le pgcd de " + p + " et de " + q + " est " + pgcd(p, q));
            else
                System.Console.WriteLine("Le pgcd n'existe pas lorsque l'un des deux nombres est nul !");

        }
        static int pgcd(int a, int b)
        {
            int r, t;
            if (b > a)
            {
                t = a;
                a = b;
                b = t;
            }
            do
            {
                r = a % b;
                a = b;
                b = r;
            } while (r != 0);
            return a;
        }
    }
}
