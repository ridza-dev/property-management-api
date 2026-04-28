namespace PropertyManagementAPI.DTOs.Requests;

public class UpdatePropertyRequest
{
    public string Name { get; set; }
    public string Address { get; set; }

    public int OwnerId { get; set; }
    public int? TenantId { get; set; }
}