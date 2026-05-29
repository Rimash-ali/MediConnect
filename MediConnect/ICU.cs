namespace MediConnect.Models;

public class ICU : Ward
{
    public ICU(string wardID, string name, int maxCapacity, int ventilatorCount)
        : base(wardID, name, maxCapacity)
    {
        VentilatorCount = ventilatorCount;
    }

    public int VentilatorCount { get; set; }

    public override string ToString()
    {
        string doctorInfo = AssignedDoctor is null ? "None" : AssignedDoctor.Name;
        return $"[ICU] ID: {WardID} | Name: {Name} | Capacity: {MaxCapacity} | Ventilators: {VentilatorCount} | Doctor: {doctorInfo}";
    }
}
