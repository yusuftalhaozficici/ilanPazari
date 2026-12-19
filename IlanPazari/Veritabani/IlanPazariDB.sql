/* =====================================================
   İLAN PAZARI - VTYS Final Projesi (MS SQL Server)
   Sırası: veritabanı, tablolar, index, trigger, view,
           stored procedure, örnek veriler
   ===================================================== */

USE master;
GO

-- Script her çalıştığında veritabanını sıfırdan kurar
IF DB_ID(N'IlanPazariDB') IS NOT NULL
BEGIN
    ALTER DATABASE IlanPazariDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE IlanPazariDB;
END
GO

CREATE DATABASE IlanPazariDB;
GO

USE IlanPazariDB;
GO

/* ===================== TABLOLAR ===================== */

CREATE TABLE Kullanicilar
(
    KullaniciID  INT IDENTITY(1,1) PRIMARY KEY,
    Ad           NVARCHAR(50)  NOT NULL,
    Soyad        NVARCHAR(50)  NOT NULL,
    Eposta       NVARCHAR(100) NOT NULL UNIQUE,
    Telefon      NVARCHAR(20)  NULL,
    Sehir        NVARCHAR(50)  NULL,
    KayitTarihi  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Kategoriler
(
    KategoriID   INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi  NVARCHAR(50)  NOT NULL UNIQUE,
    Aciklama     NVARCHAR(200) NULL
);
GO

CREATE TABLE Ilanlar
(
    IlanID       INT IDENTITY(1,1) PRIMARY KEY,
    Baslik       NVARCHAR(150)  NOT NULL,
    Aciklama     NVARCHAR(1000) NULL,
    Fiyat        DECIMAL(18,2)  NOT NULL CHECK (Fiyat >= 0),
    Sehir        NVARCHAR(50)   NOT NULL,
    Durum        NVARCHAR(20)   NOT NULL DEFAULT N'Aktif'
                 CHECK (Durum IN (N'Aktif', N'Satıldı', N'Pasif')),
    IlanTarihi   DATETIME       NOT NULL DEFAULT GETDATE(),
    KullaniciID  INT NOT NULL FOREIGN KEY REFERENCES Kullanicilar(KullaniciID),
    KategoriID   INT NOT NULL FOREIGN KEY REFERENCES Kategoriler(KategoriID)
);
GO

-- Kullanıcı ile ilan arasındaki çoktan çoğa ilişki
CREATE TABLE Favoriler
(
    FavoriID       INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID    INT NOT NULL FOREIGN KEY REFERENCES Kullanicilar(KullaniciID),
    IlanID         INT NOT NULL FOREIGN KEY REFERENCES Ilanlar(IlanID) ON DELETE CASCADE,
    EklenmeTarihi  DATETIME NOT NULL DEFAULT GETDATE(),
    UNIQUE (KullaniciID, IlanID)
);
GO

/* ===================== INDEX'LER ===================== */

CREATE INDEX IX_Ilanlar_KategoriID ON Ilanlar (KategoriID);
CREATE INDEX IX_Ilanlar_KullaniciID ON Ilanlar (KullaniciID);
CREATE INDEX IX_Ilanlar_Fiyat ON Ilanlar (Fiyat DESC);
CREATE INDEX IX_Favoriler_IlanID ON Favoriler (IlanID);
GO

/* ===================== TRIGGER'LAR ===================== */

-- Kullanıcı kendi ilanını favoriye ekleyemez
CREATE TRIGGER trg_Favoriler_KendiIlani
ON Favoriler
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN Ilanlar il ON il.IlanID = i.IlanID
               WHERE il.KullaniciID = i.KullaniciID)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Kullanıcı kendi ilanını favorilere ekleyemez.', 1;
    END
END;
GO

-- İçinde ilan olan kategori silinemez
CREATE TRIGGER trg_Kategoriler_Silme
ON Kategoriler
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM deleted d JOIN Ilanlar il ON il.KategoriID = d.KategoriID)
        THROW 50002, N'Bu kategoride ilan olduğu için silinemez.', 1;

    DELETE FROM Kategoriler WHERE KategoriID IN (SELECT KategoriID FROM deleted);
