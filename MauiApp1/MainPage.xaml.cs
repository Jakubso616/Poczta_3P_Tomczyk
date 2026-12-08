
namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        double cena = 0;
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (int.TryParse(iloscEntry.Text, out int ilosc))
            {
                double koszt = ilosc * cena;
                kosztLBL.Text = $"Koszt: {koszt} zł"; 
            }
            else
            {
                DisplayAlertAsync("Błąd", "Wprowadź poprawną liczbę", "OK");
            }
        }

        private void pocztowkaRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                cenaLBL.Text = "Cena: 1 zł";
                imagep.Source = "pocztowka.png";
                cena = 1;
            }
        }

        private void listRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                cenaLBL.Text = "Cena: 1.50 zł";
                imagep.Source = "list.png";
                cena = 1.50;
            }
        }

        private void paczkaRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                cenaLBL.Text = "Cena: 10 zł";
                imagep.Source = "paczka.png";
                cena = 10;
            }
        }
    }
}
