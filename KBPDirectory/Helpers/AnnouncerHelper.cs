using KBPDirectory.Models;
using KBPDirectory.Services;

namespace KBPDirectory.Helpers
{
    public interface IAnnouncerHelper
    {
        Task<IEnumerable<AnnouncerModel>> GetAllAsync();
    }

    public class AnnouncerHelper : IAnnouncerHelper
    {
        private readonly IDataRetrievalService _dataRetrievalService;

        public AnnouncerHelper(IDataRetrievalService dataRetrievalService)
        {
            _dataRetrievalService = dataRetrievalService;
        }

        public async Task<IEnumerable<AnnouncerModel>> GetAllAsync()
        {
            string sql = $"SELECT * FROM Announcer WHERE firstname <> '' AND lastname <> ''";
            var data = await _dataRetrievalService.ExecuteQueryListAsync<AnnouncerModel>(sql);
            return data;
        }

    }
}
