using System;

class Program
{
    static void Main()
    {
        int[] dizi = new int[10];
        Random rnd = new Random();

        //Diziyi doldur
        for (int i = 0; i < dizi.Length; i++)
        {
            dizi[i] = rnd.Next(1, 6);
        }

        // Diziyi ekrana yazdır
        Console.Write("Oluşturulan Dizi: ");
        for (int i = 0; i < dizi.Length; i++)
        {
            Console.Write(dizi[i] + " ");
        }
        Console.WriteLine();

        // Tekrarları bulmak için değişkenler
        int maxTekrar = 1;          // En uzun tekrar
        int anlikTekrar = 1;        // Şu anki tekrar
        int tekrarSayisi = dizi[0];// Hangi sayı
        int baslangicIndex = 0;     // En uzun tekrarın başladığı index
        int geciciIndex = 0;        // O anki tekrarın başlangıcı

        // 4) Diziyi kontrol et
        for (int i = 1; i < dizi.Length; i++)
        {
            if (dizi[i] == dizi[i - 1])
            {
                anlikTekrar++;
            }
            else
            {
                anlikTekrar = 1;
                geciciIndex = i;
            }

            if (anlikTekrar > maxTekrar)
            {
                maxTekrar = anlikTekrar;
                tekrarSayisi = dizi[i];
                baslangicIndex = geciciIndex;
            }
        }

        // 5) Sonuçları yazdır
        Console.WriteLine("En uzun tekrar: " + maxTekrar);
        Console.WriteLine("Sayı: " + tekrarSayisi);
        Console.WriteLine("Başlangıç indeksi: " + baslangicIndex);
    }
}
