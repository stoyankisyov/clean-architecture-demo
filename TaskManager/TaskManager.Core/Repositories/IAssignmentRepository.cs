using TaskManager.Core.Models;

namespace TaskManager.Core.Repositories;

public interface IAssignmentRepository
{
    Task<Assignment> Create(Assignment model);
    
    Task<Assignment?> Get(int id);
    
    Task<List<Assignment>> GetAll();
    
    Task Delete(int id);
    
    Task<Assignment> Update(Assignment model);
}