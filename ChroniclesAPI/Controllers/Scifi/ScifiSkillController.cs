using ChroniclesAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChroniclesAPI.Controllers;

[ApiController]
[Route("api/scifi/[controller]")]
[Authorize]

public class ScifiSkillController : ControllerBase {
    private readonly ScifiSkillService _scifiSkillService;

    public ScifiSkillController(ScifiSkillService scifiSkillService) {
        _scifiSkillService = scifiSkillService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllScifiSkills() {
        var skills = await _scifiSkillService.GetAllScifiSkillsAsync();
        return Ok(skills);
    }

}