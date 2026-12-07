using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToprakPortfolio.Models;
using ToprakPortfolio.Services;

namespace ToprakPortfolio.Pages;

public class IletisimModel(IContactService contact, IProfileService profile) : PageModel
{
    public static readonly string[] Subjects = ["Proje", "Staj / İş", "Freelance", "Diğer"];

    public IProfileService Profile { get; } = profile;

    [BindProperty]
    public ContactMessage Input { get; set; } = new();

    [TempData]
    public string? Success { get; set; }

    public void OnGet(string? konu)
    {
        if (konu is not null && Subjects.Contains(konu)) Input.Subject = konu;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!Subjects.Contains(Input.Subject))
            ModelState.AddModelError("Input.Subject", "Geçerli bir konu seçin.");

        if (!ModelState.IsValid) return Page();

        await contact.SaveAsync(Input);
        Success = $"Teşekkürler {Input.Name}! Mesajın bana ulaştı, en kısa sürede dönüş yapacağım.";
        return RedirectToPage();
    }
}
