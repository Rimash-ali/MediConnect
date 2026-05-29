namespace MediConnect.Models;

public class SurgeryRoom : Ward
{
    public SurgeryRoom(string wardID, string name, int maxCapacity, int operatingTableCount)
        : base(wardID, name, maxCapacity)
    {
        OperatingTableCount = operatingTableCount;
    }

    public int OperatingTableCount { get; set; }

    public override string ToString()
    {
        string doctorInfo = AssignedDoctor is null ? "None" : AssignedDoctor.Name;
        return $"[Surgery Room] ID: {WardID} | Name: {Name} | Capacity: {MaxCapacity} | Operating Tables: {OperatingTableCount} | Doctor: {doctorInfo}";
    }
}
