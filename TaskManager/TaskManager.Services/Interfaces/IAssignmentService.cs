using TaskManager.Core.Models;

namespace TaskManager.Services.Interfaces;

public interface IAssignmentService
{
    Task<Assignment> Create(Assignment model);
    
    Task<Assignment> Get(int id);
    
    Task<List<Assignment>> GetAll();
    
    Task<List<Assignment>> GetFiltered(int? categoryId, int? statusId);
    
    Task<List<Assignment>> GetOverdue();
    
    Task Delete(int id);
    
    Task<Assignment> Update(Assignment model);
}