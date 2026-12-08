using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using PotterPotions.Core.Interfaces;
using PotterPotions.Core.Messages;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;
using SQLite;

namespace PotterPotions
{
    public partial class App : Application, IRecipient<FontSizeChangedMessage>
    {
        public App(ISettingsService settingsService)
        {


            InitializeComponent();
            // 1. Set initial font size from the service
            ApplyFontSize(settingsService.BaseFontSize);

            // 2. Register to receive live updates
            WeakReferenceMessenger.Default.Register<GlobalFontSizeChangedMessage>(this);
            

            //double globalFontSize = Preferences.Default.Get("GlobalFontSize", (double)14d);
            //Application.Current!.Resources["GlobalFontSize"] = globalFontSize;

        }

        public void Receive(GlobalFontSizeChangedMessage message)
        {
            ApplyFontSize(message.Value);
        }

        private void ApplyFontSize(double baseSize)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Resources["AppFontSize"] = baseSize;
                Resources["HeaderFontSize"] = baseSize * 1.5;
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

    }
}