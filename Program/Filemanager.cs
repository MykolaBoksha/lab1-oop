using System;
using System.IO;

public class FileManager
{
    private string filePath = "students.txt";

    public void SaveStudents(Student[] students)
    {
        using (StreamWriter sw = new StreamWriter(filePath, false))
        {
            foreach (var s in students)
            {
                sw.WriteLine($"Student {s.FirstName}{s.LastName}");
                sw.WriteLine($"{{ \"firstname\": \"{s.FirstName}\", \"lastname\": \"{s.LastName}\", \"course\": \"{s.Course}\", \"gender\": \"{s.Gender}\", \"residence\": \"{s.Residence}\", \"studentId\": \"{s.StudentId}\" }};");
            }
        }
    }

    public Student[] ReadStudents()
    {
        string[] lines = File.ReadAllLines(filePath);
        int count = 0;
        foreach (string line in lines)
            if (line.StartsWith("Student"))
                count++;

        Student[] students = new Student[count];
        int index = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("Student") && i + 1 < lines.Length)
            {
                string json = lines[i + 1].Trim();

                Student s = new Student();
                s.FirstName = GetValue(json, "firstname");
                s.LastName = GetValue(json, "lastname");
                s.Course = int.Parse(GetValue(json, "course"));
                s.Gender = GetValue(json, "gender");
                s.Residence = GetValue(json, "residence");
                s.StudentId = GetValue(json, "studentId");

                students[index++] = s;
            }
        }
        return students;
    }

    private string GetValue(string line, string key)
    {
        string pattern = $"\"{key}\":";
        int start = line.IndexOf(pattern);
        if (start == -1)
            return "";

        start = line.IndexOf('"', start + pattern.Length);
        if (start == -1)
            return "";

        start++;
        int end = line.IndexOf('"', start);
        if (end == -1)
            return "";

        return line.Substring(start, end - start);
    }
}
