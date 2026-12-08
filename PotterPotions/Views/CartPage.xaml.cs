namespace HarryPotterPotions.Views;
using HarryPotterPotions.Core.Services;
using HarryPotterPotions.Core.Models;
using System.Collections.ObjectModel;
using HarryPotterPotions.Core.ViewModels;
using Microsoft.Maui.Controls;

public partial class CartPage : ContentPage
{

    public CartPage(CartViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

}