using TaskManager.Core.Enumerators;

namespace TaskManager.Infrastructure.Mappers;

public static class CategoryMapper
{
    public static Category ToDomainModel(this Enumerators.Category entity) =>
        entity switch
        {
            Enumerators.Category.Personal => Category.Personal,
            Enumerators.Category.Work => Category.Work,
            _ => throw new ArgumentOutOfRangeException(nameof(entity), entity, null)
        };

    public static Enumerators.Category ToEntity(this Category domainModel) =>
        domainModel switch
        {
            Category.Personal => Enumerators.Category.Personal,
            Category.Work => Enumerators.Category.Work,
            _ => throw new ArgumentOutOfRangeException(nameof(domainModel), domainModel, null)
        };
}