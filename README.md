# 🎓 Pusula Öğrenci Bilgi Sistemi

## 📋 Proje Açıklaması

Pusula Öğrenci Bilgi Sistemi, .NET 9, Entity Framework Core ve PostgreSQL kullanılarak geliştirilmiş modern bir öğrenci yönetim sistemidir. Sistem, Admin, Öğretmen ve Öğrenci rolleri ile role-based access control (RBAC) sağlar.

### 🚀 Özellikler

- **Kullanıcı Yönetimi**: Admin, Öğretmen, Öğrenci rolleri
- **Öğrenci İşlemleri**: CRUD operasyonları, devamsızlık takibi
- **Öğretmen İşlemleri**: Ders yönetimi, öğrenci değerlendirme
- **Ders Yönetimi**: Ders oluşturma, öğrenci kaydı, not verme
- **Devamsızlık Sistemi**: Detaylı devamsızlık kayıtları
- **Not Sistemi**: Ders bazında not verme ve yorumlama
- **Güvenlik**: BCrypt ile şifre hashleme

## 🛠️ Teknolojiler

- **Backend**: .NET 9 Web API
- **ORM**: Entity Framework Core
- **Veritabanı**: PostgreSQL
- **Frontend**: HTML, CSS, JavaScript (Vanilla JS)
- **API Documentation**: Swagger/OpenAPI
- **Güvenlik**: BCrypt şifre hashleme

## 📦 Kurulum ve Çalıştırma Adımları

### Gereksinimler

- .NET 9 SDK
- PostgreSQL 12+
- Python 3.9+ (Frontend için)

### 1. Projeyi Klonlayın

```bash
git clone https://github.com/muharremergun/PusulaObsCase.git
cd PusulaObsCase
```

### 2. Veritabanı Kurulumu

```bash
# PostgreSQL'i başlatın
brew services start postgresql

# Veritabanı oluşturun
psql postgres -c "CREATE DATABASE pusula_obs;"

# Kullanıcı oluşturun
psql postgres -c "CREATE USER pusula_user WITH PASSWORD 'pusula123';"

# İzinleri verin
psql postgres -c "GRANT ALL PRIVILEGES ON DATABASE pusula_obs TO pusula_user;"
psql postgres -c "ALTER ROLE pusula_user WITH SUPERUSER;"
```

### 3. Backend Kurulumu

```bash
# Backend dizinine gidin
cd Backend/PusulaOBS.API

# NuGet paketlerini yükleyin
dotnet restore

# Veritabanı migration'larını uygulayın
dotnet ef database update

# Backend'i başlatın
dotnet run
```

Backend `http://localhost:5210` adresinde çalışacaktır.

### 4. Frontend Kurulumu

```bash
# Frontend dizinine gidin
cd Frontend

# HTTP sunucusunu başlatın
python3 -m http.server 8001
```

Frontend `http://localhost:8001` adresinde çalışacaktır.

## 🌐 Erişim Bilgileri

- **Frontend**: http://localhost:8001
- **Backend API**: http://localhost:5210
- **Swagger/API Docs**: http://localhost:5210/swagger

## 👥 Kullanıcı Test Bilgileri

### 🔑 Admin Kullanıcısı
- **Email**: `admin@test.com`
- **Şifre**: `admin123`
- **Rol**: Admin
- **Yetkiler**: 
  - Tüm öğrenci ve öğretmen işlemleri
  - Ders oluşturma ve yönetimi
  - Sistem yönetimi

### 👨‍🏫 Öğretmen Kullanıcıları
- **Email**: `teacher@test.com`
- **Şifre**: `teacher123`
- **Rol**: Öğretmen
- **Yetkiler**: 
  - Kendi derslerini görme ve yönetme
  - Öğrenci ekleme/çıkarma
  - Not verme ve yorumlama
  - Devamsızlık kaydı

- **Email**: `ayse@test.com`
- **Şifre**: `ayse123`
- **Rol**: Öğretmen

- **Email**: `mehmet@test.com`
- **Şifre**: `mehmet123`
- **Rol**: Öğretmen

