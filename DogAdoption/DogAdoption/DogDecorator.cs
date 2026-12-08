namespace DogAdoption
{
    public abstract class DogDecorator : IDog
    {
        private readonly IDog dog;

        protected DogDecorator(IDog dog)
        {
            ArgumentNullException.ThrowIfNull(dog);
            this.dog = dog;
        }

        public virtual string GetName()
        {
            return dog.GetName();
        }

        public virtual string GetDescription()
        {
            return dog.GetDescription();
        }
    }
}
