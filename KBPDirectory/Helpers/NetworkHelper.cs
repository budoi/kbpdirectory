using KBPDirectory.Models;
using KBPDirectory.Services;
using System.Runtime.InteropServices.ObjectiveC;

namespace KBPDirectory.Helpers
{
    public interface INetworkHelper
    {
        Task<IEnumerable<NetworkModel>> GetNetworksAsync();
        Task<NetworkModel> GetByIdAsync(int id);
    }

    public class NetworkHelper : INetworkHelper
    {
        private readonly IDataRetrievalService _dataRetrievalService;

        public NetworkHelper(IDataRetrievalService dataRetrievalService)
        {
            _dataRetrievalService = dataRetrievalService;
        }

        public async Task<IEnumerable<NetworkModel>> GetNetworksAsync()
        {
            string sql = $"SELECT * FROM Network";
            var data = await _dataRetrievalService.ExecuteQueryListAsync<NetworkModel>(sql);
            return data;
        }

        public async Task<NetworkModel> GetByIdAsync(int id)
        {
            string sql = $"SELECT * FROM Network WHERE Id = @id";
            object queryParams = new { id = id };
            var network = await _dataRetrievalService.ExecuteQueryAsync<NetworkModel>(sql, queryParams);
            return network;
        }


    }
}
