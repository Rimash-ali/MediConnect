using MediConnect.Models;

namespace MediConnect.Services;

public class ClinicSystem
{
    private readonly List<Doctor> doctors = new();
    private readonly List<Patient> patients = new();
    private readonly List<Ward> wards = new();
    private readonly List<Appointment> appointments = new();

    public IReadOnlyList<Doctor> Doctors => doctors;
    public IReadOnlyList<Patient> Patients => patients;
    public IReadOnlyList<Ward> Wards => wards;
    public IReadOnlyList<Appointment> Appointments => appointments;

    public void PopulateSampleData()
    {
        if (doctors.Count > 0 || patients.Count > 0 || wards.Count > 0 || appointments.Count > 0)
        {
            return;
        }

        AddDoctor("D01", "Dr. Alice Smith", "LIC-1001", "Cardiology");
        AddDoctor("D02", "Dr. Bob Jones", "LIC-1002", "Neurology");
        AddDoctor("D03", "Dr. Carol White", "LIC-1003", "General Surgery");

        AddSurgeryRoom("W01", "Main Surgery", 10, 4);
        AddICU("W02", "Critical Care ICU", 8, 6);

        AssignDoctorToWard("D01", "W01");
        AssignDoctorToWard("D02", "W02");

        RegisterPatient("P01", "John Doe", "555-1234");
        RegisterPatient("P02", "Jane Roe", "555-5678");

        ScheduleAppointment("P01", "W01", "2025-06-01");
        ScheduleAppointment("P02", "W02", "2025-06-02");
    }

    public OperationResult AddDoctor(string doctorID, string name, string licenseNumber, string specialization)
    {
        if (string.IsNullOrWhiteSpace(doctorID) || string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(licenseNumber) || string.IsNullOrWhiteSpace(specialization))
        {
            return OperationResult.Fail("-1 Error: Doctor details cannot be empty.");
        }

        if (FindDoctor(doctorID) is not null)
        {
            return OperationResult.Fail("-1 Error: A doctor with that ID already exists.");
        }

        doctors.Add(new Doctor(doctorID.Trim(), name.Trim(), licenseNumber.Trim(), specialization.Trim()));
        return OperationResult.Ok("Doctor added successfully.");
    }

    public OperationResult AddSurgeryRoom(string wardID, string name, int maxCapacity, int operatingTableCount)
    {
        if (!IsValidWardInput(wardID, name, maxCapacity))
        {
            return OperationResult.Fail("-1 Error: Ward details are invalid.");
        }

        if (operatingTableCount < 0)
        {
            return OperationResult.Fail("-1 Error: Operating table count cannot be negative.");
        }

        if (FindWard(wardID) is not null)
        {
            return OperationResult.Fail("-1 Error: A ward with that ID already exists.");
        }

        wards.Add(new SurgeryRoom(wardID.Trim(), name.Trim(), maxCapacity, operatingTableCount));
        return OperationResult.Ok("Surgery Room added successfully.");
    }

    public OperationResult AddICU(string wardID, string name, int maxCapacity, int ventilatorCount)
    {
        if (!IsValidWardInput(wardID, name, maxCapacity))
        {
            return OperationResult.Fail("-1 Error: Ward details are invalid.");
        }

        if (ventilatorCount < 0)
        {
            return OperationResult.Fail("-1 Error: Ventilator count cannot be negative.");
        }

        if (FindWard(wardID) is not null)
        {
            return OperationResult.Fail("-1 Error: A ward with that ID already exists.");
        }

        wards.Add(new ICU(wardID.Trim(), name.Trim(), maxCapacity, ventilatorCount));
        return OperationResult.Ok("ICU added successfully.");
    }

    public OperationResult AssignDoctorToWard(string doctorID, string wardID)
    {
        Doctor? doctor = FindDoctor(doctorID);
        if (doctor is null)
        {
            return OperationResult.Fail("-1 Error: Doctor not found. Please check the ID and try again.");
        }

        Ward? ward = FindWard(wardID);
        if (ward is null)
        {
            return OperationResult.Fail("-1 Error: Ward not found. Please check the ID and try again.");
        }

        ward.AssignedDoctor = doctor;
        return OperationResult.Ok($"Success: {doctor.Name} has been assigned to {ward.Name}.");
    }

    public OperationResult RegisterPatient(string patientID, string name, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(patientID) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phoneNumber))
        {
            return OperationResult.Fail("-1 Error: Patient details cannot be empty.");
        }

        if (FindPatient(patientID) is not null)
        {
            return OperationResult.Fail("-1 Error: A patient with that ID already exists.");
        }

        patients.Add(new Patient(patientID.Trim(), name.Trim(), phoneNumber.Trim()));
        return OperationResult.Ok("Patient registered successfully.");
    }

    public OperationResult ScheduleAppointment(string patientID, string wardID, string date)
    {
        Patient? patient = FindPatient(patientID);
        if (patient is null)
        {
            return OperationResult.Fail("-1 Error: Patient not found. Please check the ID and try again.");
        }

        Ward? ward = FindWard(wardID);
        if (ward is null)
        {
            return OperationResult.Fail("-1 Error: Ward not found. Please check the ID and try again.");
        }

        if (ward.AssignedDoctor is null)
        {
            return OperationResult.Fail("-1 Error: The selected ward has no doctor assigned. Appointment cannot be scheduled.");
        }

        if (string.IsNullOrWhiteSpace(date))
        {
            return OperationResult.Fail("-1 Error: Appointment date cannot be empty.");
        }

        string appointmentID = $"A{appointments.Count + 1:D2}";
        appointments.Add(new Appointment(appointmentID, patient, ward, date.Trim()));
        return OperationResult.Ok($"Appointment {appointmentID} scheduled successfully for {patient.Name} in {ward.Name}.");
    }

    public IEnumerable<string> GetWardDetails()
    {
        return wards.Select(ward => ward.ToString());
    }

    public IEnumerable<string> GetAppointmentDetails()
    {
        return appointments.Select(appointment => appointment.ToString());
    }

    public IEnumerable<Patient> GetPatientsForWard(string wardID)
    {
        return appointments
            .Where(appointment => string.Equals(appointment.Ward.WardID, wardID, StringComparison.OrdinalIgnoreCase))
            .Select(appointment => appointment.Patient)
            .DistinctBy(patient => patient.PatientID);
    }

    public Doctor? FindDoctor(string doctorID)
    {
        return doctors.FirstOrDefault(doctor => string.Equals(doctor.DoctorID, doctorID?.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public Patient? FindPatient(string patientID)
    {
        return patients.FirstOrDefault(patient => string.Equals(patient.PatientID, patientID?.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public Ward? FindWard(string wardID)
    {
        return wards.FirstOrDefault(ward => string.Equals(ward.WardID, wardID?.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsValidWardInput(string wardID, string name, int maxCapacity)
    {
        return !string.IsNullOrWhiteSpace(wardID) &&
               !string.IsNullOrWhiteSpace(name) &&
               maxCapacity > 0;
    }
}
