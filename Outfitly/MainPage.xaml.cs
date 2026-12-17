namespace Outfitly
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            
        }

    

        private void likehomepage_Clicked(object sender, EventArgs e)
        {

        }
    }
    public class Uzytkownik
        {
        public string nick { get; set; }
        public Uzytkownik(string Nick)
        {
            Nick = nick;
        }
    }
}
