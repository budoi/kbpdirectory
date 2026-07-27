using KBPDirectory.Helpers;
using KBPDirectory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KBPDirectory.Pages.Networks
{
    public class DetailsModel : PageModel
    {
        private readonly INetworkHelper _networkHelper;

        [BindProperty]
        public NetworkModel Network { get; set; }

        public DetailsModel(INetworkHelper networkHelper)
        {
            _networkHelper = networkHelper;
        }

        public async Task OnGet(int id)
        {
            Network = await _networkHelper.GetByIdAsync(id);
        }
    }
}
