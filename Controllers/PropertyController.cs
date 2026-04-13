using Microsoft.AspNetCore.Mvc;
using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertyController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertyController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Property property)
    {
        await _propertyService.Add(property);
        return Ok(property);
    }

    [HttpPost("{id}/assign-tenant")]
    public IActionResult AssignTenant(int id)
    {
        _propertyService.AssignTenant(id, 1);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _propertyService.GetAllProperties();
        return Ok(result);
    }
}