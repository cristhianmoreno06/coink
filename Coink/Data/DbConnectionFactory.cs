using Npgsql;
using System.Data;

namespace Coink.Data;

public sealed class DbConnectionFactory(IConfiguration config)
{
    public IDbConnection Create()
        => new NpgsqlConnection(config.GetConnectionString("CoinkDb"));
}