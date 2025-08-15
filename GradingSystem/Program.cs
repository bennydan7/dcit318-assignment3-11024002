using System;
using System.Collections.Generic;
using System.IO;

// Custom Exceptions
public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message) { }
}

// Student Class
public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Score { get; set; }

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName;
        Score = score;
    }

    public string GetGrade()
    {
        return Score switch
        {
            >= 80 and <= 100 => "A",
            >= 70 and <= 79 => "B",
            >= 60 and <= 69 => "C",
            >= 50 and <= 59 => "D",
            _ => "F"
        };
    }
}

// Processor Class
public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        var students = new List<Student>();

        using var reader = new StreamReader(inputFilePath);
        string line;
        int lineNumber = 0;

        while ((line = reader.ReadLine()) != null)
        {
            lineNumber++;
            var parts = line.Split(',');

            if (parts.Length != 3)
                throw new MissingFieldException($"Line {lineNumber}: Missing field(s).");

            if (!int.TryParse(parts[0].Trim(), out int id))
                throw new MissingFieldException($"Line {lineNumber}: Invalid ID format.");

            string fullName = parts[1].Trim();

            if (string.IsNullOrWhiteSpace(fullName))
                throw new MissingFieldException($"Line {lineNumber}: Full name is missing.");

            if (!int.TryParse(parts[2].Trim(), out int score))
                throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format.");

            students.Add(new Student(id, fullName, score));
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using var writer = new StreamWriter(outputFilePath);
        foreach (var student in students)
        {
            writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
        }
    }
}

// Program Entry
class Program
{
    static void Main()
    {
        var processor = new StudentResultProcessor();

        try
        {
            string inputFile = "students.txt";
            string outputFile = "report.txt";

            var students = processor.ReadStudentsFromFile(inputFile);
            processor.WriteReportToFile(students, outputFile);

            Console.WriteLine("Report generated successfully!");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Error: Input file not found.");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Score Error: {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"Data Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }
}
