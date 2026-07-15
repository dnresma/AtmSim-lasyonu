using System;

string kullaniciAdi = "Esma Döner"; // İsim soyisim olarak girilmelidir.
string sifre = "1234"; // Şifre 4 karakterli olmalıdır.
double bakiye = 1500.00; // Başlangıç bakiyesi

Console.Write("Lütfen Kullanıcı Adınızı Giriniz: ");
string girilenKullaniciAdi = Console.ReadLine()!;

if (girilenKullaniciAdi == kullaniciAdi)
{
    int sifreHakki = 3;
    while (sifreHakki > 0)
    {
        Console.Write("Lütfen Şifrenizi Giriniz: ");
        string girilenSifre = Console.ReadLine()!;

        if (girilenSifre == sifre)
        {
            Console.WriteLine("Giriş başarılı!");
            sifreHakki = 0; // Şifre doğruysa hakkı sıfırlayıp döngüyü bitiriyoruz.

            bool devamEtsinMi = true;
            do
            {
                Console.WriteLine("\nLütfen yapmak istediğiniz işlemi seçiniz: ");
                Console.WriteLine("1. Bakiye Görüntüle");
                Console.WriteLine("2. Para Çek");
                Console.WriteLine("3. Para Yatır");
                Console.WriteLine("4. Çıkış");
                
                
                int secim = int.Parse(Console.ReadLine()!);

                switch (secim)
                {
                    case 1:
                        Console.WriteLine($"Bakiyeniz: {bakiye} TL");
                        break;

                    case 2:
                        Console.Write("Çekmek istediğiniz tutarı giriniz: ");
                        string cekmekIstenilenTutar = Console.ReadLine()!;
                        double cekilecekTutar = double.Parse(cekmekIstenilenTutar);

                        if (cekilecekTutar <= bakiye)
                        {
                            bakiye -= cekilecekTutar;
                            Console.WriteLine($"Kalan bakiyeniz: {bakiye} TL");
                        }
                        else
                        {
                            Console.WriteLine("Yetersiz bakiye!");
                        }
                        break;

                    case 3:
                        Console.Write("Yatırmak istediğiniz tutarı giriniz: ");
                        string yatirmakIstenilenTutar = Console.ReadLine()!;
                        double yatirilacakTutar = double.Parse(yatirmakIstenilenTutar);
                        
                        bakiye += yatirilacakTutar;
                        Console.WriteLine($"Yeni bakiyeniz: {bakiye} TL");
                        break;

                    case 4:
                        Console.WriteLine("Çıkış yapılıyor, iyi günler!");
                        devamEtsinMi = false;
                        break;

                    default:
                        Console.WriteLine("Hatalı seçim yaptınız, lütfen tekrar deneyiniz!");
                        break;
                }

            } while (devamEtsinMi);
        }
        else
        {
            sifreHakki--;

            if (sifreHakki > 0)
            {
                Console.WriteLine($"Hatalı şifre! Kalan hakkınız: {sifreHakki}");
                
            }
            else
            {
                Console.WriteLine("Şifre hakkınız kalmadı. Kartınız bloke edildi.");
            }
        }
    }
}
else
{
    Console.WriteLine("Hatalı kullanıcı adı!");
}