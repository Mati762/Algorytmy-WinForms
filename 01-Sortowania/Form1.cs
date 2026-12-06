namespace _01_Sortowania
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSortuj_Click(object sender, EventArgs e)
        {
            if (cmbAlgorytmy.SelectedItem == null)
            {
                MessageBox.Show("Wybierz algorytm z listy!");
                return;
            }

            int[] tab = Sortowania.Konwertuj(txtLiczby.Text);

            string wybranyAlgorytm = cmbAlgorytmy.SelectedItem.ToString();

            switch (wybranyAlgorytm)
            {
                case "Sortowanie bąbelkowe":
                    Sortowania.BubbleSort(tab);
                    break;
                case "Sortowanie przez wybieranie":
                    Sortowania.SelectionSort(tab); 
                    break;
                case "Sortowanie przez wstawianie":
                    Sortowania.InsertionSort(tab);
                    break;
                case "Sortowanie przez scalanie":
                    Sortowania.MergeSort(tab);
                    break;
            }

            MessageBox.Show("Posortowana tablica: " + string.Join(" ", tab));
        }
    }
}
