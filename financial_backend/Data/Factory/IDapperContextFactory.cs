using garmentsiq.DapperConnection;
using garmentsiq.Data;

namespace garmentsiq.Factories
{
    public interface IDapperContextFactory
    {
        DapperContext CreateDapperContext(DatabaseConnectionName connectionName);
    }
}