namespace PropertyManagementAPI.Models;
using System.Text.Json.Serialization;


public class Tenant : BaseModel
{
    public string Name { get; set; }

    // Optional: reverse navigation (nice to have)
    [JsonIgnore]
    public List<Property> Properties { get; set; } = new();
}