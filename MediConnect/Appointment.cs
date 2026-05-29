namespace MediConnect.Models;

public class Appointment
{
    public Appointment(string appointmentID, Patient patient, Ward ward, string date)
    {
        AppointmentID = appointmentID;
        Patient = patient;
        Ward = ward;
        Date = date;
    }

    public string AppointmentID { get; set; }
    public Patient Patient { get; set; }
    public Ward Ward { get; set; }
    public string Date { get; set; }

    public override string ToString()
    {
        string doctorName = Ward.AssignedDoctor is null ? "None" : Ward.AssignedDoctor.Name;
        return $"Appointment ID : {AppointmentID}{Environment.NewLine}" +
               $"  Patient       : {Patient}{Environment.NewLine}" +
               $"  Ward          : {Ward.Name} ({Ward.WardID}){Environment.NewLine}" +
               $"  Doctor        : {doctorName}{Environment.NewLine}" +
               $"  Date          : {Date}";
    }
}
