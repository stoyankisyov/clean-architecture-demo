using TaskManager.Core.Enumerators;

namespace TaskManager.Api.Mappers;

public static class StatusMapper
{
    public static Status ToDomainModel(this Enumerators.Status contract) =>
        contract switch
        {
            Enumerators.Status.New => Status.New,
            Enumerators.Status.InProgress => Status.InProgress,
            Enumerators.Status.Completed => Status.Completed,
            _ => throw new ArgumentOutOfRangeException(nameof(Enumerators.Status))
        };

    public static Enumerators.Status ToContract(this Status domainModel) =>
        domainModel switch
        {
            Status.New => Enumerators.Status.New,
            Status.InProgress => Enumerators.Status.InProgress,
            Status.Completed => Enumerators.Status.Completed,
            _ => throw new ArgumentOutOfRangeException(nameof(Enumerators.Status))
        };
}