# 🎓 Pusula Öğrenci Bilgi Sistemi (OBS)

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
git clone <repository-url>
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

## 👥 Kullanıcı Test Bilgileri

### 🔑 Admin Kullanıcısı
- **Email**: `admin@pusula.edu.tr`
- **Şifre**: `admin123`
- **Rol**: Admin
- **Yetkiler**: 
  - Tüm öğrenci ve öğretmen işlemleri
  - Ders oluşturma ve yönetimi
  - Sistem yönetimi

### 👨‍🏫 Öğretmen Kullanıcıları
- **Email**: `test.ogretmen@pusula.edu.tr`
- **Şifre**: `123456`
- **Rol**: Öğretmen
- **Yetkiler**: 
  - Kendi derslerini görme ve yönetme
  - Öğrenci ekleme/çıkarma
  - Not verme ve yorumlama
  - Devamsızlık kaydı

- **Email**: `ahmet@pusula.edu.tr`
- **Şifre**: `123456`
- **Rol**: Öğretmen

### 👨‍🎓 Öğrenci Kullanıcıları
- **Email**: `test@pusula.edu.tr`
- **Şifre**: `123456`
- **Rol**: Öğrenci
- **Yetkiler**: 
  - Kendi bilgilerini görüntüleme
  - Notlarını görme
  - Öğretmen yorumlarını görme
  - Devamsızlık durumunu görme

- **Email**: `emre@pusula.edu.tr`
- **Şifre**: `123456`
- **Rol**: Öğrenci

### 🆕 Yeni Kullanıcı Kaydı
Sistemde **Register** özelliği bulunmaktadır. Yeni kullanıcılar:
- Öğrenci veya Öğretmen olarak kayıt olabilir
- Kayıt sonrası giriş yapabilir
- Otomatik olarak gerekli tablolara eklenir

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/login` - Kullanıcı girişi
- `POST /api/auth/register` - Kullanıcı kaydı

### Students
- `GET /api/students` - Tüm öğrencileri listele
- `POST /api/students` - Yeni öğrenci oluştur
- `PUT /api/students/{id}` - Öğrenci güncelle
- `DELETE /api/students/{id}` - Öğrenci sil
- `GET /api/students/{id}/grades` - Öğrenci notları

### Teachers
- `GET /api/teachers` - Tüm öğretmenleri listele
- `POST /api/teachers` - Yeni öğretmen oluştur
- `PUT /api/teachers/{id}` - Öğretmen güncelle
- `DELETE /api/teachers/{id}` - Öğretmen sil
- `GET /api/teachers/{id}/courses` - Öğretmen dersleri

### Courses
- `GET /api/courses` - Tüm dersleri listele
- `POST /api/courses` - Yeni ders oluştur
- `PUT /api/courses/{id}` - Ders güncelle
- `DELETE /api/courses/{id}` - Ders sil
- `GET /api/courses/{id}/students` - Ders öğrencileri
- `POST /api/courses/{id}/enroll` - Öğrenci kaydı
- `DELETE /api/courses/{id}/students/{studentId}` - Öğrenci çıkarma
- `PUT /api/courses/{id}/students/{studentId}/grade` - Not verme
- `PUT /api/courses/{id}/students/{studentId}/comment` - Yorum yapma

### Attendance
- `GET /api/attendance/student/{studentId}` - Öğrenci devamsızlıkları
- `GET /api/attendance/course/{courseId}` - Ders devamsızlıkları
- `POST /api/attendance` - Devamsızlık kaydı oluştur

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

## 🗄️ Veritabanı Yapısı

### Tablolar
- **Users**: Kullanıcı bilgileri
- **Students**: Öğrenci bilgileri
- **Teachers**: Öğretmen bilgileri
- **Courses**: Ders bilgileri
- **Enrollments**: Öğrenci-ders kayıtları
- **Attendances**: Devamsızlık kayıtları

### İlişkiler
- User → Student (1:1)
- User → Teacher (1:1)
- Teacher → Course (1:N)
- Student → Enrollment (1:N)
- Course → Enrollment (1:N)
- Student → Attendance (1:N)
- Course → Attendance (1:N)

## 🔐 Güvenlik

### Şifre Hashleme
Sistem BCrypt algoritması kullanarak şifreleri güvenli bir şekilde hashler:

- **Yeni kullanıcılar**: Şifreler otomatik olarak hashlenir
- **Mevcut kullanıcılar**: Şifreler script ile hashlenmiştir
- **Giriş doğrulama**: BCrypt ile şifre kontrolü yapılır

### Şifre Hashleme Script'i
Mevcut şifreleri hashlemek için:
```bash
cd Backend/PusulaOBS.API/Scripts
dotnet run
```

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

### Şifre Hashleme Hatası
```bash
# Şifre hashleme script'ini çalıştırın
cd Backend/PusulaOBS.API/Scripts
dotnet run
```

## 🏆 Yapılan Bonus Görevler

### 🔐 Güvenlik Özellikleri
- **BCrypt Şifre Hashleme**: Tüm şifreler güvenli şekilde hashlenir
- **Şifre Hashleme Script'i**: Mevcut şifreleri güvenli hale getiren otomatik script
- **Role-Based Access Control (RBAC)**: Detaylı yetki yönetimi

### 📊 Gelişmiş Özellikler
- **Devamsızlık Takibi**: 4 farklı durum (Present, Absent, Excused, Late)
- **Öğretmen Yorumları**: Öğrenci panelinde öğretmen yorumlarını görme
- **Ders Durumu Yönetimi**: Ders başladı, bitti, iptal edildi durumları
- **Öğrenci Re-enrollment**: Dersten çıkarılan öğrencilerin tekrar kaydı

### 🎨 Kullanıcı Deneyimi
- **Responsive Tasarım**: Modern ve kullanıcı dostu arayüz
- **Toast Bildirimleri**: Kullanıcı geri bildirimleri
- **Modal Sistemleri**: Dinamik form ve seçim modalları
- **Cache Busting**: Otomatik dosya güncelleme sistemi

### 🔧 Teknik İyileştirmeler
- **Entity Framework Core**: Modern ORM kullanımı
- **Async/Await Pattern**: Performans optimizasyonu
- **Repository Pattern**: Temiz kod mimarisi
- **DTO Pattern**: Güvenli veri transferi
- **Migration Sistemi**: Veritabanı versiyon yönetimi

### 📱 Frontend Özellikleri
- **Dinamik İçerik**: Rol bazlı sayfa içerikleri
- **Form Validasyonu**: Client-side ve server-side validasyon
- **Error Handling**: Kapsamlı hata yönetimi
- **Loading States**: Kullanıcı deneyimi iyileştirmeleri

### 🗄️ Veritabanı Özellikleri
- **PostgreSQL Entegrasyonu**: Production-ready veritabanı
- **Foreign Key Constraints**: Veri bütünlüğü
- **Indexing**: Performans optimizasyonu
- **Soft Delete**: Güvenli veri silme

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 👨‍💻 Geliştirici

Pusula Öğrenci Bilgi Sistemi - .NET 9 & PostgreSQL