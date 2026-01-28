using Microsoft.AspNetCore.Mvc;

namespace CsharpPairingChallenge.API;

[ApiController]
[Route("api")]
public class VersionController: Controller
{
    [HttpGet("version")]
    public string GetVersion()
    {
        return "0.42";
    }
}