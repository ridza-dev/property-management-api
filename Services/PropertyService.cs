using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;
using PropertyManagementAPI.DTOs.Responses;
using PropertyManagementAPI.Data;   // your DbContext namespace
using Microsoft.EntityFrameworkCore;

namespace PropertyManagementAPI.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepo;
    private readonly AppDbContext _context;

    public PropertyService(IPropertyRepository propertyRepo, AppDbContext context)
    {
        _propertyRepo = propertyRepo;
        _context = context;
    }

    public async Task<Property> Add(Property property)
    {

        var ownerExists = await _context.Owners.AnyAsync(o => o.Id == property.OwnerId);

        if (!ownerExists)
        {
            throw new Exception("Owner does not exist");
        }

        if (property.TenantId.HasValue)
        {
            var tenantExists = await _context.Tenants.AnyAsync(t => t.Id == property.TenantId.Value);
         
            if (!tenantExists)
            {
                throw new Exception("Tenant does not exist");
            }
        }


        await _propertyRepo.Add(property);
        return property;
    }

    public async Task<List<PropertyResponseDto>> GetAllProperties()
    {
        return await _context.Properties
            .Include(p => p.Owner)
            .Include(p => p.Tenant)
            .Select(p => new PropertyResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Address = p.Address,
                OwnerId = p.OwnerId,
                OwnerName = p.Owner.Name,
                TenantId = p.TenantId,
                TenantName = p.Tenant != null ? p.Tenant.Name : null
            })
            .ToListAsync();
    }

    public async Task<Property?> GetById(int id)
    {
        return await _propertyRepo.GetById(id);
    }

    public async Task<bool> Update(int id, Property updated)
    {
        var property = await _propertyRepo.GetById(id);
        if (property == null) return false;

        property.Name = updated.Name;
        property.Address = updated.Address;

        await _propertyRepo.Update(property);
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var property = await _propertyRepo.GetById(id);
        if (property == null) return false;

        await _propertyRepo.Delete(property);
        return true;
    }

    public async Task<bool> AssignTenant(int propertyId, int tenantId)
    {
        var property = await _propertyRepo.GetById(propertyId);
        if (property == null) return false;

        // simple version: just assign tenantId
        property.TenantId = tenantId;

        await _propertyRepo.Update(property);
        return true;
    }
}