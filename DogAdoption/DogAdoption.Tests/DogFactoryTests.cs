namespace DogAdoption.Tests;

public class DogFactoryTests
{
    [Fact]
    public void DachshundFactoryCreatesDachshund()
    {
        DogFactory factory = new DachshundFactory();

        IDog dog = factory.CreateDog();

        Assert.IsType<Dachshund>(dog);
    }

    [Fact]
    public void YorkieFactoryCreatesYorkshireTerrier()
    {
        DogFactory factory = new YorkieFactory();

        IDog dog = factory.CreateDog();

        Assert.IsType<YorkshireTerrier>(dog);
    }
}
