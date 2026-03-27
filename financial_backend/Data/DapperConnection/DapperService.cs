

using Dapper;
using garmentsiq.Factories;
using garmentsiq.Data;
using System.Data;

namespace garmentsiq.DapperConnection
{
    public class DapperService
    {
        private readonly IDapperContextFactory _dapperFactory;

        // Inject the FACTORY, not a single context
        public DapperService(IDapperContextFactory dapperFactory)
        {
            _dapperFactory = dapperFactory;
        }

        // Method now requires a connection name to be "trackable"
        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, DatabaseConnectionName connectionName, object? param = null)
        {
            // Get the correct context for this specific call
            // REMOVED 'using' because DapperContext is not disposable
            var dapperContext = _dapperFactory.CreateDapperContext(connectionName);
            
            // This IS the correct resource to dispose
            using IDbConnection conn = dapperContext.CreateConnection();
            
            return await conn.QueryAsync<T>(sql, param);
        }

        // Method now requires a connection name to be "trackable"
        public async Task<int> ExecuteAsync(string sql, DatabaseConnectionName connectionName, object? param = null)
        {
            // Get the correct context for this specific call
            // REMOVED 'using' because DapperContext is not disposable
            var dapperContext = _dapperFactory.CreateDapperContext(connectionName);

            // This IS the correct resource to dispose
            using IDbConnection conn = dapperContext.CreateConnection();
            
            return await conn.ExecuteAsync(sql, param);
        }



        /// <summary>
        /// Returns single row OR null (best for login, getById)
        /// </summary>
        // public async Task<T?> QueryFirstOrDefaultAsync<T>(
        //         string sql,
        //         DatabaseConnectionName connectionName,
        //         object? param = null)
        //     {
        //         var context = _dapperFactory.CreateDapperContext(connectionName);
        //         using IDbConnection conn = context.CreateConnection();

        //         // Explicitly use the generic T here
        //         return await conn.QueryFirstOrDefaultAsync<T>(sql, param);
        //     }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(
                string sql,
                DatabaseConnectionName connectionName,
                object? param = null)
            {
                var dapperContext = _dapperFactory.CreateDapperContext(connectionName);

                using IDbConnection conn = dapperContext.CreateConnection();

                // THIS is the correct generic call
                return await conn.QueryFirstOrDefaultAsync<T>(sql, param);
            }


    }
}