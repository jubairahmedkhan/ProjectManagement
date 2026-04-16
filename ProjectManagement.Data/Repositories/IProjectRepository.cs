using ProjectManagement.Data.Entities;

namespace ProjectManagement.Data.Repositories
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();

        Task<Project?> GetByIdAsync(int id);

        Task<Project> AddAsync(Project product);

        Task<Project?> UpdateAsync(Project product);

        Task<bool> DeleteAsync(int id);
    }
}
