using PotterPotions.Core.Models;
using PotterPotions.Core.Services;
using PotterPotions.Core.ViewModels;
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

        public void CanFindShoppingCartItemIfExists()
        {
            //Arrange
            CartItem cartItem = new CartItem("Mandrake", 1, 10);
            _repository.AddItemToShoppingCart(cartItem);
            //Act
            var result = _repository.FindShoppingCartItemIfExists("Mandrake");
            //Assert
            Assert.NotNull(result);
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

    }
}
