using Microsoft.AspNetCore.Mvc;
using SelfMarket.Presentation.Wrappers;

namespace SelfMarket.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
internal sealed class Test : ControllerBase {
    [HttpPost]
    public IActionResult Get([FromBody] Example a) => Ok(ApiResponse<Example>.Ok(a));
}

public sealed record Example {
    public string Name { get; init; } = string.Empty;
}