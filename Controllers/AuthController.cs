using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseHRIS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ICurrentUserService _currentUserService;

    public AuthController(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    [HttpPost("switch-user")]
    public IActionResult SwitchUser([FromForm] string username, [FromForm] string? returnUrl)
    {
        _currentUserService.SetActiveUser(username);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return Redirect("/");
    }

    [HttpGet("current")]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            userId = _currentUserService.CurrentUserId,
            username = _currentUserService.CurrentUsername,
            role = _currentUserService.CurrentRole.ToString(),
            employee = _currentUserService.CurrentEmployee != null ? new
            {
                id = _currentUserService.CurrentEmployee.Id,
                nik = _currentUserService.CurrentEmployee.Nik,
                name = _currentUserService.CurrentEmployee.FullName,
                department = _currentUserService.CurrentEmployee.Department?.Name,
                position = _currentUserService.CurrentEmployee.Position?.Title
            } : null
        });
    }
}
