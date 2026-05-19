[README.md](https://github.com/user-attachments/files/28014659/README.md)
# Parking Automation App

## Proje Hakkında

Parking Automation App, otopark işletmelerinde araç giriş-çıkış işlemlerini dijital ortamda yönetmek için geliştirilmiş bir masaüstü otomasyon sistemidir.

Bu sistem sayesinde otoparka giren ve çıkan araçlar kayıt altına alınır, park yeri doluluk durumu takip edilir, araçların içeride kalma süresi hesaplanır ve ödeme işlemleri yönetilir.

## Projenin Amacı

Bu projenin amacı, manuel otopark takibi sırasında oluşabilecek karışıklıkları, zaman kaybını ve kayıt hatalarını önlemektir.

Sistem; araç kayıtlarını, park yeri durumlarını, abonelik işlemlerini, ödeme kayıtlarını ve raporları tek bir arayüz üzerinden yönetmeyi sağlar.

## Kullanılan Teknolojiler

- C#
- Windows Forms
- SQL Server
- ADO.NET
- Visual Studio
- GitHub

## Temel Özellikler

- Kullanıcı giriş sistemi
- Kullanıcı ekleme ve silme
- Araç giriş işlemi
- Araç çıkış işlemi
- Otomatik ücret hesaplama
- Ödeme yöntemi seçimi
  - Nakit
  - Kart
  - Havale/EFT
  - Abone
- Abone araç yönetimi
- Abone araçlara 0 TL ücretlendirme
- Araç listesi ve plaka arama
- Günlük ve toplam gelir raporları
- Ödeme türüne göre gelir raporu
- Park yeri doluluk kontrolü
- Park yeri haritası
- Dolu park yerine tıklayınca araç bilgisi gösterme
- Dashboard üzerinden canlı istatistik takibi
- Canlı tarih ve saat gösterimi
- Dark mode desteği
- Splash/loading ekranı
- Modern kullanıcı arayüzü

## Veritabanı Tabloları

Projede kullanılan temel veritabanı tabloları şunlardır:

- Users
- Vehicles
- ParkingSpots
- ParkingTransactions
- Subscribers
- Payments

## Giriş Bilgileri

Varsayılan kullanıcı bilgileri:

```text
Kullanıcı Adı: admin
Şifre: 1234
Kurulum
SQL Server ve SQL Server Management Studio kurulu olmalıdır.
database.sql dosyası SQL Server üzerinde çalıştırılmalıdır.
Visual Studio ile proje açılmalıdır.
Bağlantı cümlesi kontrol edilmelidir:
Server=localhost\\SQLEXPRESS;Database=ParkingAutomationDB;Trusted_Connection=True;
Proje çalıştırılır.
Proje Akışı
Splash ekranı açılır.
Kullanıcı giriş ekranına yönlendirilir.
Başarılı girişten sonra ana panel açılır.
Ana panel üzerinden araç giriş, araç çıkış, araç listesi, abone işlemleri, raporlar, kullanıcı yönetimi ve park haritası ekranlarına erişilir.
Geliştirici Notu

Bu proje, otopark işletmelerinin temel ihtiyaçlarını karşılayan bir masaüstü otomasyon sistemi olarak geliştirilmiştir. Sistem, araç takibi ve ödeme yönetimi yanında, görsel park haritası ve raporlama özellikleriyle desteklenmiştir.

## Ekran Görüntüleri

### Splash Screen
![Splash Screen](Screenshots/01_splash.png)

### Login Ekranı
![Login](Screenshots/02_login.png)

### Dashboard
![Dashboard](Screenshots/03_dashboard.png)

### Araç Giriş
![Araç Giriş](Screenshots/04_vehicle_entry.png)

### Araç Çıkış
![Araç Çıkış](Screenshots/05_vehicle_exit.png)

### Araç Listesi
![Araç Listesi](Screenshots/06_vehicle_list.png)

### Raporlar
![Raporlar](Screenshots/07_reports.png)

### Abone İşlemleri
![Abone İşlemleri](Screenshots/08_subscribers.png)

### Kullanıcı Yönetimi
![Kullanıcı Yönetimi](Screenshots/09_users.png)

### Park Haritası
![Park Haritası](Screenshots/10_parking_map.png)
