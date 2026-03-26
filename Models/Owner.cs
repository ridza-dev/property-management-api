namespace PropertyManagementAPI.Models;

public class Owner : BaseEntity
{
    public string Name { get; private set; }

    public Owner(string name)
    {
        Name = name;
    }
}