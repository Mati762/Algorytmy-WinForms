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
            String tekst = txtLiczby.Text;
            int[] tab = Sortowania.Konwertuj(tekst);
            Sortowania.BubbleSort(tab);
            MessageBox.Show("Posortowana tablica: " + string.Join(" ", tab));
        }
    }
}
