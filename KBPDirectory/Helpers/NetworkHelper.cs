using KBPDirectory.Models;
using KBPDirectory.Services;

namespace KBPDirectory.Helpers
{
    public interface INetworkHelper
    {
        Task<IEnumerable<NetworkModel>> GetNetworksAsync();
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
    }
}
