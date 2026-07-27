using KBPDirectory.Models;
using KBPDirectory.Services;

namespace KBPDirectory.Helpers
{
    public interface IStationHelper
    {
        Task<IEnumerable<StationModel>> GetAllAsync();
        Task<IEnumerable<StationModel>> GetByNetworkAsync(int networkId);

    }

    public class StationHelper : IStationHelper
    {
        private readonly IDataRetrievalService _dataRetrievalService;

        public StationHelper(IDataRetrievalService dataRetrievalService)
        {
            _dataRetrievalService = dataRetrievalService;
        }

        public async Task<IEnumerable<StationModel>> GetByNetworkAsync(int networkId)
        {
            string sql = $"SELECT * FROM Station WHERE NetworkId = @networkId";
            object queryParams = new { networkId = networkId };
            var data = await _dataRetrievalService.ExecuteQueryListAsync<StationModel>(sql, queryParams);
            return data;
        }

        public async Task<IEnumerable<StationModel>> GetAllAsync()
        {
            string sql = $"SELECT * FROM Station WHERE Callsign <> ''";
            var data = await _dataRetrievalService.ExecuteQueryListAsync<StationModel>(sql);
            return data;
        }

    }
}
