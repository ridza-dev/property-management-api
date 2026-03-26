namespace PropertyManagementAPI.Models;

public class Tenant : BaseEntity
{
    public string Name { get; private set; }

    public Tenant(string name)
    {
        Name = name;
    }
}