public class Student
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Course { get; set; }
    public string StudentId { get; set; }
    public string Gender { get; set; }
    public string Residence { get; set; }

    public void Study()
    {
        Console.WriteLine($"{FirstName} {LastName} is studying.");
    }
}
