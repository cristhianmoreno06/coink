using Coink.Contracts;
using Coink.Data;

namespace Coink.Services;

public sealed class UserService(UserRepository repo)
{
    public Task<int> CreateUserAsync(CreateUserRequest req, CancellationToken ct) =>
        repo.CreateUserAsync(req.FullName, req.Phone, req.Address, req.CountryId, req.DepartmentId, req.MunicipalityId, ct);
}