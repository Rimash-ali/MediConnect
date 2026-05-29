namespace MediConnect.Models;

public class Patient
{
    public Patient(string patientID, string name, string phoneNumber)
    {
        PatientID = patientID;
        Name = name;
        PhoneNumber = phoneNumber;
    }

    public string PatientID { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }

    public override string ToString()
    {
        return $"Patient ID: {PatientID} | Name: {Name} | Phone: {PhoneNumber}";
    }
}
