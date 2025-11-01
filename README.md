# SpeechToTextApp (WinForms, System.Speech)

Gerçek zamanlı konuşmayı mikrofondan metne çeviren basit bir WinForms uygulaması.

## Özellikler
- System.Speech.Recognition ile dikte (dictation) tabanlı ses tanıma
- Başlat/Durdur kontrolü
- Anlık metin akışı ve otomatik kaydırma
- Durum etiketi (Dinleniyor/Durduruldu)
- Tanıyıcı seçimi (InstalledRecognizers listesi)
- Windows Konuşma Ayarlarına kısayol

## Ekran Görünümü
Uygulama açıldığında üstte tanıyıcı seçimi ve ayar düğmesi, ortada metin kutusu, altta başlat/durdur düğmeleri ve durum etiketi bulunur.

## Gereksinimler
- Windows 10/11
- .NET Framework 4.8 (SDK ile) veya uyumlu Windows Desktop hedefi
- System.Speech (Framework referansı; csproj içinde ekli)
- Mikrofon erişimi
- Windows’ta konuşma tanıyıcı dili (Speech Recognizer) kurulu

## Kurulum (Windows Konuşma Dili)
1. Ayarlar > Zaman ve Dil > Dil ve Bölge > Dil ekle
   - Öneri: English (United States) (Speech bileşeni kesin bulunur)
   - Alternatif: Türkçe (Türkiye) (Speech bileşeni cihazınıza bağlıdır)
2. Dil seçeneklerinden “Speech/Konuşma” bileşenini yükleyin.
3. Ayarlar > Konuşma (Speech) > Speech language: Kurduğunuz dili seçin.
4. Ayarlar > Gizlilik ve Güvenlik > Mikrofon: erişim açık olmalı.
5. Gerekirse Windows’u yeniden başlatın.

## Derleme ve Çalıştırma
Komut satırından:

```powershell
# Derle (Release)
dotnet build "SpeechToTextApp.csproj" -c Release

# Çalıştır
./bin/Release/net48/SpeechToTextApp.exe
```

Visual Studio:
- Projeyi açın, F5 veya Ctrl+F5 ile çalıştırın.

## Kullanım
1. Üstteki açılır listeden bir tanıyıcı seçin (ör. Microsoft Speech Recognizer 8.0 for Windows (English - US)).
2. Gerekirse “Konuşma Ayarlarını Aç” ile Windows speech ayarına gidin ve bir dil seçin/kurun.
3. “Dinlemeyi Başlat”a tıklayın ve konuşun.
4. “Dinlemeyi Durdur” ile durdurun.

## Sorun Giderme
- "Uygun bir konuşma tanıyıcı bulunamadı": Windows’ta bir Speech Recognizer dili kurulu değil. Yukarıdaki kurulum adımlarını izleyin ve uygulamada "Tanıyıcıları Yenile" diyerek listeyi güncelleyin.
- "Mikrofon bulunamadı": Mikrofon takılı değil veya erişim izni kapalı. Mikrofon izinlerini açın ve varsayılan kayıt cihazını kontrol edin.
- Tanıma gecikmeli/düzensiz: Arka plandaki yüksek CPU/kayıt cihazı sorunlarını kontrol edin.

## Proje Yapısı
- Program.cs: WinForms giriş noktası
- Form1.Designer.cs: UI yerleşimi
- Form1.cs: Tanıma mantığı ve olaylar
- SpeechToTextApp.csproj: Proje dosyası

## Lisans
Bu depoda ayrı bir lisans belirtilmediyse, tüm haklar saklıdır.
