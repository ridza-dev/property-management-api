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
        try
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
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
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

        if (property == null)
        {
            return NotFound(new
            {
                message = "Property not found"
            });
        }

        return Ok(property);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePropertyRequest request)
    {
        try
        {
            var property = new Property
            {
                Name = request.Name,
                Address = request.Address,
                OwnerId = request.OwnerId,
                TenantId = request.TenantId
            };

            var success = await _propertyService.Update(id, property);

            if (!success)
            {
                return NotFound(new
                {
                    message = "Property not found"
                });
            }

            return Ok(new
            {
                message = "Property updated successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _propertyService.Delete(id);

        if (!success)
        {
            return NotFound(new
            {
                message = "Property not found"
            });
        }

        return Ok(new
        {
            message = "Property deleted successfully"
        });
    }

    // ASSIGN TENANT
    [HttpPut("{id}/assign-tenant")]
    public async Task<IActionResult> AssignTenant(int id, AssignTenantRequest request)
    {
        try
        {
            var success = await _propertyService.AssignTenant(id, request.TenantId);

            if (!success)
            {
                return NotFound(new
                {
                    message = "Property not found"
                });
            }

            return Ok(new
            {
                message = "Tenant assigned successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}