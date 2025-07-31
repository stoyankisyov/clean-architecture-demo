using TaskManager.Core.Enumerators;

namespace TaskManager.Infrastructure.Mappers;

public static class StatusMapper
{
    public static Status ToDomainModel(this Enumerators.Status entity) =>
        entity switch
        {
            Enumerators.Status.New => Status.New,
            Enumerators.Status.InProgress => Status.InProgress,
            Enumerators.Status.Completed => Status.Completed,
            _ => throw new ArgumentOutOfRangeException(nameof(entity), entity, null)
        };

    public static Enumerators.Status ToEntity(this Status domainModel) =>
        domainModel switch
        {
            Status.New => Enumerators.Status.New,
            Status.InProgress => Enumerators.Status.InProgress,
            Status.Completed => Enumerators.Status.Completed,
            _ => throw new ArgumentOutOfRangeException(nameof(domainModel), domainModel, null)
        };
}