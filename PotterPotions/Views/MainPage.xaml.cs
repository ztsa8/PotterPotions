using HarryPotterPotions.Core.Models;
using HarryPotterPotions.Core.Services;
using System.Collections.ObjectModel;
using HarryPotterPotions.Core.ViewModels;

namespace HarryPotterPotions.Views
{
    public partial class MainPage : ContentPage
    {
        List<Potion> potions;

        public MainPage(PotionsViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        //private async void OnGoToShoppingListClicked(object sender, EventArgs e)
        //{
        //    //Navigation.PushAsync(new ShoppingListPage());
        //    await Shell.Current.GoToAsync("//" + nameof(ShopPage));
        //    //Shell.Current.GoToAsync("ShoppingCart");

        //}
    }
}
