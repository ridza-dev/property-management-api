namespace PropertyManagementAPI.Models;
using System.Text.Json.Serialization;

public class Owner : BaseModel
{
    public string Name { get; set; }

    // One owner  many properties
    [JsonIgnore]
    public List<Property> Properties { get; set; } = new();
}