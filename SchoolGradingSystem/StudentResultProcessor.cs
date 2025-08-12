using System;
using System.Collections.Generic;
using System.IO;
using SchoolGradingSystem.Exceptions;

namespace SchoolGradingSystem
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            if (!File.Exists(inputFilePath))
                throw new FileNotFoundException(inputFilePath);

            using (var reader = new StreamReader(inputFilePath))
            {
                string? line;
                int lineNumber = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split(',');

                    if (parts.Length != 3)
                        throw new CustomMissingFieldException($"Line {lineNumber}: Expected 3 fields (ID, FullName, Score) but found {parts.Length}.");

                    // ID parse
                    if (!int.TryParse(parts[0].Trim(), out int id))
                        throw new CustomMissingFieldException($"Line {lineNumber}: Invalid ID format '{parts[0].Trim()}'.");

                    string fullName = parts[1].Trim();
                    if (string.IsNullOrEmpty(fullName))
                        throw new CustomMissingFieldException($"Line {lineNumber}: Name field is empty.");

                    // Score parse (this triggers InvalidScoreFormatException per assignment)
                    if (!int.TryParse(parts[2].Trim(), out int score))
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format '{parts[2].Trim()}'.");

                    // Optional: validate score range 0-100
                    if (score < 0 || score > 100)
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Score '{score}' is out of range (0-100).");

                    students.Add(new Student { Id = id, FullName = fullName, Score = score });
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                // Write header (optional) — remove if you prefer the exact single-line format only
                writer.WriteLine("ID\tName\t\t\tScore\tGrade");
                writer.WriteLine("--------------------------------------------------");

                foreach (var s in students)
                {
                    writer.WriteLine($"{s.Id}\t{s.FullName,-20}\t{s.Score}\t{s.GetGrade()}");
                }
            }
        }

        // Also keep the exact assignment-style single-line format if your grader expects it:
        public void WriteSimpleFormat(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                foreach (var s in students)
                {
                    writer.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
                }
            }
        }
    }
}