END;
GO

-- İlan "Satıldı" olunca favorilerden silinir
CREATE TRIGGER trg_Ilanlar_Satildi
ON Ilanlar
AFTER UPDATE
AS
BEGIN
    DELETE FROM Favoriler
    WHERE IlanID IN (SELECT IlanID FROM inserted WHERE Durum = N'Satıldı');
END;
GO

/* ===================== VIEW'LAR ===================== */

CREATE VIEW vw_Kullanicilar
AS
SELECT KullaniciID, Ad, Soyad, Ad + N' ' + Soyad AS AdSoyad,
       Eposta, Telefon, Sehir, KayitTarihi
FROM Kullanicilar;
GO

CREATE VIEW vw_Kategoriler
AS
SELECT KategoriID, KategoriAdi, Aciklama
FROM Kategoriler;
GO

CREATE VIEW vw_Ilanlar
AS
SELECT il.IlanID, il.Baslik, il.Aciklama, il.Fiyat, il.Sehir, il.Durum, il.IlanTarihi,
       il.KullaniciID, k.Ad + N' ' + k.Soyad AS IlanSahibi,
       il.KategoriID, kt.KategoriAdi
FROM Ilanlar il
JOIN Kullanicilar k ON k.KullaniciID = il.KullaniciID
JOIN Kategoriler kt ON kt.KategoriID = il.KategoriID;
GO

CREATE VIEW vw_Favoriler
AS
SELECT f.FavoriID, f.KullaniciID, k.Ad + N' ' + k.Soyad AS Kullanici,
       f.IlanID, il.Baslik AS Ilan, il.Fiyat, f.EklenmeTarihi
FROM Favoriler f
JOIN Kullanicilar k ON k.KullaniciID = f.KullaniciID
JOIN Ilanlar il ON il.IlanID = f.IlanID;
GO

-- Özel sorgular
CREATE VIEW vw_EnPahaliIlanlar
AS
SELECT TOP 10 il.Baslik, kt.KategoriAdi, il.Fiyat, k.Ad + N' ' + k.Soyad AS IlanSahibi
FROM Ilanlar il
JOIN Kategoriler kt ON kt.KategoriID = il.KategoriID
JOIN Kullanicilar k ON k.KullaniciID = il.KullaniciID
WHERE il.Durum = N'Aktif'
ORDER BY il.Fiyat DESC;
GO

CREATE VIEW vw_EnCokIlanVerenler
AS
SELECT k.Ad + N' ' + k.Soyad AS Kullanici, COUNT(il.IlanID) AS IlanSayisi
FROM Kullanicilar k
JOIN Ilanlar il ON il.KullaniciID = k.KullaniciID
GROUP BY k.Ad, k.Soyad;
GO

CREATE VIEW vw_EnCokSatanlar
AS
SELECT k.Ad + N' ' + k.Soyad AS Kullanici,
       COUNT(il.IlanID) AS SatilanUrun,
       SUM(il.Fiyat) AS ToplamTutar
FROM Kullanicilar k
JOIN Ilanlar il ON il.KullaniciID = k.KullaniciID
WHERE il.Durum = N'Satıldı'
GROUP BY k.Ad, k.Soyad;
GO

CREATE VIEW vw_KategoriIstatistikleri
AS
SELECT kt.KategoriAdi,
       COUNT(il.IlanID) AS IlanSayisi,
       ISNULL(MIN(il.Fiyat), 0) AS EnDusukFiyat,
       ISNULL(MAX(il.Fiyat), 0) AS EnYuksekFiyat,
       ISNULL(AVG(il.Fiyat), 0) AS OrtalamaFiyat
FROM Kategoriler kt
LEFT JOIN Ilanlar il ON il.KategoriID = kt.KategoriID
GROUP BY kt.KategoriAdi;
GO

CREATE VIEW vw_EnCokFavorilenenler
AS
SELECT il.Baslik, il.Fiyat, COUNT(f.FavoriID) AS FavoriSayisi
FROM Ilanlar il
JOIN Favoriler f ON f.IlanID = il.IlanID
GROUP BY il.Baslik, il.Fiyat;
GO

