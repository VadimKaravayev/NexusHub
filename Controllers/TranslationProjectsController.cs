using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusHub.Data;
using NexusHub.Models;

namespace NexusHub.Controllers;

[ApiController]
[Route("api/projects")]
public class TranslationProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TranslationProjectsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _db.TranslationProjects.ToListAsync();
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _db.TranslationProjects.FindAsync(id);
        if (project is null) return NotFound();
        return Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TranslationProject project)
    {
        _db.TranslationProjects.Add(project);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TranslationProject updated)
    {
        var project = await _db.TranslationProjects.FindAsync(id);
        if (project is null) return NotFound();

        project.Title = updated.Title;
        project.Description = updated.Description;
        project.SourceLanguage = updated.SourceLanguage;
        project.TargetLanguage = updated.TargetLanguage;
        project.Status = updated.Status;
        project.Deadline = updated.Deadline;
        project.ClientName = updated.ClientName;

        await _db.SaveChangesAsync();
        return Ok(project);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _db.TranslationProjects.FindAsync(id);
        if (project is null) return NotFound();

        _db.TranslationProjects.Remove(project);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
