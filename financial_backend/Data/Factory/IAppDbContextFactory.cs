using garmentsiq.Data;
using Microsoft.EntityFrameworkCore;

namespace garmentsiq.Factories
{
    public interface IAppDbContextFactory
    {
        AppDBContext CreateDbContext(DatabaseConnectionName connectionName);
    }
}

