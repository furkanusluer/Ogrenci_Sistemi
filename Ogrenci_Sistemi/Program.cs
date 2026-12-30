using System;

namespace Ogrenci_Sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("****** ÖĞRENCİ SİSTEMİ ******\n");

            int dogruSifre = 1234;
            int sifre;
            int sayac = 0;

            do
            {
                Console.Write("Şifre: ");
                sifre = Convert.ToInt32(Console.ReadLine());

                if (sifre == dogruSifre)
                {
                    break;
                }

                sayac++;
                Console.WriteLine($"Yanlış şifre! {sayac}/3");
            }
            while (sayac < 3);

            if (sayac == 3)
            {
                Console.WriteLine("Hesap bloke edilmiştir.");
                return;
            }

            
            int secim = 0;

            while (secim != 3)
            {
                Console.WriteLine("\n*** MENÜ ***");
                Console.WriteLine("1 - Not Ortalaması");
                Console.WriteLine("2 - İki Sayı Arası Toplam");
                Console.WriteLine("3 - Çıkış");
                Console.Write("İşlem seçiniz: ");
                secim = Convert.ToInt32(Console.ReadLine());

                switch (secim)
                {
                    case 1:
                        {
                            int adet = 0;
                            int notToplam = 0;
                            int enYuksek = 0;

                            while (adet < 5)
                            {
                                Console.Write("Not girin: ");
                                int notu = Convert.ToInt32(Console.ReadLine());

                                if (notu < 0 || notu > 100)
                                {
                                    Console.WriteLine("Geçersiz not!");
                                    continue; 
                                }

                                if (notu > enYuksek)
                                {
                                    enYuksek = notu;
                                }

                                notToplam += notu;
                                adet++;
                            }

                            double ort = notToplam / 5.0;
                            Console.WriteLine("Not ortalaması: " + ort);
                            Console.WriteLine("En yüksek not: " + enYuksek);

                            if (ort < 45)
                                Console.WriteLine("Zayıf");
                            else if (ort < 55)
                                Console.WriteLine("Geçer");
                            else if (ort < 70)
                                Console.WriteLine("Orta");
                            else if (ort < 85)
                                Console.WriteLine("İyi");
                            else
                                Console.WriteLine("Pekiyi");

                            break;
                        }

                    case 2:
                        {
                            Console.Write("Birinci sayı: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.Write("İkinci sayı: ");
                            int b = Convert.ToInt32(Console.ReadLine());

                            if (a > b)
                            {
                                int x = a;
                                a = b;
                                b = x;
                            }

                            int toplam = 0;
                            while (a <= b)
                            {
                                toplam += a;
                                a++;
                            }

                            Console.WriteLine("Sayıların toplamı: " + toplam);
                            break;
                        }

                    case 3:
                        Console.WriteLine("Görüşürüz!");
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
        }
    }
}