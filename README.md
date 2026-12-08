# CSC-360-FinalProject

## DogAdoption Application

This C# console application demonstrates one design pattern from each category using a dog-adoption example:

- **Creational:** Factory Method creates dogs.
- **Structural:** Decorator adds information to a dog.
- **Behavioral:** Strategy chooses how dogs are displayed.

### How to Run

1. Clone the repository.
2. Open the solution in Visual Studio 2022.
3. Build and run the project with .NET 8 installed.

Alternatively, run `dotnet run --project DogAdoption\DogAdoption\DogAdoption.csproj` from the repository root.

Enter `1` for brief output or `2` for detailed output. After displaying both dogs, the program shows a separate before-and-after decorator demonstration using detailed output. Its vaccination status is sample data.

### Unit Tests

The xUnit tests cover factory-created breeds, decorator behavior and null handling, and strategy selection and output. Run them from the repository root with:

```powershell
dotnet test .\DogAdoption\DogAdoption.sln --logger "console;verbosity=normal"
```

The first run restores the test packages. In Visual Studio, open the solution and use **Test > Test Explorer** to run and show the tests. The interactive menu is not covered by these unit tests.

### Project Structure

- `DogAdoption/` - Contains the main application code, including the factory and dog classes.
- `DogAdoption/DogAdoption.Tests/` - Contains unit tests for the three patterns.
- `README.md` - Project documentation.

### Factory Method: Dog Creation

- `DogFactory` is the abstract creator and defines `CreateDog`.
- `DachshundFactory` and `YorkieFactory` are concrete creators.
- `IDog` is the product interface; `Dachshund` and `YorkshireTerrier` are concrete products.

Each factory encapsulates creation of its dog. Adding another breed requires a product and factory, plus a change to the client to select or use the new factory.

### Decorator: Vaccination Information

- `IDog` is the component interface; `Dachshund` and `YorkshireTerrier` are concrete components.
- `DogDecorator` implements `IDog` and delegates to a wrapped dog.
- `VaccinatedDogDecorator` adds vaccination information to the wrapped dog's description.
- `Program` is the client: it wraps a factory-created dog and displays it before and after decoration.

The original dog is unchanged. Other decorators can add different information without creating a subclass for every combination of breed and feature.

### Strategy Pattern: Dog Display

The application also uses the Strategy pattern to choose how dog information is displayed. When prompted, enter `1` for the brief display (name only) or `2` for the detailed display (name and description). An invalid choice prompts you to try again.

- `IDogDisplayStrategy` is the strategy interface.
- `BriefDogDisplayStrategy` and `DetailedDogDisplayStrategy` are the concrete strategies.
- `DogDisplay` is the context: it holds the chosen strategy and delegates displaying each dog to it.
- `Program` selects the strategy based on the user's choice and supplies it to the context.

The existing factories still create the dogs; the strategy controls only how they are displayed. Additional display formats can be added by implementing `IDogDisplayStrategy` and making the new option available in `Program`.
