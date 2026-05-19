using System.ComponentModel.DataAnnotations;
namespace PropertyManagementAPI.DTOs.Requests;

public class UpdatePropertyRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [Range(1,int.MaxValue)] 
    public int OwnerId { get; set; }

    public int? TenantId { get; set; }
}