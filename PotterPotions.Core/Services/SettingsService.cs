using PotterPotions.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Storage;

namespace PotterPotions.Core.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly IPreferences _preferences;

        // this is a const so that you can share the variable around rather than the string
        private const string GlobalFontSizeKey = "GlobalFontSize";



    public SettingsService(IPreferences preferences)
        {
            _preferences = preferences;
        }

        public string GlobalFontSize
        {
            get => _preferences.Get(GlobalFontSizeKey, string.Empty);
            set => _preferences.Set(GlobalFontSizeKey, value);
        }

        // maybe not necessary, but maybe useful to have
        public void ClearAll() => _preferences.Clear();
    }
}
