namespace MediConnect.Models;

public abstract class Ward
{
    protected Ward(string wardID, string name, int maxCapacity)
    {
        WardID = wardID;
        Name = name;
        MaxCapacity = maxCapacity;
    }

    public string WardID { get; set; }
    public string Name { get; set; }
    public int MaxCapacity { get; set; }
    public Doctor? AssignedDoctor { get; set; }

    public abstract override string ToString();
}
