using TaskManager.Core.Models;

namespace TaskManager.Services.Interfaces;

public interface IAssignmentValidator
{
    void Validate(Assignment model);

    Task Exists(int id);
    
    void ValidateNotNull(Assignment? model);
}