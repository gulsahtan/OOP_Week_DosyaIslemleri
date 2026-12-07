
using System;
using System.IO;
using System.Text;

namespace OOP_Week_DosyaIslemleri
{
    internal class Program
    {
        // Ana klasör yolunun belirlenmesi
        static readonly string AnaKlasor = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments),
            "NesneTabanliProgramlama");

        // Dosya yolunun belirlenmesi
        static readonly string DosyaYolu =
            Path.Combine(AnaKlasor, "Notlar.txt");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Directory.CreateDirectory(AnaKlasor);

            while (true)
            {
                Console.WriteLine("\n=== DOSYA İŞLEMLERİ ===");

                Console.WriteLine("1 - Path ve dosya yolları");
                Console.WriteLine("2 - Klasör oluşturma");
                Console.WriteLine("3 - Dosya oluşturma");
                Console.WriteLine("4 - Dosyaya yazma, ekleme ve okuma");
                Console.WriteLine("5 - Dosyada satır arama");
                Console.WriteLine("6 - StreamWriter ve StreamReader");
                Console.WriteLine("7 - FileInfo");
                Console.WriteLine("8 - Dosya kopyalama, taşıma ve yeniden adlandırma");
                Console.WriteLine("9 - DirectoryInfo");
                Console.WriteLine("10 - Dosya ve klasör listeleme");
                Console.WriteLine("11 - Klasör taşıma");
                Console.WriteLine("12 - Dosya silme");
                Console.WriteLine("13 - Klasör silme");
                Console.WriteLine("0 - Çıkış");

                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            PathOrnegi();
                            break;

                        case "2":
                            KlasorOlusturma();
                            break;

                        case "3":
                            DosyaOlusturma();
                            break;

                        case "4":
                            DosyayaYazmaOkuma();
                            break;

                        case "5":
                            SatirArama();
                            break;

                        case "6":
                            StreamOrnegi();
                            break;

                        case "7":
                            FileInfoOrnegi();
                            break;

                        case "8":
                            KopyalaTasiYenidenAdlandir();
                            break;

                        case "9":
                            DirectoryInfoOrnegi();
                            break;

                        case "10":
                            DosyaVeKlasorListeleme();
                            break;

                        case "11":
                            KlasorTasi();
                            break;

                        case "12":
                            DosyaSil();
                            break;

                        case "13":
                            KlasorSil();
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Geçersiz seçim.");
                            break;
                    }
                }
                catch (IOException ex)
                {
                    Console.WriteLine(
                        "Dosya sistemi hatası: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine(
                        "Erişim yetkisi hatası: " + ex.Message);
                }
            }
        }


        // ==================================================
        // 1. PATH SINIFI - DOSYA YOLLARI
        // ==================================================

        static void PathOrnegi()
        {
            // Normal string kullanımı
            string dosyaYolu1 = "C:\\KlasorAdim\\dosyam.txt";

            // Verbatim string kullanımı
            string dosyaYolu2 = @"C:\KlasorAdim\dosyam.txt";

            Console.WriteLine(dosyaYolu1);
            Console.WriteLine(dosyaYolu2);

            // Path.Combine ile yolları birleştirme
            string tamYol = Path.Combine(AnaKlasor, "Notlar.txt");

            Console.WriteLine("Birleştirilmiş yol: " + tamYol);

            // Dosya adını alma
            Console.WriteLine("Dosya adı: " +
                Path.GetFileName(tamYol));

            // Dosya uzantısını alma
            Console.WriteLine("Uzantı: " +
                Path.GetExtension(tamYol));

            // Uzantı olmadan dosya adını alma
            Console.WriteLine("Uzantısız ad: " +
                Path.GetFileNameWithoutExtension(tamYol));

            // Dosyanın bulunduğu klasörü alma
            Console.WriteLine("Klasör: " +
                Path.GetDirectoryName(tamYol));
        }


        // ==================================================
        // 2. DIRECTORY - KLASÖR OLUŞTURMA
        // ==================================================

        static void KlasorOlusturma()
        {
            string klasor = Path.Combine(
                AnaKlasor, "BelgelerKlasorum");

            // Klasörün varlığını kontrol etme
            if (!Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);

                Console.WriteLine(
                    "Klasör oluşturuldu: " + klasor);
            }
            else
            {
                Console.WriteLine(
                    "Klasör zaten var: " + klasor);
            }
        }


        // ==================================================
        // 3. FILE.CREATE - DOSYA OLUŞTURMA
        // ==================================================

        static void DosyaOlusturma()
        {
            // Dosya daha önce oluşturulmuş mu?
            if (File.Exists(DosyaYolu))
            {
                Console.WriteLine(
                    "Dosya zaten var; üzerine yazılmadı.");

                return;
            }

            // FileStream ile dosya oluşturma
            using (FileStream dosya = File.Create(DosyaYolu))
            {
                Console.WriteLine(
                    "Dosya oluşturuldu: " + DosyaYolu);
            }

            // using bloğu sonunda dosya otomatik kapatılır.
        }


        // ==================================================
        // 4. FILE - DOSYAYA YAZMA, EKLEME VE OKUMA
        // ==================================================

        static void DosyayaYazmaOkuma()
        {
            // WriteAllText:
            // Dosya yoksa oluşturur.
            // Dosya varsa eski içeriği silerek yeniden yazar.

            File.WriteAllText(
                DosyaYolu,
                "Gülşah - 65",
                Encoding.UTF8);


            // AppendAllText:
            // Mevcut içeriği silmeden sonuna ekleme yapar.

            File.AppendAllText(
                DosyaYolu,
                Environment.NewLine + "Ayşe - 90",
                Encoding.UTF8);

            File.AppendAllText(
                DosyaYolu,
                Environment.NewLine + "Ahmet - 70",
                Encoding.UTF8);


            // ReadAllText:
            // Dosyanın tamamını string olarak okur.

            string icerik = File.ReadAllText(
                DosyaYolu, Encoding.UTF8);

            Console.WriteLine("Dosya içeriği:\n" + icerik);
        }


        // ==================================================
        // 5. FILE.READALLLINES - SATIR SATIR OKUMA VE ARAMA
        // ==================================================

        static void SatirArama()
        {
            if (!File.Exists(DosyaYolu))
            {
                Console.WriteLine(
                    "Önce 4. seçeneği çalıştırarak Notlar.txt oluşturun.");

                return;
            }

            // Dosyadaki her satır dizinin bir elemanı olur.
            string[] satirlar = File.ReadAllLines(
                DosyaYolu, Encoding.UTF8);

            foreach (string satir in satirlar)
            {
                // Ayşe ile başlayan satırı bulma
                if (satir.StartsWith("Ayşe"))
                {
                    Console.WriteLine(
                        "Ayşe'nin kaydı: " + satir);
                }
            }
        }


        // ==================================================
        // 6. STREAMWRITER VE STREAMREADER
        // ==================================================

        static void StreamOrnegi()
        {
            string yol = Path.Combine(
                AnaKlasor, "StreamNotlari.txt");


            // STREAMWRITER - DOSYAYA YAZMA
            //
            // false: Eski içeriğin üzerine yazar.
            // true : Mevcut içeriğin sonuna ekler.

            using (StreamWriter yazici =
                new StreamWriter(yol, false, Encoding.UTF8))
            {
                yazici.WriteLine("Gülşah - 65");
                yazici.WriteLine("Ayşe - 90");
                yazici.WriteLine("Ahmet - 70");
            }


            // STREAMREADER - DOSYADAN SATIR SATIR OKUMA

            using (StreamReader okuyucu =
                new StreamReader(yol, Encoding.UTF8))
            {
                string satir;

                // Dosyanın sonuna ulaşılana kadar okuma
                while ((satir = okuyucu.ReadLine()) != null)
                {
                    Console.WriteLine(satir);
                }
            }

            Console.WriteLine(
                "ReadToEnd ile de tüm metin tek seferde okunabilir.");
        }


        // ==================================================
        // 7. FILEINFO SINIFI
        // ==================================================

        static void FileInfoOrnegi()
        {
            // FileInfo sınıfından nesne oluşturma
            FileInfo bilgi = new FileInfo(DosyaYolu);

            if (!bilgi.Exists)
            {
                Console.WriteLine(
                    "Notlar.txt bulunamadı. Önce 4. seçeneği çalıştırın.");

                return;
            }

            // Dosyanın özelliklerine erişme
            Console.WriteLine(
                "Dosya adı: " + bilgi.Name);

            Console.WriteLine(
                "Tam yol: " + bilgi.FullName);

            Console.WriteLine(
                "Boyut (bayt): " + bilgi.Length);

            Console.WriteLine(
                "Oluşturulma zamanı: " + bilgi.CreationTime);

            Console.WriteLine(
                "Son değiştirilme: " + bilgi.LastWriteTime);
        }


        // ==================================================
        // 8. FILE.COPY - FILE.MOVE - YENİDEN ADLANDIRMA
        // ==================================================

        static void KopyalaTasiYenidenAdlandir()
        {
            if (!File.Exists(DosyaYolu))
            {
                Console.WriteLine(
                    "Önce 4. seçeneği çalıştırın.");

                return;
            }


            // DOSYA KOPYALAMA - FILE.COPY

            string yedek = Path.Combine(
                AnaKlasor, "NotlarYedek.txt");

            // true: Hedef dosya varsa üzerine yazar.
            File.Copy(DosyaYolu, yedek, true);

            Console.WriteLine("Kopyalandı: " + yedek);


            // DOSYA TAŞIMA - FILE.MOVE

            string arsiv = Path.Combine(
                AnaKlasor, "Arsiv");

            Directory.CreateDirectory(arsiv);

            string tasinan = Path.Combine(
                arsiv, "NotlarYedek.txt");

            // Hedefte aynı isimde örnek dosya varsa sil.
            if (File.Exists(tasinan))
            {
                File.Delete(tasinan);
            }

            File.Move(yedek, tasinan);

            Console.WriteLine("Taşındı: " + tasinan);


            // DOSYAYI YENİDEN ADLANDIRMA - FILE.MOVE

            string yeniAd = Path.Combine(
                arsiv, "EskiYedek.txt");

            if (File.Exists(yeniAd))
            {
                File.Delete(yeniAd);
            }

            File.Move(tasinan, yeniAd);

            Console.WriteLine(
                "Yeniden adlandırıldı: " + yeniAd);
        }


        // ==================================================
        // 9. DIRECTORYINFO SINIFI
        // ==================================================

        static void DirectoryInfoOrnegi()
        {
            // DirectoryInfo sınıfından nesne oluşturma
            DirectoryInfo bilgi =
                new DirectoryInfo(AnaKlasor);

            Console.WriteLine(
                "Klasör adı: " + bilgi.Name);

            Console.WriteLine(
                "Tam yol: " + bilgi.FullName);

            Console.WriteLine(
                "Oluşturulma zamanı: " + bilgi.CreationTime);

            Console.WriteLine(
                "Üst klasör: " +
                (bilgi.Parent == null
                    ? "Yok"
                    : bilgi.Parent.FullName));
        }


        // ==================================================
        // 10. DOSYA VE KLASÖRLERİ LİSTELEME
        // ==================================================

        static void DosyaVeKlasorListeleme()
        {
            // DIRECTORY.GETFILES
            // Yalnızca .txt uzantılı dosyaları listeleme

            Console.WriteLine(
                "Ana klasördeki .txt dosyaları:");

            string[] dosyalar =
                Directory.GetFiles(AnaKlasor, "*.txt");

            foreach (string dosya in dosyalar)
            {
                Console.WriteLine(
                    Path.GetFileName(dosya) + " => " + dosya);
            }


            // DIRECTORY.GETDIRECTORIES
            // Alt klasörleri listeleme

            Console.WriteLine(
                "Ana klasördeki alt klasörler:");

            string[] klasorler =
                Directory.GetDirectories(AnaKlasor);

            foreach (string klasor in klasorler)
            {
                Console.WriteLine(
                    Path.GetFileName(klasor) + " => " + klasor);
            }
        }


        // ==================================================
        // 11. DIRECTORY.MOVE - KLASÖR TAŞIMA
        // ==================================================

        static void KlasorTasi()
        {
            string kaynak = Path.Combine(
                AnaKlasor, "Arsiv");

            string hedef = Path.Combine(
                AnaKlasor, "Yedek");


            // Kaynak klasör var mı?
            if (!Directory.Exists(kaynak))
            {
                Console.WriteLine(
                    "Arsiv yok. Önce 8. seçeneği çalıştırın.");

                return;
            }


            // Hedef klasör daha önce oluşturulmuş mu?
            if (Directory.Exists(hedef))
            {
                Console.WriteLine(
                    "Yedek klasörü zaten var, taşıma yapılmadı.");

                return;
            }


            // Klasörü taşıma veya yeniden adlandırma
            Directory.Move(kaynak, hedef);

            Console.WriteLine(
                "Klasör taşındı/yeniden adlandırıldı: " + hedef);
        }


        // ==================================================
        // 12. FILE.DELETE - DOSYA SİLME
        // ==================================================

        static void DosyaSil()
        {
            string yol = Path.Combine(
                AnaKlasor, "StreamNotlari.txt");

            if (File.Exists(yol))
            {
                File.Delete(yol);

                Console.WriteLine(
                    "Örnek dosya silindi: " + yol);
            }
            else
            {
                Console.WriteLine(
                    "Dosya bulunamadı. Önce 6. seçeneği çalıştırın.");
            }
        }


        // ==================================================
        // 13. DIRECTORY.DELETE - KLASÖR SİLME
        // ==================================================

        static void KlasorSil()
        {
            string yol = Path.Combine(
                AnaKlasor, "Yedek");

            if (!Directory.Exists(yol))
            {
                Console.WriteLine(
                    "Yedek klasörü bulunamadı. Önce 11. seçeneği çalıştırın.");

                return;
            }

            Console.Write(
                "Yedek klasörü ve tüm içeriği silinsin mi? (EVET): ");

            if (Console.ReadLine() == "EVET")
            {
                // true: Klasörü tüm içeriğiyle birlikte siler.
                // false: Yalnızca boş klasörü siler.

                Directory.Delete(yol, true);

                Console.WriteLine(
                    "Klasör ve içeriği silindi.");
            }
            else
            {
                Console.WriteLine(
                    "Silme işlemi iptal edildi.");
            }
        }
    }
}
