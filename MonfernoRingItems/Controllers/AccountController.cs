
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Features.Authentication.GetUser;
using MonfernoRingItems.Models.Authentication;

namespace MonfernoRingItems.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly ISender _sender;

    public AccountController(UserManager<User> userManager, ISender sender)
    {
        _userManager = userManager;
        _sender = sender;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(
            request.Email);

        if (existingUser != null){
            return Conflict(new{message = "Email is already registered."});
        }

        var user = new User
        {
            firstName = request.FirstName,
            lastName = request.LastName,
            Email = request.Email,
            UserName = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user,request.Password);

        if (!result.Succeeded){
            return BadRequest(new {
                errors = result.Errors.Select(error => error.Description)
            });
        }


        return StatusCode(201, new {
            message = "Account successfully created.",
            userId = user.Id,
            email = user.Email
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken CancellationToken)
    {
        //Check ini gimana logicnya
        var userId = _userManager.GetUserId(User);
        if (!Guid.TryParse(userId, out var id)) return Unauthorized();

        var result = await _sender.Send(new GetUserQuery(id), CancellationToken);
        return Ok(result);
    }
}
