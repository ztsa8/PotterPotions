using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Storage;
using PotterPotions.Core.Interfaces;
using PotterPotions.Core.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm;

namespace PotterPotions.Core.Services
{
    public partial class SettingsService : ObservableObject, ISettingsService
    {
        private readonly IPreferences _preferences;

        // this is a const so that you can share the variable around rather than the string
        private const string GlobalFontSizeKey = "GlobalFontSize";

        [ObservableProperty]
        private double _globalFontSize;

        public SettingsService(IPreferences preferences)
        {
            _preferences = preferences;
            _globalFontSize = _preferences.Get(GlobalFontSizeKey, 14.0);
        }

        // Automatically triggered by [ObservableProperty] whenever GlobalFontSize changes
        partial void OnGlobalFontSizeChanged(double value)
        {
            _preferences.Set(GlobalFontSizeKey, value);

            // just added this
            WeakReferenceMessenger.Default.Send(new GlobalFontSizeChangedMessage(value));
        }
        //public string GlobalFontSize
        //{
        //    get => _preferences.Get(GlobalFontSizeKey, string.Empty);
        //    set => _preferences.Set(GlobalFontSizeKey, value);
        //}

        //// maybe not necessary, but maybe useful to have
        //public void ClearAll() => _preferences.Clear();
    }
}
