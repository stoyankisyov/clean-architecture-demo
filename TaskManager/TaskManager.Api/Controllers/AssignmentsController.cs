using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Mappers;
using TaskManager.Api.Models;
using TaskManager.Services.Interfaces;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssignmentsController(IAssignmentService assignmentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AssignmentContract contract)
    {
        var assignment = await assignmentService.Create(contract.ToDomainModel());
        
        return Ok(assignment.ToContract());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id)
    {
        var assignment = await assignmentService.Get(id);
        
        return Ok(assignment.ToContract());
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var assignments = await assignmentService.GetAll();

        return Ok(assignments.ToContractList());
    }

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
    {
        var overdue = await assignmentService.GetOverdue();
        
        return Ok(overdue.ToContractList());
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetFiltered([FromQuery] int? categoryId, [FromQuery] int? statusId)
    {
        var assignments = await assignmentService.GetFiltered(categoryId, statusId);

        return Ok(assignments.ToContractList());
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] AssignmentContract contract)
    {
        var assignment = await assignmentService.Update(contract.ToDomainModel());
        
        return Ok(assignment.ToContract());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await assignmentService.Delete(id);
        
        return Ok();
    }
}