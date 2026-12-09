using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using PotterPotions.Core.Interfaces;
using PotterPotions.Core.Messages;
using PotterPotions.Core.Models;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;
using SQLite;

namespace PotterPotions
{
    public partial class App : Application, IRecipient<GlobalFontSizeChangedMessage>
    {
        private readonly ISettingsService _settingsService;
        private readonly Repository _repository;

        public App(ISettingsService settingsService, Repository repository)
        {
            _settingsService = settingsService;
            _repository = repository;

            InitializeComponent();
            // 1. Set initial font size from the service
            ApplyFontSize(settingsService.GlobalFontSize);

            // 2. Register to receive live updates
            WeakReferenceMessenger.Default.Register<GlobalFontSizeChangedMessage>(this);
            

            //double globalFontSize = Preferences.Default.Get("GlobalFontSize", (double)14d);
            //Application.Current!.Resources["GlobalFontSize"] = globalFontSize;

        }


        protected override async void OnStart()
        {
            base.OnStart();
            // add list of Ingredients hardcoded
            List<Ingredient> ingredients = new List<Ingredient>()
            {
                new Ingredient("Mandrake", 10),
                new Ingredient("Bezoar", 20),
                new Ingredient("Powdered Unicorn Horn", 15),
                new Ingredient("Mistletoe berries", 5),
                new Ingredient("Fire seeds", 25),
                new Ingredient("Powdered Graphorn horn", 30),
                new Ingredient("Billywig stings", 12),
                new Ingredient("Chizpurfle carapaces", 8),
                new Ingredient("Liquorice roots", 3),
                new Ingredient("Castor oil", 7),
                new Ingredient("Extract of Gurdyroot", 18)
            };
            foreach (Ingredient ingredient in ingredients)
            {
                _repository.AddIngredient(ingredient);
            }

        }

        public void Receive(GlobalFontSizeChangedMessage message)
        {
            ApplyFontSize(message.GlobalFontSize);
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