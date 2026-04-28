using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropertyManagementAPI.Data;
using PropertyManagementAPI.DTOs.Requests;
using PropertyManagementAPI.DTOs.Responses;
using PropertyManagementAPI.Models;
using System.Threading.Tasks;

namespace PropertyManagementAPI.Controllers;

[ApiController]
[Route("api/tenants")]
public class TenantController : ControllerBase
{
    private readonly AppDbContext _context;

    public TenantController(AppDbContext context)
    {
        _context = context;
    }

    // CREATE TENANT
    [HttpPost]
    public async Task<IActionResult> Create(CreateTenantRequest request)
    {
        // DTO to Model
        var tenant = new Tenant
        {
            Name = request.Name
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync();

        // Model to DTO
        var response = new TenantResponseDto
        {
            Id = tenant.Id,
            Name = tenant.Name
        };

        return Ok(response);
    }

    // GET ALL TENANTS
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tenants = await _context.Tenants
            .Select(t => new TenantResponseDto
            {
                Id = t.Id,
                Name = t.Name
            })
            .ToListAsync();

        return Ok(tenants);
    }
}