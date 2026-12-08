namespace PotterPotions.Views;
using PotterPotions.Models;
using PotterPotions.Services;
using PotterPotions.ViewModels;

public partial class PreferencesPage : ContentPage
{
	public PreferencesPage(AppViewModel appVM)
	{
		InitializeComponent();
		BindingContext = appVM;
	}
}