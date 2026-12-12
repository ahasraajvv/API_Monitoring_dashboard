using Microsoft.AspNetCore.Mvc; // gives web api tools 
using System.Diagnostics; // gives access to system tools like console, datetime, etc

namespace ApiMonitor.Api.Controllers;


[ApiController] //replaces (modelstate) and validate incoming input 
[Route("api/[controller]")] 
public class HealthTestController : ControllerBase
{
    [HttpGet("ping")]
    public async Task<IActionResult> PingAsync(

        string url = "https://example.com",
        int delayMs = 1500,
        CancellationToken ct = default) // sender hung up 
    {
        // step 5 : validate & prepare before waiting 

        if (delayMs < 0)
        {
            return BadRequest("delayMs cannot be negative");
        }

        int threadBefore = Environment.CurrentManagedThreadId;
        var sw = Stopwatch.StartNew();

        // step 6 : wait for the delay)

        await Task.Delay(delayMs, ct);

        sw.Stop();

        int threadAfter = Environment.CurrentManagedThreadId;

        return Ok(new
        {
            url,
            status = "Healthy",
            delayMs = sw.ElapsedMilliseconds,
            threadBefore,
            threadAfter
        });
    }    

}

