using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Poddy.Data;
using Poddy.DTOs;
using Poddy.Models;
using Poddy.Services;
using System.Security.Claims;

namespace Poddy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessController : ControllerBase
{
    private readonly PoddyDbContext _context;
    private readonly IAiService _aiService;

    public BusinessController(PoddyDbContext context, IAiService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    [HttpPost]
    public async Task<ActionResult<BusinessResponse>> CreateBusiness(CreateBusinessRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var business = new Business
        {
            Name = request.Name,
            Category = request.Category,
            Subcategory = request.Subcategory,
            Address = request.Address,
            UserId = userId.Value
        };

        _context.Businesses.Add(business);
        await _context.SaveChangesAsync();

        return Ok(new BusinessResponse(
            business.Id,
            business.Name,
            business.Category,
            business.Subcategory,
            business.Address,
            business.About,
            business.CreatedAt,
            business.UpdatedAt
        ));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BusinessResponse>> UpdateBusiness(int id, UpdateBusinessRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var business = await _context.Businesses
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId.Value);

        if (business == null)
        {
            return NotFound();
        }

        business.Name = request.Name;
        business.Category = request.Category;
        business.Subcategory = request.Subcategory;
        business.Address = request.Address;
        business.About = request.About;
        business.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new BusinessResponse(
            business.Id,
            business.Name,
            business.Category,
            business.Subcategory,
            business.Address,
            business.About,
            business.CreatedAt,
            business.UpdatedAt
        ));
    }

    [HttpPost("{id}/generate-description")]
    public async Task<ActionResult<GenerateDescriptionResponse>> GenerateDescription(int id)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var business = await _context.Businesses
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId.Value);

        if (business == null)
        {
            return NotFound();
        }

        try
        {
            var description = await _aiService.GenerateBusinessDescriptionAsync(
                business.Name,
                business.Category,
                business.Subcategory
            );

            // Update the business with the generated description
            business.About = description;
            business.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new GenerateDescriptionResponse(description));
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to generate description. Please try again later.");
        }
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
