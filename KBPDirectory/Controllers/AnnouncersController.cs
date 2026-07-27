using KBPDirectory.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KBPDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncersController : ControllerBase
    {
        private readonly IAnnouncerHelper _announcerHelper;

        public AnnouncersController(IAnnouncerHelper announcerHelper)
        {
            _announcerHelper = announcerHelper;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var response = await _announcerHelper.GetAllAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
