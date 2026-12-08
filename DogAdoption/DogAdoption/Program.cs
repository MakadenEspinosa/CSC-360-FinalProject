namespace DogAdoption
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose how to display dogs:");
            Console.WriteLine("1. Brief (name only)");
            Console.WriteLine("2. Detailed (name and description)");

            IDogDisplayStrategy strategy;
            while (true)
            {
                Console.Write("Enter 1 or 2: ");
                string? choice = Console.ReadLine();
                if (choice == null)
                {
                    Console.Error.WriteLine("No display choice was provided.");
                    Environment.ExitCode = 1;
                    return;
                }

                if (choice.Trim() == "1")
                {
                    strategy = new BriefDogDisplayStrategy();
                    break;
                }
                if (choice.Trim() == "2")
                {
                    strategy = new DetailedDogDisplayStrategy();
                    break;
                }

                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }

            DogDisplay display = new DogDisplay(strategy);

            // Create a dog factory for Dachshund
            DogFactory dachshundFactory = new DachshundFactory();
            IDog dachshund = dachshundFactory.CreateDog();
            display.Display(dachshund);
            // Create a dog factory for Yorkshire Terrier
            DogFactory yorkieFactory = new YorkieFactory();
            IDog yorkie = yorkieFactory.CreateDog();
            display.Display(yorkie);

            // Use detailed output so the decorator's added information is visible in both modes.
            DogDisplay decoratorDisplay = new DogDisplay(new DetailedDogDisplayStrategy());
            Console.WriteLine("\nDecorator demonstration (sample vaccination status):");
            Console.WriteLine("Before decoration:");
            decoratorDisplay.Display(dachshund);

            IDog vaccinatedDog = new VaccinatedDogDecorator(dachshund);
            Console.WriteLine("After decoration:");
            decoratorDisplay.Display(vaccinatedDog);

            Console.WriteLine("\nPress Enter to exit.");
            Console.ReadLine();
        }
    }
}
