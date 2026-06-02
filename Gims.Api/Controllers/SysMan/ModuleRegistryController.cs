using Microsoft.AspNetCore.Mvc;
using Gims.App.SysMan.Dto;

    [ApiController]
    [Route("api/sysman/registry")]
    public class ModuleRegistryController : ControllerBase
    {
    [HttpGet("modules")]
    public IActionResult GetModuleRegistry()
    {
        return Ok(new[]
        {
            new { Key = "sysman", Name = "System Management" },
            new { Key = "claims", Name = "Claims" },
            new { Key = "customer", Name = "Customer Relation" },
            new { Key = "billing", Name = "Billing Manager" },
            new { Key = "document", Name = "Document  Manager" },
            new { Key = "policy", Name = "Policy Administration" },
            new { Key = "reporter", Name = "Report Manager" }
        });
    }
    }