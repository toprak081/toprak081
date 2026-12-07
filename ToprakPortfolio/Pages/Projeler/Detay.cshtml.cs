using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToprakPortfolio.Models;
using ToprakPortfolio.Services;

namespace ToprakPortfolio.Pages.Projeler;

public class DetayModel(IProfileService profile) : PageModel
{
    public Project Project { get; private set; } = default!;

    public IActionResult OnGet(string slug)
    {
        var project = profile.GetProject(slug);
        if (project is null) return NotFound();
        Project = project;
        return Page();
    }
}
