using AutoFixture;
using AutoFixture.Kernel;
using Core;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace UnitTests
{
    public class PersonStorageCacheDecoratorTests
    {
        private readonly IPersonStorage _mock;
        private readonly PersonStorageCacheDecorator _decorator;
        private readonly Fixture _fixture;

        public PersonStorageCacheDecoratorTests()
        {
            _mock = Substitute.For<IPersonStorage>();
            _decorator = new PersonStorageCacheDecorator(_mock);
            _fixture = new Fixture();

            _fixture.Customizations.Add(
                new TypeRelay(
                    typeof(IName),
                    typeof(AmericanName)));
        }

        [Fact]
        public void ShouldReturnPersonWhenGetById()
        {
            // arrange
            var person = new Teacher(1, new RussianName("A", "B", "C"), DateTime.Now.AddYears(25)); // _fixture.Create<Teacher>();
            _mock.GetPersonById(Arg.Any<int>()).Returns(person);

            // act
            var result = _decorator.GetPersonById(2);

            // assert
            Assert.Equal(person, result);
        }

        [Fact]
        public void ShouldThrowExceptionOnError()
        {
            // arrange
            var person = new Teacher(1, new RussianName("A", "B", "C"), DateTime.Now.AddYears(25)); // _fixture.Create<Teacher>();
            _mock.GetPersonById(Arg.Any<int>()).Throws<Exception>();

            // act
            var action = () => _decorator.GetPersonById(2);

            // assert
            Assert.Throws<Exception>(action);
            Assert.Empty(_decorator.Cache);
        }
    }
}
