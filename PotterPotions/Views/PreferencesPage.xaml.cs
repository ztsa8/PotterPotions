
using PotterPotions.Core.Models;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;

namespace PotterPotions.Views;

public partial class PreferencesPage : ContentPage
{
	public PreferencesPage(AppViewModel appVM)
	{
		InitializeComponent();
		BindingContext = appVM;
	}
}