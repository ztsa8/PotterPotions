using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;


namespace HarryPotterPotions.Core.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly IPreferences _preferences;

        private string GlobalFontSize = "GlobalFontSize";

        private const string NotificationsKey = "enable_notifications";

        [ObservableProperty]
        private bool _isNotificationsEnabled;

        public SettingsViewModel(IPreferences preferences)
        {
            _preferences = preferences;

            // 1. Load initial value (with a fallback default)
            IsNotificationsEnabled = _preferences.Get(NotificationsKey, true);

            // 1. Load initial value (with a fallback default)
            // 18d just the fall back
            GlobalFontSize = _preferences.Get(GlobalFontSize, 18d);

        }

        // 2. Automatically save whenever the bound property changes
        partial void OnIsNotificationsEnabledChanged(bool value)
        {
            _preferences.Set(NotificationsKey, value);
        }

        partial void OnGlobalFontSizeChanged(double value)
        {
            _preferences.Set(GlobalFontSize, value);
        }

        // Optional: Save explicitly via a Command instead
        [RelayCommand]
        private void ResetSettings()
        {
            _preferences.Remove(NotificationsKey);
            IsNotificationsEnabled = true;
        }
    }
}
