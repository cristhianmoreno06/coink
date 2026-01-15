namespace Coink.Contracts;

public sealed record CreateUserRequest(
    string FullName,
    string Phone,
    string Address,
    int CountryId,
    int DepartmentId,
    int MunicipalityId
);