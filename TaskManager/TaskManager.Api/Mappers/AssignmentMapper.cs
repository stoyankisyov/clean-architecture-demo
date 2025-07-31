using TaskManager.Api.Models;
using TaskManager.Core.Models;

namespace TaskManager.Api.Mappers;

public static class AssignmentMapper
{
    public static Assignment ToDomainModel(this AssignmentContract contract) => new(contract.Id, contract.Title,
        contract.Status.ToDomainModel(), contract.Category.ToDomainModel(), contract.CreateDate, contract.DueDate);

    public static AssignmentContract ToContract(this Assignment domainModel) => new(domainModel.Id, domainModel.Title,
        domainModel.Status.ToContract(), domainModel.Category.ToContract(), domainModel.CreateDate,
        domainModel.DueDate);

    public static List<AssignmentContract> ToContractList(this IEnumerable<Assignment> domainModels) =>
        domainModels.Select(ToContract).ToList();
}