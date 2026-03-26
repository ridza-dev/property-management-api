using Microsoft.AspNetCore.Mvc;
using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;


namespace PropertyManagementAPI.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertyController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly IPropertyRepository _propertyRepo;

    public PropertyController(
        IPropertyService propertyService,
        IPropertyRepository propertyRepo)
    {
        _propertyService = propertyService;
        _propertyRepo = propertyRepo;
    }

    [HttpPost]
    public IActionResult Create(Property property)
    {
        _propertyRepo.Add(property);
        return Ok(property);
    }

    [HttpPost("{id}/assign-tenant")]
    public IActionResult AssignTenant(int id)
    {
        _propertyService.AssignTenant(id, 1);
        return Ok();
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_propertyService.GetAllProperties());
    }
}