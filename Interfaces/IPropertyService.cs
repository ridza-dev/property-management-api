using PropertyManagementAPI.Models;
using PropertyManagementAPI.DTOs.Responses;

namespace PropertyManagementAPI.Interfaces;

public interface IPropertyService
{
    Task<Property> Add(Property property);

    Task<List<PropertyResponseDto>> GetAllProperties();

    Task<Property?> GetById(int id);

    Task<bool> Update(int id, Property property);

    Task<bool> Delete(int id);

    Task<bool> AssignTenant(int propertyId, int tenantId);
}