
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exo6pgcd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Entrez le premier nombre : ");
            int p = Int32.Parse(Console.ReadLine());

            Console.Write("Entrez le deuxième nombre : ");
            int q = Int32.Parse(Console.ReadLine());

            if (p * q != 0) // Vérifie que les deux ne sont pas nuls
            {
                Console.WriteLine("Le pgcd de " + p + " et de " + q + " est " + pgcd(p, q));
            }
            else
            {
                Console.WriteLine("Le pgcd n'existe pas lorsque l'un des deux nombres est nul !");
            }
        }
        static int pgcd(int p, int q)
        {
            // Méthode Euclidienne par soustraction
            while (p != q)
            {
                if (p > q)
                    p -= q;
                else
                    q -= p;
            }
            return p; // ou q car ils sont égaux à la fin
        }
    }
}
