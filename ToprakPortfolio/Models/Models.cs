using System.ComponentModel.DataAnnotations;

namespace ToprakPortfolio.Models;

public record Skill(string Name, string Category, int Level);

public record Service(string Icon, string Title, string Description);

public record Project(
    string Slug,
    string Title,
    string Summary,
    string Description,
    string[] Tags,
    string? Url,
    string Status);

public record Stat(string Value, string Label);

public class ContactMessage
{
    [Required(ErrorMessage = "Adınızı yazın.")]
    [StringLength(80, ErrorMessage = "Ad en fazla 80 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "E-posta adresinizi yazın.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yazın.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Bir konu seçin.")]
    [Display(Name = "Konu")]
    public string Subject { get; set; } = "";

    [Required(ErrorMessage = "Mesajınızı yazın.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Mesaj 10–2000 karakter olmalı.")]
    [Display(Name = "Mesaj")]
    public string Message { get; set; } = "";

    public DateTime SentAt { get; set; }
}
