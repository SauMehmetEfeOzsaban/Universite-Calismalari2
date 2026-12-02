# Tatil Sitesi Yönetim Sistemi (C# / Windows Forms)

Nesne yönelimli programlama (kalıtım) ve dosya tabanlı veri saklama yöntemleriyle geliştirilmiş, masaüstü arayüzlü tatil sitesi yönetim uygulaması.

## Öne Çıkan Özellikler
- **Kalıtım Mimarisi:** `Mekan` üst sınıfından türeyen `Daire`, `Fitness`, `Havuz` sınıfları ile `Oturan` üst sınıfından türeyen `AileReisi` ve `Misafir` sınıfları.
- **Dosya Tabanlı CRUD İşlemleri:** `Mekan.txt`, `Data.txt`, `Odeme.txt`, `HavuzKul.txt` ve `Fitness.txt` dosyaları üzerinde ekleme, silme, güncelleme, listeleme ve raporlama.
- **Borç Kontrollü Tesis Erişimi:** Site sakinlerinin havuz ve fitness kullanımlarında daire borç durumunu kontrol edip sonucu (*kullandırıldı / kullandırılmadı*) ilgili kayıt dosyasına işleme.
- **Masaüstü Arayüz:** Tüm yönetim ve raporlama modüllerinin C# Windows Forms ekranları üzerinden yönetilmesi.