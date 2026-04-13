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

    public async Task<Property> GetById(int id)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Property>> GetAll()
    {
        return await _context.Properties.ToListAsync();
    }

    public async Task Add(Property property)
    {
        await _context.Properties.AddAsync(property);
        await _context.SaveChangesAsync();
    }
}