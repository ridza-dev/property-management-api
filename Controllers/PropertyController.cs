using Microsoft.AspNetCore.Mvc;
using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Models;
using PropertyManagementAPI.DTOs.Requests;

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

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(CreatePropertyRequest request)
    {
        var property = new Property
        {
            Name = request.Name,
            Address = request.Address,
            OwnerId = request.OwnerId,
            TenantId = request.TenantId
        };

        var created = await _propertyService.Add(property);
        return Ok(created);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _propertyService.GetAllProperties();
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var property = await _propertyService.GetById(id);
        if (property == null) return NotFound();

        return Ok(property);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePropertyRequest request)
    {
        var property = new Property
        {
            Name = request.Name,
            Address = request.Address,
            OwnerId = request.OwnerId,
            TenantId = request.TenantId
        };

        var success = await _propertyService.Update(id, property);
        if (!success) return NotFound();

        return Ok();
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _propertyService.Delete(id);
        if (!success) return NotFound();

        return Ok();
    }

    // ASSIGN TENANT
    [HttpPut("{id}/assign-tenant")]
    public async Task<IActionResult> AssignTenant(int id, AssignTenantRequest request)
    {
        var success = await _propertyService.AssignTenant(id, request.TenantId);

        if (!success)
            return NotFound();

        return Ok();
    }
}