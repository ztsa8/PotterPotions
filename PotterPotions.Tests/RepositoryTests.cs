using PotterPotions.Core.Models;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;
using System.Collections.ObjectModel;
using Xunit;

namespace PotterPotions.Tests
{
    public class RepositoryTests
    {
        private readonly Repository _repository;

        public RepositoryTests()
        {
            _repository = new Repository();
        }

        [Fact]

        public void CanAddIngredientToRepository()
        {
            //Arrange
            Ingredient ingredient = new Ingredient("Lemon", 10);
            //Act
            _repository.AddIngredient(ingredient);
            int result = _repository.Ingredients.Count;
            //Assert
            Assert.Equal(12, result);
        }

        [Fact]

        public void CanGetAllIngredientsFromRepository()
        {
            //Arrange
            Ingredient ingredient1 = new Ingredient("Lemon", 10);
            Ingredient ingredient2 = new Ingredient("Sugar", 5);
            _repository.AddIngredient(ingredient1);
            _repository.AddIngredient(ingredient2);
            //Act
            List<Ingredient> ingredients = _repository.GetAllIngredients();
            int result = ingredients.Count;
            //Assert
            Assert.Equal(13, result);
        }

        [Fact]
        public void CanFindShoppingCartItemIfExists()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            
            var result = _repository.FindShoppingCartItemIfExists("Mandrake");
            //Assert
            Assert.Contains(result, _repository.ShoppingCart);
        }

        [Fact]
        public void CanReturnCorrectNumberOfCartItemsInShoppingCart()
        {
            //Arrange
            CartItem cartItem1 = new CartItem("Mandrake", 1, 10);
            CartItem cartItem2 = new CartItem("Bezoar", 2, 20);
            _repository.AddItemToShoppingCart(cartItem1);
            _repository.AddItemToShoppingCart(cartItem2);
            //Act
            ObservableCollection<CartItem> shoppingCartItems = _repository.GetAllCartItemsInShoppingCart();
            int result = shoppingCartItems.Count;
            //Assert
            Assert.Equal(2, result);
        }



        [Fact]
        public void CanReturnNullIfShoppingCartItemDoesNotExist()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            var result = _repository.FindShoppingCartItemIfExists("Unicorn Hair");
            //Assert
            Assert.Null(result);
        }


        [Fact]
        public void Can_Add_Cart_Item_To_Shopping_Cart()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);

            //Act
            _repository.AddItemToShoppingCart(cartItem);
            int result = _repository.ShoppingCart.Count;

            //Assert
            Assert.Equal(1, result);
        }

        [Fact]
        public void Can_Increment_Cart_Item_Quantity()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            _repository.IncrementShoppingCartItem(cartItem);
            int result = cartItem.Quantity;
            //Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void Can_Remove_Cart_Item_From_Shopping_Cart()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            _repository.RemoveItemFromShoppingCart(cartItem);
            int result = _repository.ShoppingCart.Count;
            //Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void Can_Update_Cart_Item_Quantity()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            _repository.UpdateItemQuantityInShoppingCart(cartItem, 5);
            int result = cartItem.Quantity;
            //Assert
            Assert.Equal(5, result);
        }

        [Fact]
        public void Can_Clear_Shopping_Cart()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            _repository.ClearShoppingCart();
            int result = _repository.ShoppingCart.Count;
            //Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void Can_Add_Potion_To_SavedPotionsToMake()
        {
            //Arrange
            Potion potion = new Potion("Invisibility Potion", "Lemon juice, soap water, cobalt chloride");
            //Act
            _repository.AddPotionToSavedPotionsToMake(potion);
            int result = _repository.SavedPotionsToMake.Count;
            //Assert
            Assert.Equal(1, result);
        }

        [Fact]
        public void Can_Remove_Potion_From_SavedPotionsToMake()
        {
            //Arrange
            Potion potion = new Potion("Invisibility Potion", "Lemon juice, soap water, cobalt chloride");
            _repository.AddPotionToSavedPotionsToMake(potion);
            //Act
            _repository.RemovePotionFromSavedPotionsToMake(potion);
            int result = _repository.SavedPotionsToMake.Count;
            //Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void Can_Get_All_SavedPotionsToMake()
        {
            //Arrange
            Potion potion1 = new Potion("Invisibility Potion", "Lemon juice, soap water, cobalt chloride");
            Potion potion2 = new Potion("Love Potion", "Rose petals, honey, vanilla extract");
            _repository.AddPotionToSavedPotionsToMake(potion1);
            _repository.AddPotionToSavedPotionsToMake(potion2);
            //Act
            ObservableCollection<Potion> savedPotions = _repository.GetAllSavedPotionsToMake();
            int result = savedPotions.Count;
            //Assert
            Assert.Equal(2, result);
        }

    }
}
