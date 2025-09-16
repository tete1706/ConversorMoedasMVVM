using ConversorMoedasMVVM.ViewModel;

namespace ConversorMoedasMVVM
{


    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            //define o BindingContext para a ViewModel
            BindingContext = new MainViewModel();
        }
    }
}
