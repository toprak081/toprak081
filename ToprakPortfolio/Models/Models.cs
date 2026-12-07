using System.ComponentModel.DataAnnotations;

namespace ToprakPortfolio.Models;

public record Fact(string Label, string Value);

public record Capability(string Number, string Title, string Description, string[] Stack);

public record TechGroup(string Category, string[] Items);

public record Project(
    string Slug,
    string Title,
    string Category,
    string Summary,
    string Description,
    string[] Tags,
    string? Url,
    string Status);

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
