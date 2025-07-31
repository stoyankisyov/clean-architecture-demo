using TaskManager.Core.Enumerators;
using TaskManager.Core.Models;
using TaskManager.Core.Repositories;
using TaskManager.Services.Interfaces;

namespace TaskManager.Services.Services;

public class AssignmentService(IAssignmentRepository assignmentRepository, IAssignmentValidator assignmentValidator)
    : IAssignmentService
{
    public async Task<Assignment> Create(Assignment model)
    {
        assignmentValidator.Validate(model);

        return await assignmentRepository.Create(model);
    }

    public async Task<Assignment> Get(int id)
    {
        var assignment = await assignmentRepository.Get(id);
        assignmentValidator.ValidateNotNull(assignment);

        return assignment!;
    }

    public async Task<List<Assignment>> GetAll() => await assignmentRepository.GetAll();

    public async Task<List<Assignment>> GetFiltered(int? categoryId, int? statusId)
    {
        var assignments = await assignmentRepository.GetAll();

        if (categoryId.HasValue)
            assignments = assignments.Where(x => (int)x.Category == categoryId.Value).ToList();

        if (statusId.HasValue)
            assignments = assignments.Where(x => (int)x.Status == statusId.Value).ToList();

        return assignments;
    }

    public async Task<List<Assignment>> GetOverdue()
    {
        var assignments = await assignmentRepository.GetAll();
        var overdueAssignments = assignments
            .Where(x => x.DueDate < DateOnly.FromDateTime(DateTime.UtcNow)
                        && x.Status != Status.Completed).ToList();

        return overdueAssignments;
    }

    public async Task Delete(int id)
    {
        await assignmentValidator.Exists(id);

        await assignmentRepository.Delete(id);
    }

    public async Task<Assignment> Update(Assignment model)
    {
        await assignmentValidator.Exists(model.Id);
        assignmentValidator.Validate(model);

        return await assignmentRepository.Update(model);
    }
}