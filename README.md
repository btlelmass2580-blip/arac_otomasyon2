# 🚗 Elmas Araç Kiralama Otomasyonu (arac_otomasyon2)

## 📌 Proje Hakkında
Bu proje, araç kiralama süreçlerini dijital ortamda merkeziyetçi bir yapıyla yönetmek amacıyla geliştirilmiş masaüstü tabanlı bir otomasyon sistemidir. Geliştirilen sistem sayesinde müşteri kayıtları, mevcut araç filosu, kiralama operasyonları ve sistem istatistikleri güvenli bir şekilde takip edilebilmektedir. Yetkili kullanıcılar güvenli giriş ekranı üzerinden arayüz panellerine erişerek araç, müşteri ve kiralama süreçlerini uçtan uca yönetebilir, veritabanı destekli otomatik hesaplamalar ve dinamik sorgularla sistem analizini gerçekleştirebilir.

---

## 🛠️ Kullanılan Teknolojiler
* 💻 **Programlama Dili:** C# (.NET Framework)
* 🖥️ **Arayüz Teknolojisi:** Windows Forms (WinForms)
* 🧰 **Geliştirme Ortamı:** Visual Studio 2022
* 🗄️ **Veri Tabanı Teknolojisi:** Microsoft SQL Server (SSMS)
* 🔗 **Veri Erişim Teknolojisi:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`) & Typed DataSet (`ELMAS2ARAÇDataSet`)
* ⚡ **Veri Tabanı Otomasyonu:** SQL Trigger (Tetikleyici) & İlişkisel Kısıtlamalar (PK / FK)

---

## 📊 Veri Tabanı Yapısı (`Betül_Elmas`)
Sistem mimarisi, veri bütünlüğünü ve ilişkisel veri modeli kurallarını korumak adına **Primary Key (PK)** ve **Foreign Key (FK)** ilişkileriyle yapılandırılmış **7 ana tablodan** oluşmaktadır.

### 📋 Tablo Detayları

#### 1. Müşteri Yönetim Tablosu (`Table_Customers`)
* **Müşteri Kimliği (`customer_id`):** Otomatik artan benzersiz numara (Birincil Anahtar - PK).
* **Kişisel Bilgiler:** Müşterinin adı (`customer_name`), soyadı (`customer_surname`) ve yaşı (`customer_age`).
* **İlişkisel Bilgiler:** Cinsiyet (`gender_id` - FK) ve şehir (`city_id` - FK) referans alanları.
* **İletişim ve Belge Bilgileri:** Telefon (`customer_tel`), e-posta adresi (`customer_mail`) ve sürücü belgesi (`driver_license_no`) detayları.

#### 2. Araç Yönetim Tablosu (`Table_Cars`)
* **Araç Kimliği (`car_id`):** Otomatik artan benzersiz numara (Birincil Anahtar - PK).
* **Teknik Detaylar:** Aracın tescilli plakası (`plate`), marka referansı (`brand_id` - FK), modeli (`model`), üretim yılı (`model_year`) ve yakıt türü referansı (`fuel_id` - FK).
* **Finansal & Durum Bilgisi:** Aracın günlük kiralama ücreti (`daily_price`) ile kiralanmaya uygun olup olmadığını belirten müsaitlik durumu (`is_available`).

#### 3. Kiralama İşlemleri Tablosu (`Table_Rentals`)
* **Kiralama Kimliği (`rental_id`):** İşlem takip numarası (Birincil Anahtar - PK).
* **İlişkili Referanslar:** Kiralamayı yapan müşterinin (`customer_id` - FK) ve kiralanan aracın (`car_id` - FK) veri tabanındaki dış anahtar karşılıkları.
* **Zaman ve Maliyet Yönetimi:** Aracın alış tarihi (`rent_date`), teslim tarihi (`return_date`), SQL Trigger tarafından otomatik hesaplanan toplam gün sayısı (`total_days`) ve toplam kiralama ücreti (`total_price`).

#### 4. Araç Marka Tablosu (`Table_Brands`)
* **Marka Kimliği (`brand_id`):** Benzersiz marka numarası (Birincil Anahtar - PK).
* **Marka Adı (`brand_name`):** Araç markalarını tutan metinsel alan *(Örn: Fiat, Volkswagen, BMW, Renault, Mercedes, Toyota)*.

#### 5. Yakıt Türü Tablosu (`Table_FuelTypes`)
* **Yakıt Kimliği (`fuel_id`):** Benzersiz yakıt türü numarası (Birincil Anahtar - PK).
* **Yakıt Adı (`fuel_name`):** Araçların yakıt tipini belirten alan *(Benzin, Dizel, Hibrit, Elektrik, LPG)*.

#### 6. Şehir Tablosu (`Table_Cities`)
* **Şehir Kimliği (`city_id`):** Benzersiz şehir numarası (Birincil Anahtar - PK).
* **Şehir Adı (`city_name`):** Müşterilerin kayıtlı olduğu il bilgileri *(İstanbul, Ankara, İzmir, Bursa, Antalya, Burdur)*.

#### 7. Cinsiyet Tablosu (`Table_Gender`)
* **Cinsiyet Kimliği (`gender_id`):** Benzersiz cinsiyet numarası (Birincil Anahtar - PK).
* **Cinsiyet Adı (`gender_name`):** Müşteri cinsiyet tanımları *(Erkek, Kadın)*.

---

## 🚀 Proje Özellikleri
* 🔐 **Kullanıcı Giriş Kontrolü (`Form_User_Login`):** Sisteme yalnızca yetkili personelin erişmesini sağlayan kullanıcı doğrulama ekranı.
* 👥 **Müşteri Yönetimi (`Form1`):** Dinamik olarak yeni müşteri ekleme, hatalı kayıtları güncelleme, silme ve veri tabanındaki tüm kayıtları tablo (`DataGridView`) üzerinde anlık listeleme işlemleri.
* 🚘 **Araç Filo Yönetimi (`Form_Araclar`):** `MaskedTextBox` destekli formatlı plaka girişi ile araca ait teknik ve finansal parametrelerin eklenmesi, düzenlenmesi, silinmesi ve müsaitlik durumunun yönetilmesi.
* 📝 **Akıllı Kiralama ve Trigger Kontrolü (`Form_Kiralama`):** Seçili müşteri ve uygun araç eşleştirmesiyle yeni kiralama kaydı başlatma; alış-teslim tarihine göre toplam gün ve fiyatın **SQL Trigger** ile otomatik hesaplanması ve halihazırda kirada olan (`is_available = 0`) aracın tekrar kiralanmasının engellenmesi.
* 📊 **İstatistik ve Sistem Analizi (`Form_Istatistikler`):** Veri tabanında biriken filo, müşteri ve kiralama geçmişi üzerinde anlık özet verilerin ve ciro analizlerinin takip edilmesi.

---

## ⚙️ Kurulum Adımları
1. Proje kaynak kodlarını yerel bilgisayarınıza indirin veya Git ile klonlayın:
   ```bash
   git clone https://github.com


   
