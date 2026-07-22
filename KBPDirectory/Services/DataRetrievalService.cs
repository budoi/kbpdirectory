using Dapper;
using Microsoft.Data;
using Microsoft.Data.SqlClient;


namespace KBPDirectory.Services
{
    public interface IDataRetrievalService
    {
        Task<IEnumerable<T>> ExecuteQueryListAsync<T>(string sql, object? parameters = null);
        Task<T> ExecuteQueryAsync<T>(string sql, object? parameters = null);
    }

    public class DataRetrievalService : IDataRetrievalService
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        private readonly ILogger<DataRetrievalService> _logger;

        public DataRetrievalService(IConfiguration configuration, ILogger<DataRetrievalService> logger)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        public async Task<IEnumerable<T>> ExecuteQueryListAsync<T>(string sql, object? parameters = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                return await connection.QueryAsync<T>(sql, parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while executing query: {Sql}", sql);
                throw;
            }
        }

        public async Task<T> ExecuteQueryAsync<T>(string sql, object? parameters = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while executing query: {Sql}", sql);
                throw;
            }
        }

    }
}