-- Ana menüdeki özet bilgiler
CREATE VIEW vw_Ozet
AS
SELECT (SELECT COUNT(*) FROM Ilanlar) AS ToplamIlan,
       (SELECT COUNT(*) FROM Ilanlar WHERE Durum = N'Aktif') AS AktifIlan,
       (SELECT COUNT(*) FROM Kullanicilar) AS ToplamKullanici,
       (SELECT COUNT(*) FROM Kategoriler) AS ToplamKategori;
GO

/* ============ STORED PROCEDURE'LER: KULLANICILAR ============ */

CREATE PROCEDURE sp_Kullanici_Ekle
    @Ad NVARCHAR(50), @Soyad NVARCHAR(50), @Eposta NVARCHAR(100),
    @Telefon NVARCHAR(20), @Sehir NVARCHAR(50)
AS
BEGIN
    INSERT INTO Kullanicilar (Ad, Soyad, Eposta, Telefon, Sehir)
    VALUES (@Ad, @Soyad, @Eposta, @Telefon, @Sehir);
END;
GO

CREATE PROCEDURE sp_Kullanici_Listele
AS
BEGIN
    SELECT * FROM vw_Kullanicilar ORDER BY KullaniciID;
END;
GO

CREATE PROCEDURE sp_Kullanici_Guncelle
    @KullaniciID INT, @Ad NVARCHAR(50), @Soyad NVARCHAR(50), @Eposta NVARCHAR(100),
    @Telefon NVARCHAR(20), @Sehir NVARCHAR(50)
AS
BEGIN
    UPDATE Kullanicilar
    SET Ad = @Ad, Soyad = @Soyad, Eposta = @Eposta, Telefon = @Telefon, Sehir = @Sehir
    WHERE KullaniciID = @KullaniciID;
END;
GO

-- Önce kullanıcının favorilerini ve ilanlarını, sonra kullanıcıyı siler
CREATE PROCEDURE sp_Kullanici_Sil
    @KullaniciID INT
AS
BEGIN
    BEGIN TRANSACTION;
        DELETE FROM Favoriler WHERE KullaniciID = @KullaniciID;
        DELETE FROM Ilanlar WHERE KullaniciID = @KullaniciID;
        DELETE FROM Kullanicilar WHERE KullaniciID = @KullaniciID;
    COMMIT TRANSACTION;
END;
GO

/* ============ STORED PROCEDURE'LER: KATEGORİLER ============ */

CREATE PROCEDURE sp_Kategori_Ekle
    @KategoriAdi NVARCHAR(50), @Aciklama NVARCHAR(200)
AS
BEGIN
    INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES (@KategoriAdi, @Aciklama);
END;
GO

CREATE PROCEDURE sp_Kategori_Listele
AS
BEGIN
    SELECT * FROM vw_Kategoriler ORDER BY KategoriAdi;
END;
GO

CREATE PROCEDURE sp_Kategori_Guncelle
    @KategoriID INT, @KategoriAdi NVARCHAR(50), @Aciklama NVARCHAR(200)
AS
BEGIN
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi, Aciklama = @Aciklama
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE PROCEDURE sp_Kategori_Sil
    @KategoriID INT
AS
BEGIN
    DELETE FROM Kategoriler WHERE KategoriID = @KategoriID;
END;
GO

/* ============ STORED PROCEDURE'LER: İLANLAR ============ */

CREATE PROCEDURE sp_Ilan_Ekle
    @Baslik NVARCHAR(150), @Aciklama NVARCHAR(1000), @Fiyat DECIMAL(18,2),
    @Sehir NVARCHAR(50), @Durum NVARCHAR(20), @KullaniciID INT, @KategoriID INT
AS
BEGIN
    INSERT INTO Ilanlar (Baslik, Aciklama, Fiyat, Sehir, Durum, KullaniciID, KategoriID)
    VALUES (@Baslik, @Aciklama, @Fiyat, @Sehir, @Durum, @KullaniciID, @KategoriID);
END;
GO

CREATE PROCEDURE sp_Ilan_Listele
AS
BEGIN
    SELECT * FROM vw_Ilanlar ORDER BY IlanTarihi DESC;
END;
GO

