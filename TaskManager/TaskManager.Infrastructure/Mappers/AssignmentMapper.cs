using TaskManager.Core.Models;

namespace TaskManager.Infrastructure.Mappers;

public static class AssignmentMapper
{
    public static Assignment ToDomainModel(this Entities.Assignment entity) => new(entity.Id, entity.Title,
        entity.Status.ToDomainModel(), entity.Category.ToDomainModel(), entity.CreateDate, entity.DueDate);

    public static List<Assignment> ToDomainModelList(this IEnumerable<Entities.Assignment> entities)
        => entities.Select(ToDomainModel).ToList();

    public static Entities.Assignment ToEntity(this Assignment domainModel) => new(domainModel.Id, domainModel.Title,
        domainModel.Status.ToEntity(), domainModel.Category.ToEntity(), domainModel.CreateDate, domainModel.DueDate);
}