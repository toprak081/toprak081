# Toprak Ali Şanlı — Kişisel Tanıtım Sitesi

ASP.NET Core 8 **Razor Pages** ile yazılmış kişisel tanıtım / pazarlama sitesi.

## Sayfalar
- **Ana Sayfa** – Hero, yaklaşım, yetenekler, seçilmiş projeler, teknoloji, iletişim çağrısı
- **Projeler** – Tüm projeler, etikete göre filtreleme (`/Projeler?tag=C#`)
- **Proje Detay** – `/Projeler/Detay/{slug}` (yoksa 404)
- **İletişim** – Doğrulamalı form, mesajlar `App_Data/messages.json` dosyasına kaydedilir

## Kullanılan yapılar
- Dependency Injection (`IProfileService`, `IContactService`)
- Model doğrulama (Data Annotations, Türkçe hata mesajları)
- Partial view (`_ProjectRow`), route parametresi, TempData, PRG deseni
- Anti-forgery token, özel hata/404 sayfası
- Kütüphanesiz, mobil uyumlu, siyah-beyaz minimal tasarım (Inter Tight + IBM Plex Mono)

## Çalıştırma
```bash
cd ToprakPortfolio
dotnet run
```
Ardından tarayıcıda terminalde yazan adresi açın (ör. http://localhost:5xxx).

## Klasör yapısı
```
Models/      -> Project, Capability, TechGroup, Fact, ContactMessage
Services/    -> ProfileService (site içeriği), ContactService (mesaj kaydı)
Pages/       -> Index, Projeler/Index, Projeler/Detay, Iletisim, Error
wwwroot/css  -> site.css
```
İçeriği değiştirmek için `Services/ProfileService.cs` dosyasını düzenlemeniz yeterli.
