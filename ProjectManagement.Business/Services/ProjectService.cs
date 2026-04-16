using ProjectManagement.Data.Entities;
using ProjectManagement.Data.Repositories;

namespace ProjectManagement.Business.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repository;

        public ProjectService(IProjectRepository repository)
        {
            _repository = repository;
        }

        // GET ALL
        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // GET BY ID
        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // CREATE
        public async Task<Project> AddAsync(Project project)
        {
            return await _repository.AddAsync(project);
        }

        // UPDATE
        public async Task<Project?> UpdateAsync(int id, Project project)
        {
            var existingProject = await _repository.GetByIdAsync(id);

            if (existingProject == null)
                return null;

            existingProject.Name = project.Name;
            existingProject.Description = project.Description;
            existingProject.Status = project.Status;
            existingProject.UpdatedAt = DateTime.UtcNow;

            return await _repository.UpdateAsync(existingProject);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