### 👨‍🎓 Öğrenci Kullanıcıları
- **Email**: `student@test.com`
- **Şifre**: `student123`
- **Rol**: Öğrenci
- **Yetkiler**: 
  - Kendi bilgilerini görüntüleme
  - Notlarını görme
  - Öğretmen yorumlarını görme
  - Devamsızlık durumunu görme
- **Mevcut Veriler**: Programlama Temelleri dersine kayıtlı, not: 85, yorum: "Çok başarılı bir öğrenci. Kodlama konusunda yetenekli."

- **Email**: `zeynep@test.com`
- **Şifre**: `zeynep123`
- **Rol**: Öğrenci
- **Mevcut Veriler**: Programlama Temelleri dersine kayıtlı, not: 92, yorum: "Mükemmel performans. Ödevleri zamanında teslim ediyor."

- **Email**: `ali@test.com`
- **Şifre**: `ali123`
- **Rol**: Öğrenci
- **Mevcut Veriler**: Programlama Temelleri dersine kayıtlı, not: 78, yorum: "İyi çalışıyor ama daha fazla pratik yapması gerekiyor."

### 🆕 Yeni Kullanıcı Kaydı
Sistemde **Register** özelliği bulunmaktadır. Yeni kullanıcılar:
- Öğrenci veya Öğretmen olarak kayıt olabilir
- Kayıt sonrası giriş yapabilir
- Otomatik olarak gerekli tablolara eklenir

### 🌱 Seed Data (Hazır Test Verileri)
Sistem otomatik olarak aşağıdaki test verilerini içerir:

#### 📚 Dersler
- **Programlama Temelleri (BM101)**: 4 kredi, Ahmet Öğretmen
- **Veri Yapıları (BM201)**: 3 kredi, Ahmet Öğretmen

#### 📝 Ders Kayıtları ve Notlar
- **Emre Öğrenci**: Programlama Temelleri - Not: 85, Yorum: "Çok başarılı bir öğrenci. Kodlama konusunda yetenekli."
- **Zeynep Öğrenci**: Programlama Temelleri - Not: 92, Yorum: "Mükemmel performans. Ödevleri zamanında teslim ediyor."
- **Ali Öğrenci**: Programlama Temelleri - Not: 78, Yorum: "İyi çalışıyor ama daha fazla pratik yapması gerekiyor."

#### 📅 Devamsızlık Kayıtları
- **Emre**: 2 kez katıldı, 1 kez geç geldi
- **Zeynep**: 2 kez katıldı, 1 kez mazeretli
- **Ali**: 2 kez katıldı, 1 kez devamsız

## 🚨 Sorun Giderme

### Port Çakışması
```bash
# Çalışan süreçleri durdurun
pkill -f "dotnet run"
pkill -f "python3 -m http.server"

# Yeniden başlatın
dotnet run
python3 -m http.server 8001
```

### Veritabanı Bağlantı Hatası
```bash
# PostgreSQL servisini kontrol edin
brew services list | grep postgresql

# Servisi yeniden başlatın
brew services restart postgresql
```

### Migration Hatası
```bash
# Veritabanını sıfırlayın
dotnet ef database drop
dotnet ef database update
```

## 📱 Kullanım

### 🔐 Giriş ve Kayıt
1. **Kayıt Olun**: "Kayıt olun" linkine tıklayarak yeni hesap oluşturun
2. **Giriş Yapın**: Test kullanıcılarından biri ile giriş yapın

### 👑 Admin Paneli
- Tüm öğrenci ve öğretmen işlemleri
- Ders oluşturma ve yönetimi
- Sistem yönetimi

### 👨‍🏫 Öğretmen Paneli
- Kendi derslerini görme ve yönetme
- Öğrenci ekleme/çıkarma
- Not verme ve yorumlama
- Devamsızlık kaydı

### 👨‍🎓 Öğrenci Paneli
- Kendi bilgilerini görüntüleme
- Notlarını görme
- Öğretmen yorumlarını görme
- Devamsızlık durumunu görme