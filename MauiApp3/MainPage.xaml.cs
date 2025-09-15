namespace MauiApp3
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            string dW = dataW.Date.ToString("dd.MM.yyyy");
            string dP = dataP.Date.ToString("dd.MM.yyyy");
            string iO = iloscOsob.Text;
            string wynik = "Data wylotu : " + dW + " Data przylotu : " + dP + " z iloscia pasarzerow w ilosci : " + iO+ ".";
            if(Jedna.IsChecked)
            {
                wynik += " Lot jest w jedna strone ";
            }
            else
            {
                wynik += " Lot jest w dwie strony ";
            }
            if (Hotel.IsChecked)
            {
                wynik += " z hotelem ";
            }
            Result.Text = wynik;
        }
    }
}
