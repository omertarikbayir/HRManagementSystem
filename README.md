# 🏢 HR Management System | Personel ve İK Yönetim Sistemi

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/WPF-.NET-5C2D91.svg)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![REST API](https://img.shields.io/badge/REST-API-FF6C37.svg)](https://restfulapi.net/)
[![Clean Architecture](https://img.shields.io/badge/Clean-Architecture-4E8C6B.svg)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![JWT](https://img.shields.io/badge/JWT-Secure-000000.svg)](https://jwt.io/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

> 🇹🇷 **Türkçe** | 🇬🇧 **English** | 🖥️ **WPF Desktop** | ⚙️ **REST API** | 🏗️ **Clean Architecture** | 🔐 **JWT Auth**

---

## 🇹🇷 Türkçe

### Proje Özeti

**HR Management System**, kurumların insan kaynakları süreçlerini dijitalleştirmek için geliştirilmiş kapsamlı bir yönetim sistemidir. WPF masaüstü istemcisi, ASP.NET Core REST API, Entity Framework Core ile MSSQL veritabanı, PDF raporlama ve e-belge entegrasyonu sunar.

### Kullanım Senaryoları

- Personel bilgilerinin merkezi yönetimi
- İzin ve devamsızlık takibi
- Maaş hesaplama ve bordrolama
- Personel belgelerinin dijital arşivi
- E-belge (e-bordro) entegrasyonu

### Kullanılan Teknolojiler

| Bileşen | Teknoloji | Amaç |
|---------|-----------|------|
| .NET | 8.0 | Ana framework |
| WPF + MVVM | .NET 8 | Masaüstü istemci |
| ASP.NET Core | 8.0 | REST API + JWT |
| Entity Framework Core | 8.0 | ORM / Veritabanı |
| SQL Server | 2019+ | Veritabanı |
| QuestPDF / iTextSharp | Latest | PDF raporlama |
| xUnit | 2.5+ | Birim testleri |
| FluentValidation | 11.x | Model doğrulama |

### Proje Yapısı

```
HRManagementSystem/
├── HR.Core/                          # Domain, Entities, Enums, Interfaces
│   ├── Entities/                     # Employee, Leave, Attendance, Salary, Document
│   ├── Enums/                        # LeaveType, AttendanceStatus, DocumentType
│   ├── Interfaces/                   # IRepository<T>, IUnitOfWork, IReportService
│   └── Exceptions/                   # Domain-specific exceptions
│
├── HR.Infrastructure/                # Veritabanı, Repository, UoW
│   ├── Data/                         # ApplicationDbContext, Migrations
│   ├── Repositories/                 # GenericRepository + spesifik sorgular
│   └── Services/                     # DbInitializer, SeedData
│
├── HR.Services/                      # İş mantığı
│   ├── SalaryService.cs              # Maaş hesaplama motoru
│   ├── LeaveService.cs               # İzin yönetimi
│   ├── AttendanceService.cs          # Yoklama takibi
│   ├── PdfReportService.cs           # PDF raporlama (QuestPDF)
│   └── EBelgeService.cs              # E-belge entegrasyon stub'ı
│
├── HR.API/                           # REST API + JWT
│   ├── Controllers/                  # Employees, Leaves, Salaries, Reports
│   ├── Middleware/                   # JWT doğrulama, Exception Handling
│   ├── DTOs/                         # Request/Response modelleri
│   └── Validators/                   # FluentValidation kuralları
│
├── HR.WPF/                           # Masaüstü istemci (MVVM)
│   ├── Views/                        # MainWindow, EmployeeView, SalaryView
│   ├── ViewModels/                   # MVVM mantığı, Commands
│   ├── Services/                     # ApiClient, LocalizationService
│   └── Resources/                    # Styles, AppResources.tr.resx/en.resx
│
├── HR.Tests/                         # xUnit testleri
│   ├── UnitTests/                    # Servis mantığı testleri
│   └── IntegrationTests/             # API ve DB testleri
│
├── docker-compose.yml
├── HRManagementSystem.sln
├── README.md
└── .gitignore
```

### Özellikler

| Özellik | Açıklama |
|---------|----------|
| ✅ **Çift Dilli Arayüz (TR/EN)** | AppResources ile çalışma anında dil değişimi |
| ✅ **Personel Yönetimi** | CRUD işlemleri, departman bazlı filtreleme |
| ✅ **İzin Takibi** | Yıllık izin, hastalık izni, ücretsiz izin yönetimi |
| ✅ **Maaş Hesaplama** | Brüt/net hesaplama, SGK kesintileri, vergi dilimleri |
| ✅ **Devamsızlık Takibi** | Giriş/çıkış saatleri, gecikme raporları |
| ✅ **PDF Raporlama** | QuestPDF ile profesyonel PDF çıktıları |
| ✅ **E-Belge Entegrasyonu** | E-bordro stub yapısı (GİB uyumlu) |
| ✅ **JWT Güvenliği** | Token tabanlı API kimlik doğrulama |
| ✅ **Docker Desteği** | Tek komutla ayağa kaldırma |
| ✅ **Sağlık Kontrolü** | `/health` endpoint'i ile canlılık takibi |

### Hızlı Başlangıç

#### 1. Projeyi Klonla

```bash
git clone https://github.com/omertarikbayir/HRManagementSystem.git
cd HRManagementSystem
```

#### 2. Bağımlılıkları Yükle ve Derle

```bash
dotnet restore
dotnet build HRManagementSystem.sln -c Release
```

#### 3. Connection String'i Güncelle

`HR.API/appsettings.json` dosyasını düzenleyin:

```json
{
  "ConnectionStrings": {
    "Default": "Server=(localdb)\\mssqllocaldb;Database=HRDB;Trusted_Connection=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyHere12345678901234567890",
    "Issuer": "HRApi",
    "Audience": "HRClient"
  }
}
```

#### 4. Veritabanı Migration'larını Çalıştır

```bash
dotnet ef database update --project HR.Infrastructure --startup-project HR.API
```

#### 5. Uygulamayı Başlat

**API Sunucusu:**
```bash
dotnet run --project HR.API --launch-profile https
```

**WPF İstemcisi:**
```bash
dotnet run --project HR.WPF
```

**Docker ile:**
```bash
docker-compose up --build
```

#### 6. Swagger ve Sağlık Kontrolü

- Swagger UI: `https://localhost:5001/swagger`
- Health Check: `GET https://localhost:5001/health`

### API Endpoint'leri (Örnek)

| Metot | Endpoint | Açıklama |
|-------|----------|----------|
| POST | `/api/auth/login` | Kullanıcı girişi, JWT token döner |
| GET | `/api/employees` | Tüm personelleri listele |
| GET | `/api/employees/{id}` | Personel detayını getir |
| POST | `/api/employees` | Yeni personel ekle |
| PUT | `/api/employees/{id}` | Personel bilgilerini güncelle |
| DELETE | `/api/employees/{id}` | Personeli sil (soft delete) |
| GET | `/api/leaves/employee/{id}` | Personelin izinlerini getir |
| POST | `/api/salaries/calculate/{id}` | Maaş hesaplama |
| GET | `/api/reports/salary/{month}` | Aylık maaş raporu (PDF/Excel) |

### Kullanım Örneği (C#)

```csharp
// Repository + Unit of Work kullanımı
public class SalaryService : ISalaryService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<decimal> CalculateNetSalaryAsync(int employeeId, int year, int month)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(employeeId);
        var grossSalary = employee.GrossSalary;
        
        // SGK işçi payı (%14)
        var sgkEmployee = grossSalary * 0.14m;
        
        // Gelir vergisi (dilimlere göre)
        var incomeTax = CalculateIncomeTax(grossSalary - sgkEmployee);
        
        // Net maaş hesaplama
        return grossSalary - sgkEmployee - incomeTax;
    }
}

// PDF Raporlama
var reportService = new PdfReportService();
var reportBytes = await reportService.GeneratePayrollReportAsync(employeeId, month);
File.WriteAllBytes($"Payroll_{employeeId}_{month}.pdf", reportBytes);
```

### Testleri Çalıştırma

```bash
dotnet test HRManagementSystem.sln -c Release
```

---

## 🇬🇧 English

### Project Summary

**HR Management System** is a comprehensive management system developed to digitalize corporate human resources processes. It features a WPF desktop client, ASP.NET Core REST API, Entity Framework Core with MSSQL database, PDF reporting, and e-document integration.

### Use Cases

- Centralized employee information management
- Leave and absence tracking
- Salary calculation and payroll management
- Digital archiving of employee documents
- E-document (e-payroll) integration

### Technologies Used

| Component | Technology | Purpose |
|-----------|------------|---------|
| .NET | 8.0 | Main framework |
| WPF + MVVM | .NET 8 | Desktop client |
| ASP.NET Core | 8.0 | REST API + JWT |
| Entity Framework Core | 8.0 | ORM / Database |
| SQL Server | 2019+ | Database |
| QuestPDF / iTextSharp | Latest | PDF reporting |
| xUnit | 2.5+ | Unit testing |
| FluentValidation | 11.x | Model validation |

### Project Structure

```
HRManagementSystem/
├── HR.Core/                          # Domain, Entities, Enums, Interfaces
├── HR.Infrastructure/                # Database, Repository, UoW
├── HR.Services/                      # Business logic
├── HR.API/                           # REST API + JWT
├── HR.WPF/                           # Desktop client (MVVM)
├── HR.Tests/                         # xUnit tests
├── docker-compose.yml
├── HRManagementSystem.sln
├── README.md
└── .gitignore
```

### Features

| Feature | Description |
|---------|-------------|
| ✅ **Bilingual UI (TR/EN)** | Runtime language switching with AppResources |
| ✅ **Employee Management** | CRUD operations, department-based filtering |
| ✅ **Leave Tracking** | Annual, sick, and unpaid leave management |
| ✅ **Salary Calculation** | Gross/net calculation, SGK deductions, tax brackets |
| ✅ **Attendance Tracking** | Check-in/out times, delay reports |
| ✅ **PDF Reporting** | Professional PDF output with QuestPDF |
| ✅ **E-Document Integration** | E-payroll stub structure (GİB compatible) |
| ✅ **JWT Security** | Token-based API authentication |
| ✅ **Docker Support** | One-command startup |
| ✅ **Health Check** | `/health` endpoint for liveness monitoring |

### Quick Start

```bash
# Clone repository
git clone https://github.com/omertarikbayir/HRManagementSystem.git
cd HRManagementSystem

# Restore and build
dotnet restore
dotnet build HRManagementSystem.sln -c Release

# Update database
dotnet ef database update --project HR.Infrastructure --startup-project HR.API

# Run API
dotnet run --project HR.API --launch-profile https

# Run WPF client
dotnet run --project HR.WPF

# Or run with Docker
docker-compose up --build
```

### API Endpoints (Example)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | User login, returns JWT token |
| GET | `/api/employees` | List all employees |
| GET | `/api/employees/{id}` | Get employee details |
| POST | `/api/employees` | Add new employee |
| GET | `/api/leaves/employee/{id}` | Get employee leaves |
| POST | `/api/salaries/calculate/{id}` | Calculate salary |

### Running Tests

```bash
dotnet test HRManagementSystem.sln -c Release
```

---

## 📝 Notlar | Notes

- Bu proje **kurumsal kullanıma hazır** bir şablon olarak tasarlanmıştır | This project is designed as a **production-ready enterprise template**
- E-belge entegrasyonu için GİB sertifikaları gereklidir | GİB certificates required for real e-document integration
- JWT secret key'ini production ortamında değiştirin | Change JWT secret key in production

---

## 📄 Lisans | License

MIT License - detaylar için [LICENSE](LICENSE) dosyasına bakın | See [LICENSE](LICENSE) file for details.

---

**Production-grade, senior-level HR management system ready for enterprise deployment.**
**Kurumsal dağıtıma hazır, senior seviye İK yönetim sistemi.**
