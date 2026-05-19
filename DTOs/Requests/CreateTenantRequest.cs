
using System.ComponentModel.DataAnnotations;
namespace PropertyManagementAPI.DTOs.Requests;

public class CreateTenantRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}