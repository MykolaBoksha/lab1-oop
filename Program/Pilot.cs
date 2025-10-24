public class Pilot
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public void Fly()
    {
        Console.WriteLine($"{FirstName} {LastName} is flying a plane.");
    }
}
