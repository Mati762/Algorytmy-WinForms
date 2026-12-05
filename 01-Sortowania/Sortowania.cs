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

        public static void SelectionSort(int[] tab)
        {
            for (int i = 0; i <= tab.Length - 1; i++)
            {
                int minInd = i;
                for (int j = i + 1; j < tab.Length; j++)
                {
                    if (tab[j] < tab[minInd])
                    {
                        minInd = j;
                    }
                }
                int tmp = tab[i];
                tab[i] = tab[minInd];
                tab[minInd] = tmp;
            }
        }

        public static void InsertionSort(int[] tab)
        {
            for(int i = 1;i < tab.Length; i++)
            {
                int klucz = tab[i];
                int j = i - 1;
                while(j >= 0 && tab[j] > klucz)
                {
                    tab[j + 1] = tab[j];
                    j--;
                }
                tab[j + 1] = klucz;
            }
        }





    }



}
