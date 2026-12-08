namespace DogAdoption.Tests;

public class DogDisplayStrategyTests
{
    [Fact]
    public void ContextPassesDogToSelectedStrategy()
    {
        IDog dog = new Dachshund();
        RecordingStrategy strategy = new RecordingStrategy();
        DogDisplay display = new DogDisplay(strategy);

        display.Display(dog);

        Assert.Same(dog, strategy.DisplayedDog);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StrategiesDisplayTheExpectedDogInformation(bool detailed)
    {
        IDog dog = new Dachshund();
        IDogDisplayStrategy strategy = detailed
            ? new DetailedDogDisplayStrategy()
            : new BriefDogDisplayStrategy();
        DogDisplay display = new DogDisplay(strategy);
        TextWriter originalOutput = Console.Out;
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetOut(output);
            display.Display(dog);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        string expected = $"Dog Name: {dog.GetName()}{Environment.NewLine}";
        if (detailed)
        {
            expected += $"Description: {dog.GetDescription()}{Environment.NewLine}";
        }
        Assert.Equal(expected, output.ToString());
    }

    private class RecordingStrategy : IDogDisplayStrategy
    {
        public IDog? DisplayedDog { get; private set; }

        public void Display(IDog dog)
        {
            DisplayedDog = dog;
        }
    }
}
