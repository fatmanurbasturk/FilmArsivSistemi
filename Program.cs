
using static System.Net.WebRequestMethods;

namespace FilmArsivSistemi
{
    class Program
    {
        static void Main(string[] args)
        {

            using var db = new UygulamaDbContext();

            // 🚀 İŞTE BURAYA EKLE: Program her açıldığında veritabanı ve tablolar yoksa otomatik oluşturulur.
            db.Database.EnsureCreated();

            while (true)
            {
                // Döngü kodların aynen devam ediyor...
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("🎬 --- FİLM ARŞİV SİSTEMİ --- 🎬");
                    Console.WriteLine("1. Film Ekle");
                    Console.WriteLine("2.  Filmleri Listele");
                    Console.WriteLine("3.  Filmi Güncelle");
                    Console.WriteLine("4. Film Sil");
                    Console.WriteLine("5. Çıkış");
                    Console.WriteLine("\n Lütfen bir işlem seçin(1-5)");

                    string secim = Console.ReadLine() ?? "";

                    switch (secim)
                    {
                        case "1":
                            Console.Clear();
                            Console.WriteLine("➕  YENİ FİLM EKLEME ");
                            Film yeniFilm = new Film();
                            Console.WriteLine("Film Adı:");
                            yeniFilm.Ad = Console.ReadLine() ?? " ";
                            Console.WriteLine("Film Türü:");
                            yeniFilm.Tur = Console.ReadLine() ?? " ";
                            Console.WriteLine("Film Yönetmeni:");
                            yeniFilm.Yonetmen = Console.ReadLine() ?? " ";
                            Console.WriteLine("Yayın yılı: ");
                            int.TryParse(Console.ReadLine(), out int yil);
                            yeniFilm.YayinYili = yil;

                            Console.WriteLine("Puanı: ");
                            double.TryParse(Console.ReadLine(), out double puan);
                            yeniFilm.Puan = puan;

                            Console.WriteLine("Afiş Resmi Yolu (Boş bırakılabilir.): ");
                            yeniFilm.AfisResmiYolu = Console.ReadLine();

                            db.Filmler.Add(yeniFilm);
                            db.SaveChanges();
                            Console.WriteLine("\n🍿 Film başarıyle eklendi. Devam etmek için bir tuşa basın.");
                            Console.ReadKey();

                            break;


                        case "2":
                            {


                                Console.Clear();
                                Console.WriteLine("📜 ARŞİVDEKİ FİLMLER\n");

                                var Filmler = db.Filmler.ToList();
                                if (Filmler.Count() == 0)
                                {
                                    Console.WriteLine("Arşiv henüz boş.");

                                }
                                else
                                {
                                    foreach (var mevcutfilm in Filmler)
                                    {
                                        Console.WriteLine($"[ID: {mevcutfilm.Id}] {mevcutfilm.Ad} ({mevcutfilm.YayinYili}) - Tür: {mevcutfilm.Tur} - Yönetmen: {mevcutfilm.Yonetmen} - Puan: {mevcutfilm.Puan}");
                                    }
                                }
                                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                                Console.ReadKey();
                            }

                            break;

                        case "3":
                            Console.Clear();

                            Console.WriteLine("📝 FİLM GÜNCELLE");
                            Console.WriteLine(" Güncellemek istediğiniz filmin Id'sini girin.");
                            int.TryParse(Console.ReadLine(), out int Id);
                            var film = db.Filmler.Find(Id);

                            if (film == null)
                            {
                                Console.WriteLine("Film Bulunmadı!");
                            }
                            else
                            {
                                Console.WriteLine($"Yeni Ad({film.Ad})");
                                string ad = Console.ReadLine() ?? "";
                                if (!string.IsNullOrEmpty(ad)) film.Ad = ad;
                                Console.Write($"Yeni Puan ({film.Puan}");
                                string puanStr = Console.ReadLine() ?? "";
                                if (!string.IsNullOrEmpty(puanStr))
                                {
                                    double.TryParse(puanStr, out double yeniPuan);
                                    film.Puan = yeniPuan;

                                }
                            }
                            db.SaveChanges();
                            Console.WriteLine("Film Başarıyla Güncellendi.");



                            Console.ReadKey();

                            break;


                        case "4":
                            {


                                Console.Clear();
                                Console.WriteLine("❌ FİLM SİL ");
                                Console.WriteLine("Silmek istediğiniz filmin Id'sini girin.");
                                int.TryParse(Console.ReadLine(), out int id);
                                var silinecekfilm = db.Filmler.Find(id);
                                if (silinecekfilm == null)
                                {
                                    Console.WriteLine("Film Bulunamdaı!");
                                }
                                else
                                {
                                    db.Filmler.Remove(silinecekfilm);
                                    db.SaveChanges();
                                    Console.WriteLine($"\n {silinecekfilm.Ad} adlı film arşivden kaldırıldı.");
                                }
                                Console.ReadKey();
                                break;
                            }

                        case "5":
                            Console.WriteLine("Programdan çıkılıyor...");
                            return;

                        default:

                            Console.WriteLine("Geçerli bir seçim yapınız. Devam etmek için tuşa dokununuz.");
                            Console.ReadKey();

                            break;
                    }










                }
            }
        }
    }
}