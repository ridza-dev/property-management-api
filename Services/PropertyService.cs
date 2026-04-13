using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

    public async Task Add(Property property)
    {
        await _propertyRepo.Add(property);
    }

    public async Task AssignTenant(int propertyId, int tenantId)
    {
        var property = await _propertyRepo.GetById(propertyId);

        if (property == null)
            return;

        var tenant = new Tenant($"Tenant {tenantId}")
        {
            Id = tenantId
        };

        property.AssignTenant(tenant);

        await _propertyRepo.Add(property);
        // NOTE: later you should update instead of Add
    }

    public async Task<List<object>> GetAllProperties()
    {
        var properties = await _propertyRepo.GetAll();

        return properties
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