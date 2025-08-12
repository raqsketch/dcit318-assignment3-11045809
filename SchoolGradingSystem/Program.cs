using System;
using System.Collections.Generic;
using System.IO;
using SchoolGradingSystem.Exceptions;

namespace SchoolGradingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputFile = "students.txt";     // put students.txt in the same project folder
            string tableReport = "report.txt";     // table-style output
            string simpleReport = "report_simple.txt"; // example sentence format

            try
            {
                var processor = new StudentResultProcessor();
                List<Student> students = processor.ReadStudentsFromFile(inputFile);

                // write both formats (table for readability, simple for exact assignment example)
                processor.WriteReportToFile(students, tableReport);
                processor.WriteSimpleFormat(students, simpleReport);

                Console.WriteLine("Reports generated successfully:");
                Console.WriteLine($"   • Table report: {Path.GetFullPath(tableReport)}");
                Console.WriteLine($"   • Simple report: {Path.GetFullPath(simpleReport)}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("File error: The input file was not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score format: {ex.Message}");
            }
            catch (CustomMissingFieldException ex)
            {
                Console.WriteLine($"Missing field error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
