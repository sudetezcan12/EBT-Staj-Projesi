# EBT — Kapasite Başvuru ve Tahsisat Yönetimi

![BOTAŞ logosu](frontend/src/botas-logo.png)

Staj kapsamında geliştirilen bu tam yığın web uygulaması; kapasite başvurularını, lokasyonları ve tahsisat takibini tek bir akışta toplar. Kullanıcı arayüzü React ile, servis katmanı ASP.NET Core Web API ile, veri erişimi Entity Framework Core ve PostgreSQL ile geliştirilmiştir.

## Öne çıkan akışlar

- **Taşıtan:** hesap oluşturur, kapasiteyi lokasyon ve tarih aralığıyla başvurur, başvuru durumunu ve günlük tahsilat görünümünü takip eder.
- **Taşıyan:** lokasyon ve kapasite kayıtlarını yönetir, başvuruları inceler ve tahsisat/rapor ekranlarını kullanır.
- **Yönetici:** kullanıcıları görüntüler ve kullanıcı rollerini yönetir.
- **Raporlama:** tahsisat özeti ve CSV dışa aktarımı için API uçları bulunur.

## Mimari

```mermaid
graph LR
  A[React arayüzü] -->|HTTP / JSON| B[ASP.NET Core Web API]
  B --> C[Servis ve repository katmanı]
  C --> D[Entity Framework Core]
  D --> E[(PostgreSQL)]
```

## Teknolojiler

- **Frontend:** React, React Router, Axios
- **Backend:** C#, ASP.NET Core Web API, .NET 10
- **Veri:** Entity Framework Core, PostgreSQL
- **API belgeleri:** Swagger / OpenAPI

## Depo yapısı

- `Core/Domain` — temel modeller
- `Core/Application` — servis ve repository arayüzleri
- `Infstructure/Persistence` — DbContext, migration'lar, repository ve servisler
- `Presentation/API` — API başlangıcı, denetleyiciler ve oturum yardımcıları
- `frontend/` — React uygulaması
- `test/` — örnek konsol projesi

## Yerelde çalıştırma

Gerekenler: .NET 10 SDK, EF Core CLI, Node.js/npm ve PostgreSQL. Önce PostgreSQL'de boş bir `botas_db` veritabanı oluşturun.

### API

Proje kökünden veritabanı bağlantısını yerel .NET User Secrets'a ekleyin. Gerçek parolanızı repodaki dosyalara koymayın.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=botas_db;Username=postgres;Password=KENDI_PAROLANIZ" --project Presentation/API
dotnet ef database update --project Infstructure/Persistence --startup-project Presentation/API
dotnet run --project Presentation/API --launch-profile http
```

API `http://localhost:5287` adresinde, Swagger arayüzü `http://localhost:5287/swagger` adresinde açılır. EF Core CLI yüklü değilse `dotnet tool install --global dotnet-ef` ile kurun.

### Frontend

Başka bir terminalde:

```powershell
cd frontend
npm install
npm start
```

Web uygulaması `http://localhost:3000` adresinde açılır. Geliştirme API adresi `frontend/src/api.js` içindeki `API_BASE_URL` sabitinden ayarlanır.

## Ekran görüntüleri

Uygulamanın giriş, taşıtan ve taşıyan panellerinden örnek ekranlar:

| Giriş | Taşıtan paneli |
|---|---|
| <img src="docs/screenshots/165306.png" alt="Giriş ekranı" width="100%"> | <img src="docs/screenshots/165509.png" alt="Taşıtan genel bakış paneli" width="100%"> |
| **Giriş ekranı** | **Genel bakış** |
| <img src="docs/screenshots/165523.png" alt="Başvurularım ekranı" width="100%"> | <img src="docs/screenshots/165516.png" alt="Yeni kapasite başvurusu ekranı" width="100%"> |
| **Başvurularım** | **Yeni kapasite başvurusu** |
| <img src="docs/screenshots/165535.png" alt="Tahsilat takibi ekranı" width="100%"> | <img src="docs/screenshots/165556.png" alt="Taşıyan yönetim paneli" width="100%"> |
| **Tahsilat takibi** | **Taşıyan yönetim paneli** |
| <img src="docs/screenshots/165602.png" alt="Kullanıcı ve rol yönetimi ekranı" width="100%"> | <img src="docs/screenshots/165611.png" alt="Kapasite başvurusu onayları ekranı" width="100%"> |
| **Kullanıcı ve rol yönetimi** | **Başvuru onayları** |
| <img src="docs/screenshots/165617.png" alt="Tahsisat ve fatura ekranı" width="100%"> | |
| **Tahsisat ve fatura** | |

Görseller, staj prototipinin örnek arayüz akışlarını gösterir. Ekranlarda yer alan kayıtlar demo verileridir.

## Güvenlik ve kapsam

- `appsettings.Example.json` yalnızca yer tutucu parola içerir; yerel `appsettings.json` dosyaları Git'e eklenmez.
- Teslim ZIP'indeki PostgreSQL yedeği kişisel/örnek kayıtlar içerebileceği için depoya eklenmemiştir.
- Bu çalışma staj prototipidir. Üretime almadan önce parola saklama, oturum yönetimi, yetkilendirme ve dağıtım ayarları ayrıca güvenlik incelemesinden geçirilmelidir.
