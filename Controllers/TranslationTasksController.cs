using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusHub.Data;
using NexusHub.Models;

namespace NexusHub.Controllers;

[ApiController]
[Route("api/projects/{projectId}/tasks")]
public class TranslationTasksController : ControllerBase
{
    private readonly AppDbContext _db;

    public TranslationTasksController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        var projectExists = await _db.TranslationProjects.AnyAsync(p => p.Id == projectId);
        if (!projectExists) return NotFound();

        var tasks = await _db.TranslationTasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int projectId, TranslationTask task)
    {
        var projectExists = await _db.TranslationProjects.AnyAsync(p => p.Id == projectId);
        if (!projectExists) return NotFound();

        task.ProjectId = projectId;
        _db.TranslationTasks.Add(task);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { projectId }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int projectId, int id, TranslationTask updated)
    {
        var task = await _db.TranslationTasks
            .FirstOrDefaultAsync(t => t.Id == id && t.ProjectId == projectId);

        if (task is null) return NotFound();

        task.SourceLanguage = updated.SourceLanguage;
        task.TargetLanguage = updated.TargetLanguage;
        task.SourceContent = updated.SourceContent;
        task.TranslatedText = updated.TranslatedText;
        task.Status = updated.Status;

        await _db.SaveChangesAsync();
        return Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int projectId, int id)
    {
        var task = await _db.TranslationTasks
            .FirstOrDefaultAsync(t => t.Id == id && t.ProjectId == projectId);

        if (task is null) return NotFound();

        _db.TranslationTasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
