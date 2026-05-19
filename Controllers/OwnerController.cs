using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropertyManagementAPI.Data;
using PropertyManagementAPI.DTOs.Requests;
using PropertyManagementAPI.DTOs.Responses;
using PropertyManagementAPI.Models;
using System.Threading.Tasks;

namespace PropertyManagementAPI.Controllers;

[ApiController]
[Route("api/owners")]
public class OwnerController : ControllerBase
{
    private readonly AppDbContext _context;

    public OwnerController(AppDbContext context)
    {
        _context = context;
    }

    // CREATE OWNER
    [HttpPost]
    public async Task<IActionResult> Create(CreateOwnerRequest request)
    {
        

        
        // DTO to Model
        var owner = new Owner
        {
            Name = request.Name
        };

        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();

        // Model to DTO
        var response = new OwnerResponseDto
        {
            Id = owner.Id,
            Name = owner.Name
        };

        return Ok(response);
    }

    // GET ALL OWNERS
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var owners = await _context.Owners
            .Select(o => new OwnerResponseDto
            {
                Id = o.Id,
                Name = o.Name
            })
            .ToListAsync();

        return Ok(owners);
    }
}