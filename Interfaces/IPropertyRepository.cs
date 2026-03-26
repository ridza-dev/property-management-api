using System.Collections.Generic;
using PropertyManagementAPI.Models;



namespace PropertyManagementAPI.Interfaces;

public interface IPropertyRepository
{
	Property GetById(int id);
	List<Property> GetAll();
	void Add(Property property);
}