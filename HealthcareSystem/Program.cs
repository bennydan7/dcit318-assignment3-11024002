using System;
using System.Collections.Generic;
using System.Linq;

public class Repository<T>
{
    private List<T> _items = new List<T>();

    public void Add(T item) => _items.Add(item);

    public List<T> GetAll() => new List<T>(_items);

    public T? GetById(Func<T, bool> predicate) => _items.FirstOrDefault(predicate);

    public bool Remove(Func<T, bool> predicate)
    {
        T? itemToRemove = _items.FirstOrDefault(predicate);
        if (itemToRemove != null)
        {
            return _items.Remove(itemToRemove);
        }
        return false;
    }
}

public class Patient
{
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Gender { get; }

    public Patient(int id, string name, int age, string gender)
    {
        Id = id;
        Name = name;
        Age = age;
        Gender = gender;
    }

    public override string ToString() => 
        $"Patient ID: {Id}, Name: {Name}, Age: {Age}, Gender: {Gender}";
}

public class Prescription
{
    public int Id { get; }
    public int PatientId { get; }
    public string MedicationName { get; }
    public DateTime DateIssued { get; }

    public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
    {
        Id = id;
        PatientId = patientId;
        MedicationName = medicationName;
        DateIssued = dateIssued;
    }

    public override string ToString() => 
        $"Prescription ID: {Id}, Medication: {MedicationName}, Date Issued: {DateIssued.ToShortDateString()}";
}

public class HealthSystemApp
{
    private Repository<Patient> _patientRepo = new Repository<Patient>();
    private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
    private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

    public void SeedData()
    {
        _patientRepo.Add(new Patient(1, "John Doe", 45, "Male"));
        _patientRepo.Add(new Patient(2, "Jane Smith", 32, "Female"));
        _patientRepo.Add(new Patient(3, "Robert Johnson", 60, "Male"));

        _prescriptionRepo.Add(new Prescription(101, 1, "Lisinopril", new DateTime(2023, 1, 10)));
        _prescriptionRepo.Add(new Prescription(102, 1, "Metformin", new DateTime(2023, 2, 15)));
        _prescriptionRepo.Add(new Prescription(103, 2, "Amoxicillin", new DateTime(2023, 3, 5)));
        _prescriptionRepo.Add(new Prescription(104, 3, "Atorvastatin", new DateTime(2023, 4, 20)));
        _prescriptionRepo.Add(new Prescription(105, 3, "Levothyroxine", new DateTime(2023, 5, 12)));
    }

    public void BuildPrescriptionMap()
    {
        _prescriptionMap = _prescriptionRepo.GetAll()
            .GroupBy(p => p.PatientId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public List<Prescription> GetPrescriptionsByPatientId(int patientId)
    {
        if (_prescriptionMap.TryGetValue(patientId, out List<Prescription>? prescriptions))
        {
            return prescriptions;
        }
        return new List<Prescription>();
    }

    public void PrintAllPatients()
    {
        Console.WriteLine("All Patients:");
        foreach (Patient patient in _patientRepo.GetAll())
        {
            Console.WriteLine(patient);
        }
        Console.WriteLine();
    }

    public void PrintPrescriptionsForPatient(int patientId)
    {
        Console.WriteLine($"Prescriptions for Patient ID: {patientId}");
        List<Prescription> prescriptions = GetPrescriptionsByPatientId(patientId);
        
        if (prescriptions.Count == 0)
        {
            Console.WriteLine("No prescriptions found.");
            return;
        }

        foreach (Prescription prescription in prescriptions)
        {
            Console.WriteLine(prescription);
        }
        Console.WriteLine();
    }
}

public class Program
{
    public static void Main()
    {
        HealthSystemApp app = new HealthSystemApp();
        
        app.SeedData();
        app.BuildPrescriptionMap();
        
        app.PrintAllPatients();
        app.PrintPrescriptionsForPatient(1); // John Doe's prescriptions
    }
}