namespace PropertyManagementAPI.DTOs.Requests;

public class CreatePropertyRequest
{
	public string Name { get; set; }
	public string Address { get; set; }

	public int OwnerId { get; set; }
	public int? TenantId { get; set; }
}