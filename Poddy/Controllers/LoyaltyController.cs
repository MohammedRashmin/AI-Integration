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
public class LoyaltyController : ControllerBase
{
    private readonly PoddyDbContext _context;
    private readonly IAiService _aiService;

    public LoyaltyController(PoddyDbContext context, IAiService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    [HttpPost("{businessId}/suggestions")]
    public async Task<ActionResult<LoyaltySuggestionsResponse>> GetSuggestions(int businessId)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var business = await _context.Businesses
            .FirstOrDefaultAsync(b => b.Id == businessId && b.UserId == userId.Value);

        if (business == null)
        {
            return NotFound();
        }

        try
        {
            var suggestions = await _aiService.GenerateLoyaltySuggestionsAsync(
                business.Category,
                business.Subcategory
            );

            // Create or update loyalty program with suggestions
            var loyaltyProgram = await _context.LoyaltyPrograms
                .FirstOrDefaultAsync(lp => lp.BusinessId == businessId);

            if (loyaltyProgram == null)
            {
                loyaltyProgram = new LoyaltyProgram
                {
                    BusinessId = businessId,
                    WelcomeGift = suggestions.WelcomeGift,
                    SilverReward = suggestions.SilverReward,
                    GoldReward = suggestions.GoldReward,
                    Status = LoyaltyStatus.Draft
                };
                _context.LoyaltyPrograms.Add(loyaltyProgram);
            }
            else
            {
                loyaltyProgram.WelcomeGift = suggestions.WelcomeGift;
                loyaltyProgram.SilverReward = suggestions.SilverReward;
                loyaltyProgram.GoldReward = suggestions.GoldReward;
                loyaltyProgram.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new LoyaltySuggestionsResponse(
                suggestions.WelcomeGift,
                suggestions.SilverReward,
                suggestions.GoldReward
            ));
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to generate loyalty suggestions. Please try again later.");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LoyaltyProgramResponse>> UpdateLoyalty(int id, UpdateLoyaltyRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var loyaltyProgram = await _context.LoyaltyPrograms
            .Include(lp => lp.Business)
            .FirstOrDefaultAsync(lp => lp.Id == id && lp.Business.UserId == userId.Value);

        if (loyaltyProgram == null)
        {
            return NotFound();
        }

        loyaltyProgram.WelcomeGift = request.WelcomeGift;
        loyaltyProgram.SilverReward = request.SilverReward;
        loyaltyProgram.GoldReward = request.GoldReward;
        loyaltyProgram.Status = LoyaltyStatus.Active;
        loyaltyProgram.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new LoyaltyProgramResponse(
            loyaltyProgram.Id,
            loyaltyProgram.WelcomeGift,
            loyaltyProgram.SilverReward,
            loyaltyProgram.GoldReward,
            loyaltyProgram.Status.ToString(),
            loyaltyProgram.CreatedAt,
            loyaltyProgram.UpdatedAt
        ));
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
