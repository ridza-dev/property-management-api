using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Interfaces;

public interface IPropertyRepository
{
    Task<Property?> GetById(int id);
    Task<List<Property>> GetAll();
    Task Add(Property property);
    Task Update(Property property);
    Task Delete(Property property);
}