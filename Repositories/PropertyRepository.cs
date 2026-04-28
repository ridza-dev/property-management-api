using Microsoft.EntityFrameworkCore;
using PropertyManagementAPI.Data;
using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly AppDbContext _context;

    public PropertyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Property?> GetById(int id)
    {
        return await _context.Properties
            .Include(p => p.Owner)
            .Include(p => p.Tenant)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Property>> GetAll()
    {
        return await _context.Properties
            .Include(p => p.Owner)
            .Include(p => p.Tenant)
            .ToListAsync();
    }

    public async Task Add(Property property)
    {
        await _context.Properties.AddAsync(property);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Property property)
    {
        _context.Properties.Update(property);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(Property property)
    {
        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
    }
}