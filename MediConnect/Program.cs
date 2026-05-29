using MediConnect.Models;
using MediConnect.Services;

namespace MediConnect;

public static class Program
{
    private static readonly ClinicSystem Clinic = new();

    public static void Main(string[] args)
    {
        Clinic.PopulateSampleData();

        bool running = true;
        while (running)
        {
            ShowMenu();
            string? input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    AddDoctor();
                    break;
                case "2":
                    AddWard();
                    break;
                case "3":
                    AssignDoctorToWard();
                    break;
                case "4":
                    RegisterPatient();
                    break;
                case "5":
                    ScheduleAppointment();
                    break;
                case "6":
                    ListWardDetails();
                    break;
                case "7":
                    ListAllAppointments();
                    break;
                case "8":
                    ListPatientsOfWard();
                    break;
                case "0":
                    Console.WriteLine("Exiting MediConnect Solutions. Goodbye!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("-1 Invalid input. Please enter a valid option from the menu.");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.Write("Press Enter to return to the menu...");
                Console.ReadLine();
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("       MediConnect Solutions Menu       ");
        Console.WriteLine("========================================");
        Console.WriteLine(" 1. Add Doctor");
        Console.WriteLine(" 2. Add Ward");
        Console.WriteLine(" 3. Assign Doctor to Ward");
        Console.WriteLine(" 4. Register Patient");
        Console.WriteLine(" 5. Schedule Appointment");
        Console.WriteLine(" 6. List Ward Details");
        Console.WriteLine(" 7. List All Appointments");
        Console.WriteLine(" 8. List Patients of a Ward");
        Console.WriteLine(" 0. Exit");
        Console.WriteLine("========================================");
        Console.Write("Enter option: ");
    }

    private static void AddDoctor()
    {
        Console.WriteLine("--- Add Doctor ---");
        Console.Write("Enter Doctor ID (e.g. D55): ");
        string id = ReadRequired();
        Console.Write("Enter Name: ");
        string name = ReadRequired();
        Console.Write("Enter License Number: ");
        string license = ReadRequired();
        Console.Write("Enter Specialization: ");
        string specialization = ReadRequired();

        PrintResult(Clinic.AddDoctor(id, name, license, specialization));
    }

    private static void AddWard()
    {
        Console.WriteLine("--- Add Ward ---");
        Console.Write("Enter Ward ID (e.g. W03): ");
        string id = ReadRequired();
        Console.Write("Enter Ward Name: ");
        string name = ReadRequired();
        Console.Write("Enter Max Capacity: ");
        if (!int.TryParse(Console.ReadLine(), out int capacity))
        {
            Console.WriteLine("-1 Invalid capacity. Please enter a number.");
            return;
        }

        Console.Write("Ward Type - Enter 1 for Surgery Room, 2 for ICU: ");
        string typeInput = ReadRequired();
        if (typeInput == "1")
        {
            Console.Write("Enter Operating Table Count: ");
            if (!int.TryParse(Console.ReadLine(), out int tableCount))
            {
                Console.WriteLine("-1 Invalid table count. Please enter a number.");
                return;
            }

            PrintResult(Clinic.AddSurgeryRoom(id, name, capacity, tableCount));
            return;
        }

        if (typeInput == "2")
        {
            Console.Write("Enter Ventilator Count: ");
            if (!int.TryParse(Console.ReadLine(), out int ventilatorCount))
            {
                Console.WriteLine("-1 Invalid ventilator count. Please enter a number.");
                return;
            }

            PrintResult(Clinic.AddICU(id, name, capacity, ventilatorCount));
            return;
        }

        Console.WriteLine("-1 Invalid ward type selected.");
    }

    private static void AssignDoctorToWard()
    {
        Console.WriteLine("--- Assign Doctor to Ward ---");
        if (!Clinic.Doctors.Any())
        {
            Console.WriteLine("-1 No doctors registered yet. Please add a doctor first.");
            return;
        }

        if (!Clinic.Wards.Any())
        {
            Console.WriteLine("-1 No wards available yet. Please add a ward first.");
            return;
        }

        Console.WriteLine("Available Doctors:");
        foreach (Doctor doctor in Clinic.Doctors)
        {
            Console.WriteLine("  " + doctor);
        }

        Console.WriteLine();
        Console.WriteLine("Available Wards:");
        foreach (Ward ward in Clinic.Wards)
        {
            Console.WriteLine("  " + ward);
        }

        Console.WriteLine();
        Console.Write("Enter Doctor ID to assign: ");
        string doctorID = ReadRequired();
        Console.Write("Enter Ward ID to assign to: ");
        string wardID = ReadRequired();

        PrintResult(Clinic.AssignDoctorToWard(doctorID, wardID));
    }

    private static void RegisterPatient()
    {
        Console.WriteLine("--- Register Patient ---");
        Console.Write("Enter Patient ID (e.g. P99): ");
        string id = ReadRequired();
        Console.Write("Enter Name: ");
        string name = ReadRequired();
        Console.Write("Enter Phone Number: ");
        string phone = ReadRequired();

        PrintResult(Clinic.RegisterPatient(id, name, phone));
    }

    private static void ScheduleAppointment()
    {
        Console.WriteLine("--- Schedule Appointment ---");
        if (!Clinic.Patients.Any())
        {
            Console.WriteLine("-1 No patients registered yet. Please register a patient first.");
            return;
        }

        IReadOnlyList<Ward> availableWards = Clinic.Wards.Where(ward => ward.AssignedDoctor is not null).ToList();
        if (!availableWards.Any())
        {
            Console.WriteLine("-1 No wards have a doctor assigned yet. Please assign a doctor first.");
            return;
        }

        Console.WriteLine("Registered Patients:");
        foreach (Patient patient in Clinic.Patients)
        {
            Console.WriteLine("  " + patient);
        }

        Console.WriteLine();
        Console.WriteLine("Wards available for appointment:");
        foreach (Ward ward in availableWards)
        {
            Console.WriteLine("  " + ward);
        }

        Console.WriteLine();
        Console.Write("Enter Patient ID: ");
        string patientID = ReadRequired();
        Console.Write("Enter Ward ID: ");
        string wardID = ReadRequired();
        Console.Write("Enter Date (e.g. 2025-06-15): ");
        string date = ReadRequired();

        PrintResult(Clinic.ScheduleAppointment(patientID, wardID, date));
    }

    private static void ListWardDetails()
    {
        Console.WriteLine("--- Ward Details ---");
        if (!Clinic.Wards.Any())
        {
            Console.WriteLine("No wards registered yet.");
            return;
        }

        foreach (string detail in Clinic.GetWardDetails())
        {
            Console.WriteLine(detail);
        }
    }

    private static void ListAllAppointments()
    {
        Console.WriteLine("--- All Appointments ---");
        if (!Clinic.Appointments.Any())
        {
            Console.WriteLine("No appointments scheduled yet.");
            return;
        }

        foreach (string detail in Clinic.GetAppointmentDetails())
        {
            Console.WriteLine(detail);
            Console.WriteLine("----------------------------------------");
        }
    }

    private static void ListPatientsOfWard()
    {
        Console.WriteLine("--- List Patients of a Specific Ward ---");
        if (!Clinic.Wards.Any())
        {
            Console.WriteLine("No wards registered yet.");
            return;
        }

        Console.WriteLine("Available Wards:");
        foreach (Ward ward in Clinic.Wards)
        {
            Console.WriteLine($"  {ward.WardID} - {ward.Name}");
        }

        Console.WriteLine();
        Console.Write("Enter Ward ID: ");
        string wardID = ReadRequired();
        Ward? wardToFind = Clinic.FindWard(wardID);
        if (wardToFind is null)
        {
            Console.WriteLine("-1 Error: Ward not found. Please check the ID and try again.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Patients in {wardToFind.Name} ({wardToFind.WardID}):");
        List<Patient> wardPatients = Clinic.GetPatientsForWard(wardID).ToList();
        if (!wardPatients.Any())
        {
            Console.WriteLine("No patients found for this ward.");
            return;
        }

        foreach (Patient patient in wardPatients)
        {
            Console.WriteLine("  " + patient);
        }
    }

    private static string ReadRequired()
    {
        return Console.ReadLine() ?? string.Empty;
    }

    private static void PrintResult(OperationResult result)
    {
        Console.WriteLine(result.Message);
    }
}
