using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Sortowania
{
    public class Sortowania
    {
        public static int[] Konwertuj(string liczby)
        {
            string[] czesciTekstowe = liczby.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] wynik = new int[czesciTekstowe.Length];

            for (int i = 0; i < czesciTekstowe.Length; i++)
            {
                wynik[i] = int.Parse(czesciTekstowe[i]);
            }

            return wynik;
        }


        public static void BubbleSort(int[] tab)
        {
            for (int i = 0; i <= tab.Length - 1; i++)
            {
                for (int j = 0; j < tab.Length - 1 - i; j++)
                {
                    if (tab[j] > tab[j + 1])
                    {
                        int swap = tab[j + 1];
                        tab[j + 1] = tab[j];
                        tab[j] = swap;
                    }
                }
            }
        }









    }



}
