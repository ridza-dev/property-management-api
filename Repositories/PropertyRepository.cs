using System.Collections.Generic;
using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;



namespace PropertyManagementAPI.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly List<Property> _properties = new();

    public PropertyRepository()
    {
        _properties.Add(new Property("KL Street 1", 1) { Id = 1 });
    }

    public Property GetById(int id)
    {
        return _properties.First(p => p.Id == id);
    }

    public List<Property> GetAll()
    {
        return _properties;
    }

    public void Add(Property property)
    {
        property.Id = _properties.Count + 1;
        _properties.Add(property);
    }
}