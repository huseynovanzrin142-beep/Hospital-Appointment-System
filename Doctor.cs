using Collection_Task;

public class Doctor
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? WorkExperience { get; set; }

    public Calendar? Calendar { get; set; }

    public Doctor(string name, string surname)
    {
        Name = name;
        Surname = surname;
        Calendar = new Calendar();
    }

    public override string ToString()
    {
        return $"Name: {Name}, Surname: {Surname}, Experience: {WorkExperience}";
    }
}
