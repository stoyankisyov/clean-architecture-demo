using Microsoft.EntityFrameworkCore;
using TaskManager.Core.Repositories;
using TaskManager.Infrastructure.Entities;
using TaskManager.Infrastructure.Mappers;
using Assignment = TaskManager.Core.Models.Assignment;

namespace TaskManager.Infrastructure.Repositories;

public class AssignmentRepository(TaskManagerContext context) : IAssignmentRepository
{
    public async Task<Assignment> Create(Assignment model)
    {
        var entity = model.ToEntity();
        
        await context.Assignments.AddAsync(entity);
        
        await context.SaveChangesAsync();
        
        return entity.ToDomainModel();
    }

    public async Task<Assignment?> Get(int id)
    {
        var entity = await context.Assignments.SingleOrDefaultAsync(x => x.Id == id);
        
        return entity?.ToDomainModel();
    }

    public async Task<List<Assignment>> GetAll()
    {
        var entities = await context.Assignments.ToListAsync();

        return entities.ToDomainModelList();
    }

    public async Task Delete(int id)
    {
        var entity = await context.Assignments.SingleAsync(x => x.Id == id);
        
        context.Assignments.Remove(entity);
        
        await context.SaveChangesAsync();
    }

    public async Task<Assignment> Update(Assignment model)
    {
        var entity = await context.Assignments.SingleAsync(x => x.Id == model.Id);
        
        var updateEntity = model.ToEntity();
        
        entity.Title = updateEntity.Title;
        entity.Status = updateEntity.Status;
        entity.Category = updateEntity.Category;
        entity.CreateDate = updateEntity.CreateDate;
        entity.DueDate = updateEntity.DueDate;
        
        await context.SaveChangesAsync();
        
        return entity.ToDomainModel();
    }
}