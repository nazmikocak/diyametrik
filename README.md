<div align="center">
  <img src="Diyametrik.Web/wwwroot/img/favicon.svg" alt="" width="88" />
  <h1>Diyametrik</h1>
  <p>Pima Indians Diabetes veri seti için yapay zeka destekli, etkileşimli analiz paneli.</p>
  <p><a href="https://diyametrik.runasp.net"><strong>diyametrik.runasp.net</strong></a></p>

  <img src="https://img.shields.io/badge/C%23_14-512BD4?style=for-the-badge" alt="C# 14" />
  <img src="https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt="ASP.NET Core MVC" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Dapper-0A6F78?style=for-the-badge" alt="Dapper" />
  <img src="https://img.shields.io/badge/Microsoft_Agent_Framework-0078D4?style=for-the-badge" alt="Microsoft Agent Framework" />
  <img src="https://img.shields.io/badge/Gemini-8E75B2?style=for-the-badge&amp;logo=googlegemini&amp;logoColor=white" alt="Gemini" />
  <img src="https://img.shields.io/badge/Apache_ECharts-AA344D?style=for-the-badge&amp;logo=apacheecharts&amp;logoColor=white" alt="Apache ECharts" />
  <img src="https://img.shields.io/badge/GridStack-2FB0C8?style=for-the-badge" alt="GridStack" />
  <img src="https://img.shields.io/badge/Sass-CC6699?style=for-the-badge&amp;logo=sass&amp;logoColor=white" alt="Sass" />
  <img src="https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&amp;logo=javascript&amp;logoColor=black" alt="JavaScript" />
  <img src="https://img.shields.io/badge/AutoMapper-BE161D?style=for-the-badge" alt="AutoMapper" />
  <img src="https://img.shields.io/badge/Serilog-1F2A3A?style=for-the-badge" alt="Serilog" />
  <img src="https://img.shields.io/badge/GitHub_Actions-2088FF?style=for-the-badge&amp;logo=githubactions&amp;logoColor=white" alt="GitHub Actions" />
  <img src="https://img.shields.io/badge/MonsterASP.NET-2E8B4F?style=for-the-badge" alt="MonsterASP.NET" />
</div>

## Özet

Diyametrik, 768 kişinin diyabet ölçümlerini herkesin okuyabileceği grafiklere dönüştürür. Ziyaretçi verileri süzer ve karşılaştırır, hasta sayfasında riski hangi ölçümün artırdığını görür, panelde olmayan bir şeyi yapay zekaya düz cümleyle sorar.

Bir üniversite projesi olarak başladı, sonra baştan tasarlanıp yeniden yazıldı. Hasta adları kurgusaldır, ölçümler ve tanılar gerçektir. Sonuçlar tıbbi tavsiye değildir.

## Ekran Görüntüleri

**Tanıtım sayfası**

![Tanıtım sayfası](.github/screenshots/01-landing.webp)

**Panel**

![Filtreler, özet kartları ve grafikler](.github/screenshots/02-dashboard.webp)

**Hasta sayfası**

![Risk simülatörü ve riski etkileyen ölçümler](.github/screenshots/03-patient.webp)

**Grup karşılaştırma**

![İki yaş grubunun ölçümleri ve risk dağılımı](.github/screenshots/04-comparison.webp)

**Yapay zeka sohbeti**

![Telefonda yapay zekanın çizdiği grafik, bilgisayarda aynı grafiğin panele eklenmiş hali](.github/screenshots/05-chat.webp)

## Öne Çıkan Özellikler

* **Etkileşimli panel:** Grafiğe tıklayınca bütün panel süzülür. Kartlar taşınır ve büyütülür, filtreli görünüm bağlantıyla paylaşılır.
* **Açıklanabilir risk:** Hasta sayfası riski hangi ölçümün ne kadar artırdığını, kişinin yaşıtları arasındaki yerini ve benzer hastaları gösterir. Simülatör, değer değişince riski yeniden hesaplar.
* **Grafik çizen yapay zeka:** Ajan soruyu SQL'e çevirir, sonucu okur, uygun grafiği veya istatistik kartını çizer. Cevap panele eklenebilir. İkinci bir ajan paneldeki grafikleri yorumlar.
* **Güvenli sorgu:** Yapay zekanın yazdığı SQL ayrıştırılır, yalnızca tek bir `SELECT` geçer. Sorgu yalnızca `ai` şemasını okuyabilen ayrı bir veritabanı kullanıcısıyla, süre ve satır sınırıyla çalışır.
* **Gizlilik:** Üyelik yoktur, IP adresi kaydedilmez. Ziyaretçi her gün değişen anahtarlı bir özetle sayılır.
* **Tek tasarım dili:** Bütün ekranlar aynı Tag Helper bileşenlerini ve Sass değişkenlerini kullanır. Açık ve koyu tema vardır, harici bir arayüz framework'ü yoktur.

## Roller

| Rol | Yapabildikleri |
|---|---|
| Ziyaretçi | Üye olmadan paneli, hasta sayfalarını, grup karşılaştırmayı ve yapay zekayı kullanır |
| Yönetici | Hasta ve ölçümleri düzenler, ziyaretleri ve yapay zekaya sorulanları görür |
| Süper Admin | Ayrıca yönetici ekler, siler ve şifresini yeniler |

## Sistem Mimarisi

![Sistem mimarisi: tarayıcı, Web, Service, Repository, Infrastructure ve Entity katmanları, SQL Server ve Gemini](.github/architecture.svg)

