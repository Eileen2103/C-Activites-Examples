using System;
using System.Collections;

class Program
{
    static void Main()
    {
        //  Davetli listesi oluştur
        ArrayList davetliler = new ArrayList();
        davetliler.Add("Ali");
        davetliler.Add("Mehmet");
        davetliler.Add("Zeynep");
        davetliler.Add("Ayşe");
        davetliler.Add("Emre");

        // Kullanıcıdan isim al
        Console.Write("Lütfen isminizi giriniz: ");
        string girilenIsim = Console.ReadLine();

        //  İsim listede mi kontrol et
        int index = davetliler.IndexOf(girilenIsim);  //isim listede yoksa bir index değeri olmadığı için -1 döner

        if (index != -1)
        {
            // İsim listede var demektir

            // Listeyi alfabetik sırala
            davetliler.Sort();

            // BinarySearch ile yeni indeksini bul
            int yeniIndex = davetliler.BinarySearch(girilenIsim);

            Console.WriteLine("Giriş yapabilirsiniz, hoş geldiniz.");
            Console.WriteLine("Sıralı listedeki indeksiniz: " + yeniIndex);
        }
        else
        {
            // İsim listede yoksa

            Console.WriteLine("İsminiz listede yok, şu an listeye eklendiniz.");

            // İsmi listenin sonuna ekle
            davetliler.Add(girilenIsim);

            // Güncel listeyi yazdır
            Console.WriteLine("Güncellenmiş Davetli Listesi:");
            foreach (string isim in davetliler)
            {
                Console.WriteLine(isim);
            }
        }
    }
}
