using System;
using System.Collections.Generic;

namespace RenkHafizasi;

public enum TahminSonucu { YokSay, Yanlis, Dogru, TurTamam }

public class HafizaOyunu
{
    private readonly Random rastgele = new Random();
    private readonly List<int> renkler = new List<int>();
    private int tahminIndex;

    public IReadOnlyList<int> Renkler => renkler;
    public int Skor { get; private set; }
    public int Seviye { get; }
    public int Puan => Skor * (Seviye == 1 ? 10 : 20);
    public int Rekor { get; private set; }
    public int BaslangicUzunlugu => Seviye == 1 ? 1 : 3;
    public int GosterimSuresi => Seviye == 1
        ? Math.Max(230, 600 - Skor * 25)
        : Math.Max(150, 400 - Skor * 25);
    public int AraSuresi => Seviye == 1 ? 250 : 175;
    public bool Aktif { get; private set; }

    public HafizaOyunu(int seviye = 1, int rekor = 0)
    {
        if (seviye != 1 && seviye != 2)
            throw new ArgumentOutOfRangeException(nameof(seviye));
        Seviye = seviye;
        Rekor = rekor;
    }

    public void Baslat()
    {
        renkler.Clear();
        Skor = 0;
        Aktif = true;
        YeniTur();
    }

    public void YeniTur()
    {
        tahminIndex = 0;
        int[] onceki = renkler.ToArray();
        bool tekrar;
        do
        {
            // Her turda bir renk daha uzun, tamamen yeni bir sıra.
            renkler.Clear();
            for (int i = 0; i < Skor + BaslangicUzunlugu; i++)
                renkler.Add(rastgele.Next(4));

            // Önceki sıra yeni dizinin başında aynen tekrarlanmasın.
            tekrar = onceki.Length > 0 && onceki.Length < renkler.Count;
            for (int i = 0; i < onceki.Length && tekrar; i++)
                if (renkler[i] != onceki[i])
                    tekrar = false;
        } while (tekrar);
    }

    public TahminSonucu TahminEt(int renk)
    {
        if (!Aktif || tahminIndex >= renkler.Count)
            return TahminSonucu.YokSay;

        if (renk != renkler[tahminIndex])
        {
            Aktif = false;
            return TahminSonucu.Yanlis;
        }

        tahminIndex++;

        if (tahminIndex < renkler.Count)
            return TahminSonucu.Dogru;

        Skor++;
        Rekor = Math.Max(Rekor, Puan);
        return TahminSonucu.TurTamam;
    }
}
