using System.ComponentModel.DataAnnotations;
namespace PropertyManagementAPI.DTOs.Requests;


public class AssignTenantRequest
{
    [Required]
    [Range(1,int.MaxValue)]
    public int TenantId { get; set; }
}