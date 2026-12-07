using ToprakPortfolio.Models;

namespace ToprakPortfolio.Services;

public interface IProfileService
{
    string FullName { get; }
    string Title { get; }
    string Location { get; }
    string GitHubUrl { get; }
    IReadOnlyList<Fact> Facts { get; }
    IReadOnlyList<Capability> Capabilities { get; }
    IReadOnlyList<TechGroup> Tech { get; }
    IReadOnlyList<Project> Projects { get; }
    IReadOnlyList<string> Focus { get; }
    Project? GetProject(string slug);
}

public class ProfileService : IProfileService
{
    public string FullName => "Toprak Ali Şanlı";
    public string Title => "C# / .NET Geliştirici";
    public string Location => "Adana, Türkiye";
    public string GitHubUrl => "https://github.com/toprak081";

    public IReadOnlyList<Fact> Facts { get; } =
    [
        new("Konum", "Adana, Türkiye"),
        new("Eğitim", "Bilgisayar Programcılığı"),
        new("Odak", "Arka uç · Veri · Otomasyon"),
        new("Durum", "Staj ve projelere açık")
    ];

    public IReadOnlyList<Capability> Capabilities { get; } =
    [
        new("01", "Arka uç sistemleri",
            "ASP.NET Core ile REST API'ler. Doğrulama, hata yönetimi ve belgelendirme baştan düşünülür.",
            ["ASP.NET Core", "Web API"]),
        new("02", "Veri",
            "SQL Server üzerinde ilişkisel modelleme, sorgu optimizasyonu ve Entity Framework Core.",
            ["SQL Server", "EF Core"]),
        new("03", "Mimari",
            "Entity, DataAccess, Business ve API katmanları. Değiştirilebilir, test edilebilir kod.",
            ["Katmanlı mimari", "DI"]),
        new("04", "Yapay zekâ ve otomasyon",
            "Dil ve görsel modellerini iş akışlarına bağlamak; tekrar eden işi makineye bırakmak.",
            ["Gemini", "n8n"]),
        new("05", "Arayüz",
            "Blazor ve Razor Pages ile C# kullanarak sade, hızlı web arayüzleri.",
            ["Blazor", "Razor Pages"])
    ];

    public IReadOnlyList<TechGroup> Tech { get; } =
    [
        new("Dil", ["C#", "SQL"]),
        new("Framework", ["ASP.NET Core", "Web API", "Blazor", "Razor Pages"]),
        new("Veri", ["SQL Server", "Entity Framework Core"]),
        new("Araç", ["Git", "GitHub Actions", "Visual Studio", "n8n"])
    ];

    public IReadOnlyList<Project> Projects { get; } =
    [
        new("zanetask", "ZaneTask", "Uygulama",
            "Görev yönetimi uygulaması. Güncel ana projem.",
            "ZaneTask, görevleri oluşturma, takip etme ve tamamlama süreçlerini sadeleştirmek için geliştirdiğim ana projem. Katmanlı mimariyi ve temiz kod prensiplerini gerçek bir kod tabanında uygulamak için bir zemin.",
            ["C#", ".NET", "Katmanlı Mimari"], "https://github.com/toprak081/ZaneTask", "Geliştiriliyor"),
        new("instagram-otomasyonu", "Instagram Reklam Otomasyonu", "Otomasyon",
            "Her sabah reklam görseli ve metni üretip kendiliğinden yayınlayan iş akışı.",
            "n8n üzerinde çalışan iş akışı her sabah 08:00'de tetiklenir. Örnek metinlerden yeni bir prompt, açıklama ve etiketler üretir; dükkan logosunu referans alarak reklam görseli oluşturur; görseli barındırır ve Instagram'da yayınlar. Bir işletmenin günlük sosyal medya yükünü insan müdahalesi olmadan karşılar.",
            ["n8n", "Gemini", "Instagram API"], "https://github.com/toprak081/toprak081/tree/main/instagram-automation", "Çalışıyor"),
        new("c-odevleri", "C# Çalışmaları", "Eğitim",
            "Algoritmadan nesne yönelimli programlamaya alıştırmalar.",
            "Bilgisayar Programcılığı eğitimim boyunca yazdığım C# ödev ve alıştırmaları. Temel algoritmalardan nesne yönelimli tasarıma uzanan gelişimin kaydı.",
            ["C#", "OOP", "Algoritma"], "https://github.com/toprak081/C-Odevleri", "Sürekli"),
        new("portfolyo", "Bu site", "Web",
            "ASP.NET Core Razor Pages ile yazılmış kişisel site.",
            "ASP.NET Core 8 Razor Pages ile geliştirildi. Servis katmanı ve Dependency Injection, Data Annotations ile doğrulanan iletişim formu, JSON dosyasına mesaj kaydı ve kütüphanesiz CSS içerir.",
            ["ASP.NET Core", "Razor Pages", "DI"], "https://github.com/toprak081/toprak081", "Yayında")
    ];

    public IReadOnlyList<string> Focus { get; } =
    [
        "ASP.NET Core ile RESTful API",
        "Gerçek bir projede katmanlı mimari",
        "Blazor ile arayüz",
        ".NET uygulamalarına yapay zekâ entegrasyonu"
    ];

    public Project? GetProject(string slug) =>
        Projects.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
}
