using System.Collections.Generic;

namespace PropertyManagementAPI.Interfaces;

public interface IPropertyService
{
    void AssignTenant(int propertyId, int tenantId);
    List<object> GetAllProperties();
}