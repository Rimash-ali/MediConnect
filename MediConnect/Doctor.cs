namespace MediConnect.Models;

public class Doctor
{
    public Doctor(string doctorID, string name, string licenseNumber, string specialization)
    {
        DoctorID = doctorID;
        Name = name;
        LicenseNumber = licenseNumber;
        Specialization = specialization;
    }

    public string DoctorID { get; set; }
    public string Name { get; set; }
    public string LicenseNumber { get; set; }
    public string Specialization { get; set; }

    public override string ToString()
    {
        return $"Doctor ID: {DoctorID} | Name: {Name} | License: {LicenseNumber} | Specialization: {Specialization}";
    }
}
