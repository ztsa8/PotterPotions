using Microsoft.Maui.Controls;
using PotterPotions.Core.ViewModels;
using System.Collections.ObjectModel;



namespace PotterPotions.Views;


public partial class FavouritesPage : ContentPage
{
	public FavouritesPage(FavouritesViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}