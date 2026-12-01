# Gözlük taslağı

Amaç: günlük kullanım için akıllı gözlük asistanı (ne gördüğünü anlatır, yazıları okur ve çevirir).

Tüm parçalar gözlüğün üzerinde. Ağırlık iki sapa bölünür.

## Yerleşim

```
 Sol sap            Köprü            Sağ sap
 [LiPo 1000mAh]     [Kamera]         [Pi Zero 2 W]
 [Şarj + 5V, USB-C]                  [MAX98357A] -> [Mini hoparlör, kulağa]
        \---- 5 V, çerçeve üstünden ----/
                    \-- USB veri ------/
```

## Parçalar (yaklaşık)

| Yer | Parça | Ağırlık |
|---|---|---|
| Köprü | Laptop kamera modülü | ~3 g |
| Sağ sap | Raspberry Pi Zero 2 W | ~11 g |
| Sağ sap | MAX98357A I2S yükselteç + mini hoparlör | ~7 g |
| Sol sap | LiPo 3,7 V 1000 mAh (BMS'li) | ~20 g |
| Sol sap | Şarj + 5 V çıkış modülü (USB-C) | ~3 g |
| - | Çerçeve + kablo/silikon | ~31 g |
| | **Toplam** | **~75 g** |

Pil süresi tahmini ~1 saat (Pi ~2,5 W, pil ~3,7 Wh).

## Çalışma akışı

1. Düğme veya Enter -> kare al
2. Wi-Fi ile API'ye gönder
3. Yanıtı sesli oku (hoparlör)

## Aşamalar

1. Laptop + kamera modülü USB ile test
2. Pi'ye kurulum, betik çalışsın
3. I2S ses ve hoparlör
4. LiPo + şarj modülüyle besleme
5. Gözlüğe montaj
6. Fiziksel düğme ekle (GPIO)
