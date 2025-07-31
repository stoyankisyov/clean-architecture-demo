using System.ComponentModel.DataAnnotations;
using TaskManager.Core.Models;
using TaskManager.Core.Repositories;
using TaskManager.Services.Interfaces;
using ValidationException = TaskManager.Core.Exceptions.ValidationException;

namespace TaskManager.Services.Validators;

public class AssignmentValidator(IAssignmentRepository assignmentRepository) : IAssignmentValidator
{
    public void Validate(Assignment model)
    {
        var errors = new List<string>();
        
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            errors.Add("Title is required.");
        }

        if (model.Title?.Length > 100)
        {
            errors.Add("Title cannot exceed 100 characters.");
        }

        if (!Enum.IsDefined(model.Category))
        {
            errors.Add("Category is required.");
        }

        if (!Enum.IsDefined(model.Status))
        {
            errors.Add("Invalid status value.");
        }

        if (model.CreateDate == default)
        {
            errors.Add("CreateDate is required.");
        }

        if (model.DueDate == default)
        {
            errors.Add("DueDate is required.");
        }

        if (model.CreateDate != default && model.DueDate != default &&
            model.DueDate < model.CreateDate)
        {
            errors.Add("DueDate cannot be earlier than CreateDate.");
        }
        
        if (errors.Any())
            throw new ValidationException(errors);
    }

    public async Task Exists(int id)
    {
        var assignment = await assignmentRepository.Get(id);

        if (assignment is null)
        {
            throw new KeyNotFoundException($"Assignment with id {id} not found.");
        }
    }

    public void ValidateNotNull(Assignment? model)
    {
        if (model is null)
        {
            throw new KeyNotFoundException($"Assignment not found.");
        }
    }
}