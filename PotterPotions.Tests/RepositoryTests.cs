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
        public void Can_Add_Cart_Item_To_Shopping_Cart()
        {
            //Arrange
            CartItem cartItem = new CartItem("Banana", 1, 10);

            //Act
            _repository.AddItemToShoppingCart(cartItem);
            int result = _repository.ShoppingCart.Count;

            //Assert
            Assert.Equal(1, result);
        }
    }
}