🔄 Kullanım Senaryosu

1. Yetkili Girişi: Personel  ekranından kullanıcı bilgilerini doğrulayarak ana menüye geçiş yapar.Form_User_Login
2. Müşteri Kaydı: Form1 üzerinden kiralama yapacak yeni müşterinin kimlik, şehir, iletişim ve ehliyet bilgileri tanımlanır.
3. Filo Girişi: Form_Araclar ekranından kiraya verilecek araçların plaka, marka, yakıt türü ve günlük ücret bilgileri sisteme girilir.
4. Kiralama Operasyonu: Form_Kiralama ekranında müşteri ve müsait durumdaki () araç seçilir; tarih aralığı belirlendiğinde sistem otomatik olarak gün ve fiyat hesabını yaparak kaydı tamamlar ve aracı kirada durumuna günceller.is_available = 1
5. İstatistik Takibi: Form_Istatistikler ekranından güncel filo durumu, aktif kiralamalar ve toplam gelir analizi incelenir.

📺 Sistem Ekranları ve Modüller

1. Giriş Ekranı ():Form_User_Login Yetkisiz erişimleri önleyen güvenlik ve oturum açma modülü.
2. Ana Menü Paneli ():ELMAS_ARAÇ_KİRALAMA Müşteri, araç, kiralama ve istatistik modüllerine hızlı erişim sağlayan merkezi yönetim ekranı.
3. Müşteri Yönetim Ekranı ():Form1 Müşteri Ekle / Güncelle / Sil / Listele işlemlerinin gerçekleştirildiği ve kayıtların  üzerinde listelendiği ekran.DataGridView
4. Araç Yönetim Ekranı ():Form_Araclar Filodaki araçların plaka, marka, model, yakıt türü, günlük ücret ve anlık doluluk/boşluk durumlarının yönetildiği modül.
5. Kiralama İşlemleri Ekranı ():Form_Kiralama Müşteri-araç eşleştirmesinin yapıldığı, tarih seçimi ile SQL Trigger üzerinden otomatik tutar hesaplamasının gerçekleştirildiği operasyon ekranı.
6. İstatistik Ekranı ():Form_Istatistikler Sistemdeki toplam araç, müşteri, kiralama sayısı ve finansal özetlerin görüntülendiği analiz paneli.

🔮 Gelecekte Eklenebilecek Özellikler

• 🌐 İnternet üzerinden erişilebilir online rezervasyon ve ön talep sistemi.
• 🔧 Araçların kilometre, periyodik bakım, servis ve muayene zamanlarının takibini yapan bakım modülü.
• 🛡️ Araçlara ait kasko, trafik sigortası ve hasar kayıtlarının yönetim sistemi.
• 📈 Grafik destekli, dönem bazlı gelişmiş görsel raporlama ve istatistik panelleri.
• 📄 Kiralama sözleşmelerinin PDF formatında dışa aktarılması ve yazdırılması.



erDiagram
    Table_Customers {
        int customer_id PK
        string customer_name
        string customer_surname
        int customer_age
        int gender_id FK
        int city_id FK
        string customer_tel
        string customer_mail
        string driver_license_no
    }

    Table_Cars {
        int car_id PK
        string plate
        int brand_id FK
        string model
        int model_year
        int fuel_id FK
        decimal daily_price
        bit is_available
    }

    Table_Rentals {
        int rental_id PK
        int customer_id FK
        int car_id FK
        date rent_date
        date return_date
        int total_days
        decimal total_price
    }

    Table_Brands {
        int brand_id PK
        string brand_name
    }

    Table_FuelTypes {
        int fuel_id PK
        string fuel_name
    }

    Table_Cities {
        int city_id PK
        string city_name
    }

    Table_Gender {
        int gender_id PK
        string gender_name
    }

    Table_Customers ||--o{ Table_Rentals : "kiralar"
    Table_Cars ||--o{ Table_Rentals : "kiralanır"
    Table_Brands ||--o{ Table_Cars : "tanımlar"
    Table_FuelTypes ||--o{ Table_Cars : "belirler"
    Table_Cities ||--o{ Table_Customers : "kayıtlıdır"
    Table_Gender ||--o{ Table_Customers : "sahiptir"











👨 💻 GELİŞTİRİCİ
• Ad Soyad: Betül ELMAS
• Üniversite: Mehmet Akif Ersoy Üniversitesi
• Bölüm: Yönetim Bilişim Sistemleri
• GitHub: @btlelmass2580-blip




