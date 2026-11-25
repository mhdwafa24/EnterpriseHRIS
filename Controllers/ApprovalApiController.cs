using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseHRIS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApprovalApiController : ControllerBase
{
    private readonly IApprovalService _approvalService;
    private readonly ICurrentUserService _currentUserService;

    public ApprovalApiController(IApprovalService approvalService, ICurrentUserService currentUserService)
    {
        _approvalService = approvalService;
        _currentUserService = currentUserService;
    }

    [HttpPost("decide")]
    public async Task<IActionResult> Decide([FromBody] ApprovalDecisionRequest req)
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null)
            return BadRequest(new { success = false, message = "Harus login sebagai pegawai yang berwenang untuk melakukan approval." });

        var result = await _approvalService.ProcessActionAsync(req.InstanceId, emp.Id, req.Action, req.Notes);
        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new { success = true, message = result.Message });
    }
}

public class ApprovalDecisionRequest
{
    public Guid InstanceId { get; set; }
    public string Action { get; set; } = "Approved"; // Approved, Rejected, RevisionRequested
    public string? Notes { get; set; }
}
