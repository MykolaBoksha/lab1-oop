public class Musician
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public void PlayMusic()
    {
        Console.WriteLine($"{FirstName} {LastName} is playing music.");
    }
}
