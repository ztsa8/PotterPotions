
using PotterPotions.Core.Models;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;

namespace PotterPotions.Views;

public partial class PreferencesPage : ContentPage
{
	public PreferencesPage(SettingsViewModel appVM)
	{
		InitializeComponent();
		BindingContext = appVM;
	}
}