using KBPDirectory.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace KBPDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NetworksController : ControllerBase
    {
        private readonly INetworkHelper _networkHelper;
        private readonly IStationHelper _stationsHelper;

        public NetworksController(INetworkHelper networkHelper, IStationHelper stationsHelper)
        {
            _networkHelper = networkHelper;
            _stationsHelper = stationsHelper;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var response = await _networkHelper.GetNetworksAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var response = await _networkHelper.GetByIdAsync(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}/stations")]
        public async Task<IActionResult> GetStations(int id)
        {
            try
            {
                var response = await _stationsHelper.GetByNetworkAsync(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
