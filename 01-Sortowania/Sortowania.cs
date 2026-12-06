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

        public static void MergeSort(int[] tab)
        {
            if (tab == null || tab.Length <= 1) return;
            MergeSort(tab, 0, tab.Length - 1);
        }

        private static void MergeSort(int[] tab, int lewy, int prawy)
        {
            if (lewy < prawy)
            {
                int srodek = (lewy + prawy) / 2;
                MergeSort(tab, lewy, srodek);
                MergeSort(tab, srodek + 1, prawy);
                Scal(tab, lewy, srodek, prawy);
            }
        }

        private static void Scal(int[] tab, int lewy, int srodek, int prawy)
        {
            int n1 = srodek - lewy + 1;
            int n2 = prawy - srodek;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++)
            {
                L[i] = tab[lewy + i];
            }

            for (int j = 0; j < n2; j++)
            {
                R[j] = tab[srodek + 1 + j];
            }

            int iL = 0, iR = 0, k = lewy;

            while (iL < n1 && iR < n2)
            {
                if (L[iL] <= R[iR])
                {
                    tab[k] = L[iL];
                    iL++;
                }
                else
                {
                    tab[k] = R[iR];
                    iR++;
                }
                k++;
            }

            while (iL < n1)
            {
                tab[k] = L[iL];
                iL++;
                k++;
            }

            while (iR < n2)
            {
                tab[k] = R[iR];
                iR++;
                k++;
            }
        }



    }



}
