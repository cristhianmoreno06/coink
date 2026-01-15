using Dapper;
using System.Data;

namespace Coink.Data;

public sealed class UserRepository(DbConnectionFactory factory)
{
    public async Task<int> CreateUserAsync(
        string fullName,
        string phone,
        string address,
        int countryId,
        int departmentId,
        int municipalityId,
        CancellationToken ct)
    {
        using var conn = factory.Create();

        var p = new DynamicParameters();
        p.Add("p_full_name", fullName);
        p.Add("p_phone", phone);
        p.Add("p_address", address);
        p.Add("p_country_id", countryId);
        p.Add("p_department_id", departmentId);
        p.Add("p_municipality_id", municipalityId);
        p.Add("p_user_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_create_user",
            p,
            commandType: CommandType.StoredProcedure);

        return p.Get<int>("p_user_id");
    }
}