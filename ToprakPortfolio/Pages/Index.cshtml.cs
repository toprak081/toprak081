using Microsoft.AspNetCore.Mvc.RazorPages;
using ToprakPortfolio.Services;

namespace ToprakPortfolio.Pages;

public class IndexModel(IProfileService profile) : PageModel
{
    public IProfileService Profile { get; } = profile;

    public void OnGet() { }
}
