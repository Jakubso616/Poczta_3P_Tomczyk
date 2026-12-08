
namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }

        private void pocztowkaRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                cenaLBL.Text = "Cena: 1 zł";
                imagep.Source = "pocztowka.png";
            }
        }

        private void listRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                cenaLBL.Text = "Cena: 1.50 zł";
                imagep.Source = "list.png";
            }
        }

        private void paczkaRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                cenaLBL.Text = "Cena: 10 zł";
                imagep.Source = "paczka.png";
            }
        }
    }
}
