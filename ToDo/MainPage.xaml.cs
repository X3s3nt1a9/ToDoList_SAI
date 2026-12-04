using ToDo_Core.ViewModels;

namespace ToDo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel(App.Database);
        }
    }
}