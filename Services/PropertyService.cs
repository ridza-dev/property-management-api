using System.Collections.Generic;
using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;


namespace PropertyManagementAPI.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepo;

    public PropertyService(IPropertyRepository propertyRepo)
    {
        _propertyRepo = propertyRepo;
    }

    public void AssignTenant(int propertyId, int tenantId)
    {
        var property = _propertyRepo.GetById(propertyId);

        var tenant = new Tenant($"Tenant {tenantId}") { Id = tenantId };

        property.AssignTenant(tenant);
    }

    public List<object> GetAllProperties()
    {
        return _propertyRepo.GetAll()
            .Select(p => new
            {
                p.Id,
                p.Address,
                p.OwnerId,
                Tenant = p.Tenant?.Name
            })
            .Cast<object>()
            .ToList();
    }
}