* **Tek uygulama, katmanlı mimari.** Bağımlılık yukarıdan aşağıyadır; iş kuralları ve transaction sınırı yalnızca `Service` katmanındadır.
* **Veritabanına stored procedure ile erişilir.** Tek istisna, kısıtlı kullanıcıyla çalışan yapay zeka sorgularıdır.
* **Zaman UTC saklanır,** Türkiye saatine tek bir yerde çevrilir.

## Veritabanı Şeması

![Veritabanı şeması: 6 tablo, sütunları ve aralarındaki ilişkiler](.github/database.svg)

* Her tabloda ayrıca `created_at`, `updated_at` ve `deleted_at` sütunları vardır; kayıtlar silinmez, `deleted_at` ile işaretlenir.
* `risk_score` ve `risk_level` sütunlarını, ölçüm değişince trigger yazar.

## Model

| | |
|---|---|
| Algoritma | Lojistik regresyon |
| Girdiler | Glikoz, vücut kitle indeksi, yaş, gebelik sayısı ve soygeçmiş |
| Risk grupları | Düşük (%20'nin altı), orta (%20 ile %50 arası), yüksek (%50 ve üstü) |
| AUC | 0,838 |

AUC, 10 parçalı çapraz doğrulamayla hesaplanır. Formül veritabanında tek yerdedir: `fn_get_risk_score`.

## Veri Seti

ABD Ulusal Diyabet, Sindirim ve Böbrek Hastalıkları Enstitüsü (NIDDK) kaynaklı [Pima Indians Diabetes](https://www.openml.org/d/37), en az 21 yaşındaki 768 Pima kadınının ölçümlerini ve diyabet tanısını içerir. Hasta adları ve doğum tarihleri bu proje için üretilmiştir.

### Atıf

> J. W. Smith, J. E. Everhart, W. C. Dickson, W. C. Knowler, and R. S. Johannes. 1988. Using the ADAP Learning Algorithm to Forecast the Onset of Diabetes Mellitus. Proceedings of the Annual Symposium on Computer Application in Medical Care: 261-265. <https://pmc.ncbi.nlm.nih.gov/articles/PMC2245318/>

**Kullanım koşulları:** Veri seti OpenML'de herkese açık (Public) olarak yayımlanır ve ticari olmayan amaçla kullanılmaktadır. Diyametrik, NIDDK tarafından onaylanmış ya da desteklenmiş değildir.

## Proje Yapısı

```text
diyametrik/
├── Diyametrik.Web/             # Controller, Razor view, Tag Helper, Sass ve JavaScript
│   ├── TagHelpers/             # Ortak arayüz bileşenleri
│   ├── Styles/                 # Tasarım değişkenleri ve bileşen stilleri
│   └── wwwroot/js/             # ES modülleri
├── Diyametrik.Service/         # İş kuralları, hata kodları, eşlemeler
├── Diyametrik.Repository/      # Dapper erişimi ve UnitOfWork
│   └── Scripts/                # Sürümlü SQL script'leri
├── Diyametrik.Infrastructure/  # Yapay zeka ajanları, sorgu istemcisi, özetler
├── Diyametrik.Entity/          # Modeller, DTO'lar, enum'lar
├── .github/workflows/          # Her push'ta derleme ve yayın
├── CITATION.cff                # Proje ve veri seti atıf bilgisi
└── LICENSE
```

## Kurulum ve Çalıştırma

Gereksinimler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve SQL Server (Express yeterlidir). Sass derlemesi `dotnet build` içinde yapılır, Node.js gerekmez.

### 1. Veritabanı

Veritabanını oluşturup script'leri sırayla çalıştırın:

```bash
sqlcmd -S .\SQLEXPRESS -E -C -Q "CREATE DATABASE [diyametrik-dev-db] COLLATE Turkish_CI_AS"
cd Diyametrik.Repository/Scripts
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d diyametrik-dev-db -i V1__init.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d diyametrik-dev-db -i V2__procedures.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d diyametrik-dev-db -i V3__functions.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d diyametrik-dev-db -i V4__triggers.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d diyametrik-dev-db -i V5__seed_data.sql
```

### 2. Ayarlar

`Diyametrik.Web/appsettings.json` boş bir şablondur. Aynı klasörde `appsettings.Development.json` adıyla kopyalayıp doldurun; bu dosya depoya girmez.

| Bölüm | Değer |
|---|---|
| `ConnectionStrings` | SQL Server bağlantısı |
| `AutoMapperSettings` | AutoMapper lisans anahtarı (geliştirmede boş kalabilir) |
| `AppSettings` | Uygulamanın adresi: `https://localhost:7122` |
| `AdminSettings` | İlk yöneticinin e-postası ve şifresi |
| `SecuritySettings` | Ziyaretçi özeti anahtarı: Base64 biçiminde 32 rastgele bayt |
| `LlmSettings` | Gemini adresi (`https://generativelanguage.googleapis.com`), API anahtarı, sırayla denenecek modeller, süre (60) ve uzunluk (4096) sınırı |

### 3. Uygulama

```bash
dotnet run --project Diyametrik.Web --launch-profile https
```

Uygulama [https://localhost:7122](https://localhost:7122) adresinde açılır.

### 4. İlk giriş

`V5__seed_data.sql` süper admini şifresiz ekler. `/giris` adresinde `AdminSettings` bölümündeki e-posta ve şifreyle giriş yapın; hesap bu bilgilerle etkinleşir.

## Kaynak Gösterme

Projeyi bir çalışmada kullanırsanız [CITATION.cff](CITATION.cff) dosyasındaki bilgiyle atıf yapabilirsiniz.

## Lisans

Kaynak kod [MIT](LICENSE) lisanslıdır. Veri seti kendi kullanım koşullarına tabidir. Sesler Cuelume kütüphanesindendir (MIT).
