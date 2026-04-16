using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Business.Services;
using ProjectManagement.Data.Entities;

namespace ProjectManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _service;

        public ProjectController(IProjectService service)
        {
            _service = service;
        }

        // GET: api/Project
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _service.GetAllAsync();
            return Ok(projects);
        }

        // GET: api/Project/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _service.GetByIdAsync(id);

            if (project == null)
                return NotFound();

            return Ok(project);
        }

        // POST: api/Project
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Project project)
        {
            var createdProject = await _service.AddAsync(project);
            return CreatedAtAction(nameof(GetById), new { id = createdProject.Id }, createdProject);
        }

        // PUT: api/Project/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Project project)
        {
            Console.WriteLine($"Route id = {id}");
            Console.WriteLine($"Body id = {project.Id}");
            var updatedProject = await _service.UpdateAsync(id, project);

            if (updatedProject == null)
                return NotFound();

            return Ok(updatedProject);
        }

        // DELETE: api/Project/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
