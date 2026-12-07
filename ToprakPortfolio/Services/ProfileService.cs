using ToprakPortfolio.Models;

namespace ToprakPortfolio.Services;

public interface IProfileService
{
    string FullName { get; }
    string Title { get; }
    string Location { get; }
    string GitHubUrl { get; }
    IReadOnlyList<Stat> Stats { get; }
    IReadOnlyList<Service> Services { get; }
    IReadOnlyList<Skill> Skills { get; }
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

    public IReadOnlyList<Stat> Stats { get; } =
    [
        new("C# / .NET", "Ana teknoloji"),
        new("Web API", "Uzmanlaştığım alan"),
        new("AI", "Entegrasyon & otomasyon"),
        new("7/24", "Öğrenmeye açık")
    ];

    public IReadOnlyList<Service> Services { get; } =
    [
        new("⚙️", "Web API Geliştirme",
            "ASP.NET Core ile hızlı, güvenli ve belgelenmiş RESTful API'ler. Mobil uygulamanız ya da web siteniz için sağlam bir arka uç."),
        new("🗄️", "Veritabanı Tasarımı",
            "SQL Server ile ilişkisel veritabanı tasarımı, sorgu optimizasyonu ve Entity Framework Core entegrasyonu."),
        new("🧱", "Katmanlı Mimari",
            "Bakımı kolay, test edilebilir ve büyümeye hazır projeler: Entity, DataAccess, Business ve API katmanları."),
        new("🤖", "Yapay Zekâ Entegrasyonu",
            "Gemini / Claude gibi yapay zekâ servislerini uygulamalarınıza bağlayarak içerik üretimi ve akıllı özellikler."),
        new("🔁", "İş Otomasyonu",
            "n8n ile tekrar eden işleri otomatikleştirme: örneğin her sabah kendiliğinden paylaşılan Instagram reklamları."),
        new("🖥️", "Arayüz (Blazor)",
            "Blazor ve Razor Pages ile C# kullanarak modern, hızlı web arayüzleri.")
    ];

    public IReadOnlyList<Skill> Skills { get; } =
    [
        new("C#", "Dil", 85),
        new("ASP.NET Core", "Framework", 80),
        new("Web API", "Framework", 80),
        new("SQL Server", "Veritabanı", 75),
        new("Entity Framework Core", "Veritabanı", 70),
        new("Blazor", "Arayüz", 55),
        new("Git & GitHub", "Araç", 75),
        new("n8n / Otomasyon", "Araç", 65)
    ];

    public IReadOnlyList<Project> Projects { get; } =
    [
        new("zanetask", "ZaneTask",
            "Güncel ana projem: C# ile geliştirilen görev yönetimi uygulaması.",
            "ZaneTask, görevleri oluşturma, takip etme ve tamamlama süreçlerini kolaylaştırmak için geliştirdiğim ana projem. Katmanlı mimari ve temiz kod prensiplerini gerçek bir projede uygulamak için kullanıyorum.",
            ["C#", ".NET", "Katmanlı Mimari"], "https://github.com/toprak081/ZaneTask", "Geliştiriliyor"),
        new("instagram-otomasyonu", "Instagram Reklam Otomasyonu",
            "Her sabah yapay zekâ ile reklam görseli ve açıklaması üretip Instagram'da paylaşan sistem.",
            "n8n üzerinde kurduğum bu iş akışı her sabah 08:00'de çalışır: örnek metinlerden yeni bir prompt, açıklama ve etiketler üretir (Gemini), dükkan logosuyla reklam görseli oluşturur, görseli barındırır ve Instagram'da otomatik paylaşır. Bir işletmenin sosyal medya yükünü neredeyse sıfıra indirir.",
            ["n8n", "Gemini AI", "Instagram API", "Otomasyon"], "https://github.com/toprak081/toprak081/tree/main/instagram-automation", "Tamamlandı"),
        new("c-odevleri", "C# Ödevleri",
            "C# öğrenme sürecimdeki ödev ve alıştırmalar.",
            "Bilgisayar Programcılığı eğitimim boyunca yaptığım C# ödevleri ve alıştırmaları. Temel algoritmalardan nesne yönelimli programlamaya kadar gelişimimi gösterir.",
            ["C#", "OOP", "Algoritma"], "https://github.com/toprak081/C-Odevleri", "Sürekli güncelleniyor"),
        new("portfolyo", "Kişisel Tanıtım Sitesi",
            "Şu an incelediğiniz site: ASP.NET Core Razor Pages ile yazıldı.",
            "Bu site ASP.NET Core 8 Razor Pages ile geliştirildi. Servis katmanı (Dependency Injection), model doğrulama (Data Annotations) ile çalışan iletişim formu ve JSON dosyasına mesaj kaydı içerir.",
            ["ASP.NET Core", "Razor Pages", "DI", "CSS"], "https://github.com/toprak081/toprak081", "Yayında")
    ];

    public IReadOnlyList<string> Focus { get; } =
    [
        "ASP.NET Core ile RESTful API geliştirmek",
        "Katmanlı mimariyi gerçek projelerde uygulamak",
        "Blazor ile arayüz tarafında ustalaşmak",
        "Yapay zekâ servislerini .NET uygulamalarına entegre etmek"
    ];

    public Project? GetProject(string slug) =>
        Projects.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
}
