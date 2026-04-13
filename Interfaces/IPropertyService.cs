using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Interfaces;

public interface IPropertyService
{
    Task Add(Property property);
    Task AssignTenant(int propertyId, int tenantId);
    Task<List<object>> GetAllProperties();
}