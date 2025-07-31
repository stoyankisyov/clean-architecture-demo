using TaskManager.Core.Enumerators;

namespace TaskManager.Api.Mappers;

public static class CategoryMapper
{
    public static Category ToDomainModel(this Enumerators.Category contract) =>
        contract switch
        {
            Enumerators.Category.Personal => Category.Personal,
            Enumerators.Category.Work => Category.Work,
            _ => throw new ArgumentOutOfRangeException(nameof(Enumerators.Category))
        };

    public static Enumerators.Category ToContract(this Category domainModel) =>
        domainModel switch
        {
            Category.Personal => Enumerators.Category.Personal,
            Category.Work => Enumerators.Category.Work,
            _ => throw new ArgumentOutOfRangeException(nameof(Enumerators.Category))
        };
}