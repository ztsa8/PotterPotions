namespace PotterPotions.Views;
using PotterPotions.Core.Services;
using PotterPotions.Core.Models;
using System.Collections.ObjectModel;
using PotterPotions.Core.ViewModels;
using Microsoft.Maui.Controls;

public partial class CartPage : ContentPage
{

    public CartPage(CartViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

}