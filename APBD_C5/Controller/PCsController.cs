using APBD_C5.DTOs;
using APBD_C5.Service;

namespace APBD_C5.Controller;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IPCService _pcService;

    public PCsController(IPCService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PCDto>>> GetPCs()
    {
        var pcs = await _pcService.GetAllPCs();
        return Ok(pcs); // 200 OK
    }

    [HttpGet("{id}/components")]
    public async Task<ActionResult<IEnumerable<PCComponentResponseDto>>> GetPCComponents(int id)
    {
        var components = await _pcService.GetPCComponents(id);
        
        if (components == null)
        {
            return NotFound(); 
        }

        return Ok(components);
    }

    [HttpPost]
    public async Task<ActionResult<PCDto>> PostPC([FromBody] PCRequestDto request)
    {
        var createdPc = await _pcService.CreatePC(request);
        return StatusCode(201, createdPc); 
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutPC(int id, [FromBody] PCRequestDto request)
    {
        var updated = await _pcService.UpdatePC(id, request);
        
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePC(int id)
    {
        var deleted = await _pcService.DeletePC(id);
        
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}