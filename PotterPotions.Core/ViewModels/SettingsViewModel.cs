using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using PotterPotions.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace PotterPotions.Core.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        // notice that this is a public property, this is because you want the xaml to know about it
        public ISettingsService Settings { get; }

        public SettingsViewModel(ISettingsService settings)
        {
            Settings = settings;
        }
    }





    //public partial class SettingsViewModel : ObservableObject
    //{
    //    private readonly IPreferences _preferences;

    //    private string GlobalFontSizeKey = "GlobalFontSize";

    //    public SettingsViewModel(IPreferences preferences)
    //    {
    //        _preferences = preferences;

    //        // 1. Load initial value (with a fallback default)
    //        // 18d just the fall back
    //        GlobalFontSize = _preferences.Get(GlobalFontSizeKey, 18d);
    //    }

    //    // 2. Automatically save whenever the bound property changes

    //    partial void OnGlobalFontSizeChanged(double value)
    //    {
    //        _preferences.Set(GlobalFontSize, value);
    //    }



}
