namespace PropertyManagementAPI.Models;

public class Property : BaseEntity
{
    public string Address { get; private set; }
    public int OwnerId { get; private set; }
    public Tenant? Tenant { get; private set; }

    public Property(string address, int ownerId)
    {
        Address = address;
        OwnerId = ownerId;
    }

    public void AssignTenant(Tenant tenant)
    {
        Tenant = tenant;
    }
}