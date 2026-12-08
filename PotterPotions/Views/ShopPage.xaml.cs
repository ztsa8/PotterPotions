using HarryPotterPotions.Core.Models;
using HarryPotterPotions.Core.Services;
using HarryPotterPotions.Core.ViewModels;

namespace HarryPotterPotions.Views;

public partial class ShopPage : ContentPage
{
    
    public ShopPage(ShopViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}