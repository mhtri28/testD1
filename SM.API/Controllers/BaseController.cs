using Microsoft.AspNetCore.Mvc;

namespace SM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "v1")]
public abstract class BaseController : ControllerBase;