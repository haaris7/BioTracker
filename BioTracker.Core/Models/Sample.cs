namespace BioTracker.Core.Models;
public class Sample
{
    
    public Guid Id {get ; private set;}
    public string Name {get ; set;}
    public string Description {get ; set;}
    public DateTime CollectedAt {get ; set;}
    public SampleType Type {get ; set;}



    public Sample(string name, string description, SampleType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty", nameof(name));
        Name = name;
        Id = Guid.NewGuid();
        Description = description;
        CollectedAt = DateTime.UtcNow;
        Type = type;
    }


}

