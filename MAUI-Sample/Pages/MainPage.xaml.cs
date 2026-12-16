using MAUI_Sample.Models;
using MAUI_Sample.PageModels;

namespace MAUI_Sample.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}