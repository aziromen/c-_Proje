using System;
using System.Collections.Generic;
using System.Linq;

namespace AracKiralama
{
    class Arac
    {
        public string Plaka { get; }
        public string Model { get; }
        public decimal GunlukUcret { get; }
        public Kiralama? AktifKiralama { get; set; }
        public bool Musait => AktifKiralama == null;

        public Arac(string plaka, string model, decimal gunlukUcret)
        {
            Plaka = plaka;
            Model = model;
            GunlukUcret = gunlukUcret;
        }

        public override string ToString() =>
            $"{Plaka,-12} {Model,-18} {GunlukUcret,8:N2} TL/gün  {(Musait ? "Müsait" : "Kirada")}";
    }

    class Kiralama
    {
        public string Musteri { get; }
        public int Gun { get; }
        public DateTime Baslangic { get; } = DateTime.Today;
        public DateTime PlanlananIade => Baslangic.AddDays(Gun);

        public Kiralama(string musteri, int gun)
        {
            Musteri = musteri;
            Gun = gun;
        }

        // Geç iadede fazladan her gün için de günlük ücret alınır.
        public decimal UcretHesapla(decimal gunlukUcret, DateTime iade)
        {
            int gecikme = Math.Max(0, (iade - PlanlananIade).Days);
            return (Gun + gecikme) * gunlukUcret;
        }
    }

    class Program
    {
        static readonly List<Arac> araclar = new()
        {
            new Arac("16 ABC 123", "Fiat Egea", 1500m),
            new Arac("16 DEF 456", "Renault Clio", 1700m),
            new Arac("34 GHI 789", "Toyota Corolla", 2200m)
        };

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n=== ARAÇ KİRALAMA ===");
                Console.WriteLine("1) Araçları listele\n2) Araç ekle\n3) Araç kirala\n4) Araç iade al\n0) Çıkış");

                switch (Oku("Seçim: "))
                {
                    case "1": Listele(); break;
                    case "2": Ekle(); break;
                    case "3": Kirala(); break;
                    case "4": IadeAl(); break;
                    case "0": return;
                    default: Console.WriteLine("Geçersiz seçim."); break;
                }
            }
        }

        static string Oku(string mesaj)
        {
            Console.Write(mesaj);
            string? girdi = Console.ReadLine();
            if (girdi == null) Environment.Exit(0);
            return girdi.Trim();
        }

        static int SayiOku(string mesaj)
        {
            int sayi;
            while (!int.TryParse(Oku(mesaj), out sayi) || sayi <= 0 || sayi > 100000)
                Console.WriteLine("Lütfen 1 ile 100000 arasında bir tam sayı girin.");
            return sayi;
        }

        static Arac? AracBul()
        {
            string plaka = Oku("Plaka: ");
            Arac? arac = araclar.FirstOrDefault(a =>
                a.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase));
            if (arac == null) Console.WriteLine("Araç bulunamadı.");
            return arac;
        }

        static void Listele()
        {
            foreach (Arac a in araclar)
            {
                Console.WriteLine(a);
                if (a.AktifKiralama is Kiralama k)
                    Console.WriteLine($"   -> {k.Musteri}, iade tarihi: {k.PlanlananIade:dd.MM.yyyy}");
            }
        }

        static void Ekle()
        {
            string plaka = Oku("Plaka: ").ToUpperInvariant();
            if (plaka == "" || araclar.Any(a => a.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Plaka boş olamaz ve tekrar edemez.");
                return;
            }
            string model = Oku("Model: ");
            int ucret = SayiOku("Günlük ücret (TL): ");
            araclar.Add(new Arac(plaka, model, ucret));
            Console.WriteLine("Araç eklendi.");
        }

        static void Kirala()
        {
            Arac? arac = AracBul();
            if (arac == null) return;
            if (!arac.Musait)
            {
                Console.WriteLine("Bu araç zaten kirada.");
                return;
            }
            string musteri = Oku("Müşteri adı: ");
            if (musteri == "")
            {
                Console.WriteLine("Müşteri adı boş olamaz.");
                return;
            }
            int gun = SayiOku("Kaç gün: ");
            arac.AktifKiralama = new Kiralama(musteri, gun);
            Console.WriteLine($"Kiralandı. Tahmini tutar: {gun * arac.GunlukUcret:N2} TL");
        }

        static void IadeAl()
        {
            Arac? arac = AracBul();
            if (arac == null) return;
            if (arac.AktifKiralama is not Kiralama k)
            {
                Console.WriteLine("Bu araç kirada değil.");
                return;
            }
            decimal tutar = k.UcretHesapla(arac.GunlukUcret, DateTime.Today);
            arac.AktifKiralama = null;
            Console.WriteLine($"İade alındı. {k.Musteri} için toplam: {tutar:N2} TL");
        }
    }
}


