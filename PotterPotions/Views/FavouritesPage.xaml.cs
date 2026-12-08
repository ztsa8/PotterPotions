using Microsoft.Maui.Controls;
using HarryPotterPotions.Core.ViewModels;
using System.Collections.ObjectModel;



namespace HarryPotterPotions.Views;


public partial class FavouritesPage : ContentPage
{
	public FavouritesPage(FavouritesViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}