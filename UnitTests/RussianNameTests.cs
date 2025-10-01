using Core;

namespace UnitTests
{
    public class RussianNameTests {

        [Theory]
        [InlineData("123")]
        [InlineData("abc dfe")]
        public void ShouldThrowWhenCreateNameWithInvalidValue(string lastName) {
            // arrange
            var action = () => new RussianName("FirstName", lastName, null);

            // action & assert
            Assert.Throws<ArgumentException>(action);
        }
    }
}
