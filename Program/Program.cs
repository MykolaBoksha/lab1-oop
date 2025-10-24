using System;

class Program
{
    static void Main()
    {
        FileManager fm = new FileManager();

        if (!System.IO.File.Exists("students.txt"))
        {
            Student[] students = new Student[]
            {
                new Student { FirstName="Maria", LastName="Ivanova", Course=1, Gender="female", Residence="3.215", StudentId="AB123456" },
                new Student { FirstName="Petro", LastName="Petrenko", Course=2, Gender="male", Residence="home", StudentId="CD654321" },
                new Student { FirstName="Olena", LastName="Shevchenko", Course=1, Gender="female", Residence="2.114", StudentId="EF987654" },
                new Student { FirstName="Andriy", LastName="Koval", Course=1, Gender="male", Residence="home", StudentId="GH123789" },
                new Student { FirstName="Iryna", LastName="Bondar", Course=1, Gender="female", Residence="5.301", StudentId="IJ321456" }
            };

            fm.SaveStudents(students);
            Console.WriteLine("Файл students.txt створено. Запусти програму ще раз, щоб зчитати дані.\n");
            return;
        }

        Student[] read = fm.ReadStudents();

        Console.WriteLine("\nЗчитано студентiв:");
        foreach (var s in read)
        {
            Console.WriteLine($"{s.FirstName} {s.LastName}, курс={s.Course}, стать={s.Gender}, проживання={s.Residence}");
        }

        int count = 0;
        foreach (var s in read)
        {
            if (s.Gender == "female" && s.Course == 1 && s.Residence.Contains("."))
                count++;
        }

        Console.WriteLine($"\nKiлькiсть студенток 1-го курсу, якi проживають у гуртожитку: {count}");
    }
}
