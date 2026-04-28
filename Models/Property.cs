
namespace PropertyManagementAPI.Models;
using System.Text.Json.Serialization;

public class Property : BaseModel
{
    public string Name { get; set; }
    public string Address { get; set; }

    public int OwnerId { get; set; }
    public Owner Owner { get; set; }

    public int? TenantId { get; set; }

    [JsonIgnore]
    public Tenant? Tenant { get; set; }
}