CREATE PROCEDURE sp_Ilan_Guncelle
    @IlanID INT, @Baslik NVARCHAR(150), @Aciklama NVARCHAR(1000), @Fiyat DECIMAL(18,2),
    @Sehir NVARCHAR(50), @Durum NVARCHAR(20), @KullaniciID INT, @KategoriID INT
AS
BEGIN
    UPDATE Ilanlar
    SET Baslik = @Baslik, Aciklama = @Aciklama, Fiyat = @Fiyat, Sehir = @Sehir,
        Durum = @Durum, KullaniciID = @KullaniciID, KategoriID = @KategoriID
    WHERE IlanID = @IlanID;
END;
GO

-- Filtreli arama: boş bırakılan (NULL) filtreler dikkate alınmaz
CREATE PROCEDURE sp_Ilan_Ara
    @Kelime NVARCHAR(100) = NULL,
    @KategoriID INT = NULL,
    @MinFiyat DECIMAL(18,2) = NULL,
    @MaxFiyat DECIMAL(18,2) = NULL,
    @Durum NVARCHAR(20) = NULL
AS
BEGIN
    SELECT * FROM vw_Ilanlar
    WHERE (@Kelime IS NULL OR Baslik LIKE N'%' + @Kelime + N'%')
      AND (@KategoriID IS NULL OR KategoriID = @KategoriID)
      AND (@MinFiyat IS NULL OR Fiyat >= @MinFiyat)
      AND (@MaxFiyat IS NULL OR Fiyat <= @MaxFiyat)
      AND (@Durum IS NULL OR Durum = @Durum)
    ORDER BY IlanTarihi DESC;
END;
GO

-- İlanın favorileri ON DELETE CASCADE ile kendiliğinden silinir
CREATE PROCEDURE sp_Ilan_Sil
    @IlanID INT
AS
BEGIN
    DELETE FROM Ilanlar WHERE IlanID = @IlanID;
END;
GO

/* ============ STORED PROCEDURE'LER: FAVORİLER ============ */

CREATE PROCEDURE sp_Favori_Ekle
    @KullaniciID INT, @IlanID INT
AS
BEGIN
    INSERT INTO Favoriler (KullaniciID, IlanID) VALUES (@KullaniciID, @IlanID);
END;
GO

CREATE PROCEDURE sp_Favori_Listele
AS
BEGIN
    SELECT * FROM vw_Favoriler ORDER BY EklenmeTarihi DESC;
END;
GO

CREATE PROCEDURE sp_Favori_Guncelle
    @FavoriID INT, @KullaniciID INT, @IlanID INT
AS
BEGIN
    UPDATE Favoriler
    SET KullaniciID = @KullaniciID, IlanID = @IlanID
    WHERE FavoriID = @FavoriID;
END;
GO

CREATE PROCEDURE sp_Favori_Sil
    @FavoriID INT
AS
BEGIN
    DELETE FROM Favoriler WHERE FavoriID = @FavoriID;
END;
GO

/* ============ RAPOR PROCEDURE'LERİ ============ */

CREATE PROCEDURE sp_Rapor_Ozet
AS
BEGIN
    SELECT * FROM vw_Ozet;
END;
GO

CREATE PROCEDURE sp_Rapor_EnPahaliIlanlar
AS
BEGIN
    SELECT * FROM vw_EnPahaliIlanlar ORDER BY Fiyat DESC;
END;
GO

CREATE PROCEDURE sp_Rapor_EnCokIlanVerenler
AS
BEGIN
    SELECT * FROM vw_EnCokIlanVerenler ORDER BY IlanSayisi DESC;
END;
GO

CREATE PROCEDURE sp_Rapor_EnCokSatanlar
AS
BEGIN
    SELECT * FROM vw_EnCokSatanlar ORDER BY SatilanUrun DESC;
END;
GO

CREATE PROCEDURE sp_Rapor_KategoriIstatistikleri
AS
BEGIN
    SELECT * FROM vw_KategoriIstatistikleri ORDER BY IlanSayisi DESC;
END;
GO

CREATE PROCEDURE sp_Rapor_EnCokFavorilenenler
AS
BEGIN
    SELECT * FROM vw_EnCokFavorilenenler ORDER BY FavoriSayisi DESC;
