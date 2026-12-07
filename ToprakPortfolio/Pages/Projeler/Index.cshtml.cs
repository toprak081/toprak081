using Microsoft.AspNetCore.Mvc.RazorPages;
using ToprakPortfolio.Models;
using ToprakPortfolio.Services;

namespace ToprakPortfolio.Pages.Projeler;

public class IndexModel(IProfileService profile) : PageModel
{
    public IReadOnlyList<Project> Projects { get; private set; } = [];
    public IReadOnlyList<string> AllTags { get; private set; } = [];
    public string? Tag { get; private set; }

    public void OnGet(string? tag)
    {
        Tag = tag;
        AllTags = profile.Projects.SelectMany(p => p.Tags).Distinct().Order().ToList();
        Projects = string.IsNullOrWhiteSpace(tag)
            ? profile.Projects
            : profile.Projects.Where(p => p.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)).ToList();
    }
}
