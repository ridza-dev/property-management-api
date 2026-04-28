namespace PropertyManagementAPI.DTOs.Responses;

public class PropertyResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }

    public int OwnerId { get; set; }
    public string OwnerName { get; set; }

    public int? TenantId { get; set; }
    public string? TenantName { get; set; }
}