END;
GO

/* ===================== ÖRNEK VERİLER ===================== */

INSERT INTO Kullanicilar (Ad, Soyad, Eposta, Telefon, Sehir) VALUES
(N'Ahmet',  N'Yılmaz', N'ahmet@mail.com',  N'0532 111 22 33', N'İstanbul'),
(N'Ayşe',   N'Kaya',   N'ayse@mail.com',   N'0533 222 33 44', N'Ankara'),
(N'Mehmet', N'Demir',  N'mehmet@mail.com', N'0534 333 44 55', N'İzmir'),
(N'Zeynep', N'Çelik',  N'zeynep@mail.com', N'0535 444 55 66', N'Bursa'),
(N'Emre',   N'Arslan', N'emre@mail.com',   N'0536 555 66 77', N'Antalya'),
(N'Elif',   N'Öztürk', N'elif@mail.com',   N'0537 666 77 88', N'Konya');
GO

INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Emlak',      N'Satılık ve kiralık konut, arsa'),
(N'Vasıta',     N'Otomobil, motosiklet'),
(N'Elektronik', N'Telefon, bilgisayar, televizyon'),
(N'Ev & Bahçe', N'Mobilya, beyaz eşya'),
(N'Spor',       N'Bisiklet, fitness, kamp'),
(N'Hizmetler',  N'Nakliye, tadilat, özel ders');
GO

INSERT INTO Ilanlar (Baslik, Aciklama, Fiyat, Sehir, Durum, KullaniciID, KategoriID) VALUES
(N'Kadıköy 3+1 Satılık Daire',       N'Deniz manzaralı, 140 m2',        12500000, N'İstanbul', N'Aktif',   1, 1),
(N'Çankaya Kiralık 2+1 Daire',       N'Metroya yakın, eşyalı',             28000, N'Ankara',   N'Aktif',   2, 1),
(N'Bornova Satılık Arsa',            N'520 m2, konut imarlı',            4750000, N'İzmir',    N'Aktif',   3, 1),
(N'2019 Volkswagen Passat',          N'85.000 km, hatasız',              1650000, N'Bursa',    N'Aktif',   4, 2),
(N'2016 Renault Clio',               N'132.000 km, az yakan',             645000, N'Konya',    N'Satıldı', 6, 2),
(N'Honda PCX 125 Motosiklet',        N'2022 model, 9.000 km',             135000, N'Antalya',  N'Aktif',   5, 2),
(N'iPhone 15 Pro 256 GB',            N'Garantili, kutulu',                 58000, N'İstanbul', N'Aktif',   1, 3),
(N'MacBook Air M2',                  N'Az kullanılmış, faturalı',          41000, N'Ankara',   N'Aktif',   2, 3),
(N'Samsung 65 inç Televizyon',       N'4K, sorunsuz',                      27500, N'İzmir',    N'Satıldı', 3, 3),
(N'PlayStation 5',                   N'2 kol ve 3 oyun ile',               21000, N'Antalya',  N'Aktif',   5, 3),
(N'L Koltuk Takımı',                 N'Yataklı, temiz',                    18500, N'Bursa',    N'Aktif',   4, 4),
(N'Bosch Buzdolabı',                 N'A++, 2021 model',                   16000, N'Antalya',  N'Satıldı', 5, 4),
(N'Dağ Bisikleti 29 Jant',           N'Hidrolik fren, 24 vites',           15500, N'Konya',    N'Aktif',   6, 5),
(N'Evden Eve Nakliyat',              N'Sigortalı taşıma',                   6000, N'İstanbul', N'Aktif',   1, 6),
(N'Matematik Özel Ders',             N'Üniversite hazırlık',                 800, N'Ankara',   N'Aktif',   2, 6);
GO

INSERT INTO Favoriler (KullaniciID, IlanID) VALUES
(2, 1), (3, 1), (4, 1),
(1, 3), (5, 4), (6, 4),
(3, 7), (4, 7), (5, 7), (6, 7),
(1, 8), (3, 10), (2, 13);
GO

PRINT N'IlanPazariDB başarıyla oluşturuldu.';
GO
