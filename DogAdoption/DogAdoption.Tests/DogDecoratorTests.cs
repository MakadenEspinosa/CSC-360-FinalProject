namespace DogAdoption.Tests;

public class DogDecoratorTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void VaccinatedDecoratorAddsInformationWithoutChangingOriginalDog(bool useDachshund)
    {
        IDog dog = useDachshund ? new Dachshund() : new YorkshireTerrier();
        string originalDescription = dog.GetDescription();
        IDog decoratedDog = new VaccinatedDogDecorator(dog);

        Assert.Equal(dog.GetName(), decoratedDog.GetName());
        Assert.Equal($"{originalDescription} Vaccination status: Vaccinated.", decoratedDog.GetDescription());
        Assert.Equal(originalDescription, dog.GetDescription());
    }

    [Fact]
    public void VaccinatedDecoratorRejectsNullDog()
    {
        Assert.Throws<ArgumentNullException>(() => new VaccinatedDogDecorator(null!));
    }
}
