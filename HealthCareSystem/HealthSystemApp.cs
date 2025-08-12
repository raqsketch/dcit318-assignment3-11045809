   public class HealthSystemApp
   {
       private Repository<Patient> _patientRepo = new Repository<Patient>();
       private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
       private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

       public void SeedData()
       {
           // Add Patients
           _patientRepo.Add(new Patient(111, "Racheal Owusu", 23, "Male"));
           _patientRepo.Add(new Patient(222, "Jennifer Ablorh", 55, "Female"));
           _patientRepo.Add(new Patient(305, "Tommey Bless", 30, "Female"));

           // Add Prescriptions
           _prescriptionRepo.Add(new Prescription(1, 111, "Medication A", DateTime.Now));
           _prescriptionRepo.Add(new Prescription(2, 222, "Medication B", DateTime.Now));
           _prescriptionRepo.Add(new Prescription(3, 305, "Medication C", DateTime.Now));
           _prescriptionRepo.Add(new Prescription(4, 3, "Medication D", DateTime.Now));
           _prescriptionRepo.Add(new Prescription(5, 3, "Medication E", DateTime.Now));
       }

       public void BuildPrescriptionMap()
       {
           foreach (var prescription in _prescriptionRepo.GetAll())
           {
               if (!_prescriptionMap.ContainsKey(prescription.PatientId))
               {
                   _prescriptionMap[prescription.PatientId] = new List<Prescription>();
               }
               _prescriptionMap[prescription.PatientId].Add(prescription);
           }
       }

       public void PrintAllPatients()
       {
           Console.WriteLine("Patients:");
           foreach (var patient in _patientRepo.GetAll())
           {
               Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Age: {patient.Age}, Gender: {patient.Gender}");
           }
       }

       public void PrintPrescriptionsForPatient(int patientId)
       {
           if (_prescriptionMap.TryGetValue(patientId, out var prescriptions))
           {
               Console.WriteLine($"Prescriptions for Patient ID {patientId}:");
               foreach (var prescription in prescriptions)
               {
                   Console.WriteLine($"ID: {prescription.Id}, Medication: {prescription.MedicationName}, Date Issued: {prescription.DateIssued}");
               }
           }
           else
           {
               Console.WriteLine($"No prescriptions found for Patient ID {patientId}.");
           }
       }
   }
   