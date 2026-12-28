using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace RenkHafizasi;

public class Kullanici
{
    public int Id { get; }
    public string Ad { get; }

    public Kullanici(int id, string ad)
    {
        Id = id;
        Ad = ad;
    }
}

public class SkorKaydi
{
    public string Tarih { get; set; }
    public int Seviye { get; set; }
    public int Tur { get; set; }
    public int Puan { get; set; }
}

public static class Veritabani
{
    private static string baglantiCumlesi;
    public static string DosyaYolu { get; private set; }

    public static void Baslat(string dosyaYolu = null)
    {
        // Windows'ta kullanıcının kendi yazılabilir AppData klasörü.
        DosyaYolu = dosyaYolu ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RenkHafizasi", "renkhafizasi.db");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(DosyaYolu)));

        baglantiCumlesi = new SqliteConnectionStringBuilder
        {
            DataSource = DosyaYolu,
            ForeignKeys = true
        }.ToString();

        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = @"
            CREATE TABLE IF NOT EXISTS Kullanicilar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT NOT NULL COLLATE NOCASE UNIQUE,
                Tuz BLOB NOT NULL,
                ParolaOzeti BLOB NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Skorlar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciId INTEGER NOT NULL,
                Seviye INTEGER NOT NULL CHECK (Seviye IN (1, 2)),
                Tur INTEGER NOT NULL CHECK (Tur >= 0),
                Puan INTEGER NOT NULL CHECK (Puan >= 0),
                Tarih TEXT NOT NULL,
                FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
            );";
        komut.ExecuteNonQuery();
    }

    private static SqliteConnection BaglantiAc()
    {
        var baglanti = new SqliteConnection(baglantiCumlesi);
        baglanti.Open();
        return baglanti;
    }

    // Parolayı düz metin olarak saklamak yerine tuzlu PBKDF2 özeti alıyoruz.
    private static byte[] ParolaOzetle(string parola, byte[] tuz)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            parola, tuz, 600000, HashAlgorithmName.SHA256, 32);
    }

    public static bool KayitOl(string ad, string parola)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        byte[] ozet = ParolaOzetle(parola, tuz);

        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = @"INSERT INTO Kullanicilar (KullaniciAdi, Tuz, ParolaOzeti)
                              VALUES ($ad, $tuz, $ozet)
                              ON CONFLICT(KullaniciAdi) DO NOTHING";
        komut.Parameters.AddWithValue("$ad", ad.Trim());
        komut.Parameters.AddWithValue("$tuz", tuz);
        komut.Parameters.AddWithValue("$ozet", ozet);
        return komut.ExecuteNonQuery() == 1;
    }

    public static Kullanici GirisYap(string ad, string parola)
    {
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = @"SELECT Id, KullaniciAdi, Tuz, ParolaOzeti
                              FROM Kullanicilar WHERE KullaniciAdi = $ad";
        komut.Parameters.AddWithValue("$ad", ad.Trim());
        using var okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read()) return null;

        byte[] tuz = (byte[])okuyucu["Tuz"];
        byte[] kayitliOzet = (byte[])okuyucu["ParolaOzeti"];
        if (!CryptographicOperations.FixedTimeEquals(kayitliOzet, ParolaOzetle(parola, tuz)))
            return null;

        return new Kullanici(okuyucu.GetInt32(0), okuyucu.GetString(1));
    }

    public static void SkorKaydet(int kullaniciId, int seviye, int tur, int puan)
    {
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = @"INSERT INTO Skorlar (KullaniciId, Seviye, Tur, Puan, Tarih)
                              VALUES ($id, $seviye, $tur, $puan, $tarih)";
        komut.Parameters.AddWithValue("$id", kullaniciId);
        komut.Parameters.AddWithValue("$seviye", seviye);
        komut.Parameters.AddWithValue("$tur", tur);
        komut.Parameters.AddWithValue("$puan", puan);
        komut.Parameters.AddWithValue("$tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        komut.ExecuteNonQuery();
    }

    public static int RekorGetir(int kullaniciId, int seviye)
    {
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = @"SELECT COALESCE(MAX(Puan), 0) FROM Skorlar
                              WHERE KullaniciId = $id AND Seviye = $seviye";
        komut.Parameters.AddWithValue("$id", kullaniciId);
        komut.Parameters.AddWithValue("$seviye", seviye);
        return Convert.ToInt32(komut.ExecuteScalar());
    }

    public static List<SkorKaydi> SkorlariGetir(int kullaniciId)
    {
        var liste = new List<SkorKaydi>();
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = @"SELECT Tarih, Seviye, Tur, Puan FROM Skorlar
                              WHERE KullaniciId = $id ORDER BY Id";
        komut.Parameters.AddWithValue("$id", kullaniciId);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            liste.Add(new SkorKaydi
            {
                Tarih = okuyucu.GetString(0),
                Seviye = okuyucu.GetInt32(1),
                Tur = okuyucu.GetInt32(2),
                Puan = okuyucu.GetInt32(3)
            });
        }
        return liste;
    }
}
