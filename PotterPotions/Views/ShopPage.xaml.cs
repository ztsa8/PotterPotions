using PotterPotions.Core.Models;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;

namespace PotterPotions.Views;

public partial class ShopPage : ContentPage
{
    
    public ShopPage(ShopViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}