namespace ServiceContracts
{
    public interface ICitiesService
    {
        Guid ServiceInstanceId { get; }

        //Here we will not create any constructor because interfaces cannot have constructors and also we will create only the method signature without any body, that we want to implement in the Service classes.
        List<string> GetCities();
    }
}
