# Gözlük taslağı

Amaç: günlük kullanım için akıllı gözlük asistanı (ne gördüğünü anlatır, yazıları okur ve çevirir).

## Blok şema

```
   [3xAA pil + yuva]
          |  ~3,6 V
   [MT3608 yükseltici]  (çıkış 5,1 V, multimetreyle ayarla)
          |  5 V
          v
 +--------------------+   USB (OTG)    +-----------------+
 | Raspberry Pi       |<---------------| Kamera modülü   |
 | Zero 2 W           |                | (gözlük köprüsü)|
 |  gozluk.py         |   USB          +-----------------+
 |                    |--------------> [USB ses kartı] -> Kulaklık
 +--------------------+
          | Wi-Fi
          v
     Claude API (Haiku 5.5)
```

## Gözlük üzerinde yerleşim

```
 [kamera]  <- köprü, ortada
 |-----|-----|
 sağ sap: ince kablo (kamera USB + kulaklık)
          -> kemer/cep: Pi + MT3608 + pil
```

Ağır parçalar (pil, Pi) cepte; gözlükte sadece kamera ve kablo.

## Çalışma akışı

1. Düğme veya Enter -> kare al
2. Wi-Fi ile API'ye gönder
3. Yanıtı sesli oku (kulaklık)

## Aşamalar

1. Laptop + kamera modülü USB ile test
2. Pi'ye kurulum, betik çalışsın
3. Pilden besleme (MT3608)
4. Gözlüğe montaj
5. Fiziksel düğme ekle (GPIO)
