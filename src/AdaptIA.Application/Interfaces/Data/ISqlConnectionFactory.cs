using System.Data;

namespace AdaptIA.Application.Interfaces.Data;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
