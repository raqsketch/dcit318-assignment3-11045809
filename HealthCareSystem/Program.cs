   class Program
   {
       static void Main(string[] args)
       {
           HealthSystemApp healthSystemApp = new HealthSystemApp();
           healthSystemApp.SeedData();
           healthSystemApp.BuildPrescriptionMap();
           healthSystemApp.PrintAllPatients();

           // Example: Print prescriptions for a specific patient
           Console.WriteLine("\nEnter Patient ID to view prescriptions:");
           int patientId = int.Parse(Console.ReadLine() ?? "0");
           healthSystemApp.PrintPrescriptionsForPatient(patientId);
       }
   }
   
