
using CommunityToolkit.Mvvm.ComponentModel;
using PotterPotions.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;


namespace PotterPotions.Core.Services
{
    public class Repository
    {

        /// <summary>
        /// Gets the collection of saved potions that the user wants to make. This collection is used to generate the list of ingredients needed for those potions.
        /// </summary>
        public ObservableCollection<Potion> SavedPotionsToMake { get; } = new();


        /// <summary>
        /// "A list of all of the ingredients and their allocated prices that my app knows about in a general form"
        /// </summary>
        public List<Ingredient> Ingredients { get; } = new();

        /// <summary>
        /// A collection representing the user's shopping cart
        /// </summary>
        public ObservableCollection<CartItem> ShoppingCart { get; } = new();

        /// <summary>
        /// Sum of all individual item prices in collection ShoppingCart
        /// </summary>
        public int TotalCartPrice => ShoppingCart.Sum(item => item.Price);

        public Repository()
        {


            // Initialize the Ingredients collection with some sample ingredients and prices
            Ingredients = new List<Ingredient>()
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


            //ShoppingCart.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalCartPrice));


        }


        //Methods for List Ingredients
        public void AddIngredient(Ingredient ingredient)
        {
            Ingredients.Add(ingredient);
        }

        public List<Ingredient> GetAllIngredients()
        {
            return Ingredients;
        }


        //Methods for Observable Collection ShoppingCart


        public void AddOrUpdateShoppingCartItem(Ingredient ingredient)
        {
            // will return null if there is no matching item
            CartItem? item = FindShoppingCartItemIfExists(ingredient.Name);


            // if item is not null there is an item already, so we just want to increment
            if (item is not null)
            {
                IncrementShoppingCartItem(item);
            }
            else
            {
                // there is no item for that ingredient yet, so we can create a new one
                CartItem newItem = new CartItem(ingredient.Name, 1, ingredient.Price);
                AddItemToShoppingCart(newItem);
            }
        }

        public CartItem? FindShoppingCartItemIfExists(string ingredientName)
        {
            // will return null if nothing is found that's why the return value is CartItem?
            CartItem cartItem = ShoppingCart.FirstOrDefault(cartItem => cartItem.IngredientName == ingredientName);
            return cartItem;
        }

        //if CartItem is null, then there is no item in the shopping cart for that ingredient yet, so we can create a new one.
        public void AddItemToShoppingCart(CartItem newCartItem)
        {
            ShoppingCart.Add(newCartItem);        
        }






        public void IncrementShoppingCartItem(CartItem item)
        {
            item.Quantity++;
        }



        public void RemoveItemFromShoppingCart(CartItem item)
        {
            ShoppingCart.Remove(item);
        }

        public void UpdateItemQuantityInShoppingCart(CartItem item, int newQuantity)
        {
            if (newQuantity <= 0)
            {
                ShoppingCart.Remove(item);
            }
            else
            {
                item.Quantity = newQuantity;
            }
        }


        public void ClearShoppingCart()
        {
            ShoppingCart.Clear();
        }


        public ObservableCollection<CartItem> GetAllCartItemsInShoppingCart()
        {
            // just returns the already existing observable collection
            return ShoppingCart;
        }


        //Methods for SavedPotionsToMake
        public void AddPotionToSavedPotionsToMake(Potion newPotion)
        {
            SavedPotionsToMake.Add(newPotion);
        }

        public void RemovePotionFromSavedPotionsToMake(Potion potionToRemove)
        {
            SavedPotionsToMake.Remove(potionToRemove);
        }

        public ObservableCollection<Potion> GetAllSavedPotionsToMake()
        {
            return SavedPotionsToMake;
        }

    }
}
