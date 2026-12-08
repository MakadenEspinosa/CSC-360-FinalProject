namespace DogAdoption
{
    public class VaccinatedDogDecorator : DogDecorator
    {
        public VaccinatedDogDecorator(IDog dog) : base(dog)
        {
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()} Vaccination status: Vaccinated.";
        }
    }
}
