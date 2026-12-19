using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Models
{
    public static class SeedData
    {
        private static readonly DateTime BaseDate = new(2026, 11, 7, 18, 0, 0);

        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                Cat(1, "Gündem"), Cat(2, "Ekonomi"), Cat(3, "Spor"),
                Cat(4, "Teknoloji"), Cat(5, "Kültür Sanat"), Cat(6, "Sağlık"));

            modelBuilder.Entity<News>().HasData(
                Item(1, 1, "gundem", "Şehir merkezinde yeni toplu taşıma hattı hizmete açıldı",
                    "Kuzey ve güney mahallelerini birbirine bağlayan hat, yolculuk süresini kısaltmayı hedefliyor.",
                    headline: true, breaking: true, hoursAgo: 0),
                Item(2, 4, "teknoloji", "Üniversite öğrencileri afet bildirimi için mobil uygulama geliştirdi",
                    "Öğrenci ekibinin hazırladığı uygulama, internet bağlantısı zayıfken de bildirim gönderebiliyor.",
                    headline: true, hoursAgo: 2),
                Item(3, 2, "ekonomi", "Yerel üreticiler pazarı yeni yerinde açılıyor",
                    "Genişletilen pazar alanı, küçük üreticilere daha fazla satış noktası sunacak.",
                    headline: true, breaking: true, hoursAgo: 3),
                Item(4, 3, "spor", "Genç voleybol takımı sezonu kupayla kapattı",
                    "Final karşılaşmasını üç sete tamamlayan takım, sezonu namağlup bitirdi.",
                    headline: true, hoursAgo: 5),
                Item(5, 5, "kultur", "Kent müzesinde zanaat sergisi kapılarını açtı",
                    "Bir ay boyunca açık kalacak sergide geleneksel el sanatlarından örnekler yer alıyor.",
                    hoursAgo: 7),
                Item(6, 6, "saglik", "Mahalle sağlık merkezlerinde ücretsiz tarama günleri başlıyor",
                    "Tarama programı, hafta sonları da devam edecek ve randevusuz başvuru kabul edilecek.",
                    breaking: true, hoursAgo: 9),
                Item(7, 1, "gundem", "Sahil yolunda çevre düzenlemesi tamamlandı",
                    "Yenilenen sahil yolunda bisiklet şeridi ve yürüyüş alanları kullanıma açıldı.",
                    hoursAgo: 12),
                Item(8, 2, "ekonomi", "Girişimci kadınlara yönelik eğitim programı başvuruları sürüyor",
                    "Sekiz hafta sürecek programda iş planı hazırlama ve dijital pazarlama eğitimleri verilecek.",
                    hoursAgo: 15),
                Item(9, 3, "spor", "Şehir maratonuna rekor başvuru",
                    "Bu yılki yarış için başvuru sayısı, düzenleme kurulunun beklentisinin üzerine çıktı.",
                    hoursAgo: 19),
                Item(10, 4, "teknoloji", "Okullarda kodlama atölyeleri yaygınlaşıyor",
                    "Ortaokul öğrencileri atölyelerde basit oyunlar ve web sayfaları tasarlamayı öğreniyor.",
                    hoursAgo: 24),
                Item(11, 5, "kultur", "Açık hava sinema günleri programı duyuruldu",
                    "Park alanlarında düzenlenecek gösterimler, tüm izleyicilere ücretsiz olacak.",
                    hoursAgo: 28),
                Item(12, 6, "saglik", "Uzmanlar kış aylarında düzenli yürüyüşü öneriyor",
                    "Haftada birkaç gün yapılan yürüyüşlerin genel sağlığa katkı sağladığı vurgulanıyor.",
                    hoursAgo: 33));
        }

        private static Category Cat(int id, string name) => new()
        {
            Id = id, Name = name, IsActive = true, Created = BaseDate, Updated = BaseDate
        };

        private static News Item(int id, int categoryId, string image, string title, string summary,
            bool headline = false, bool breaking = false, int hoursAgo = 0)
        {
            var date = BaseDate.AddHours(-hoursAgo);
            return new News
            {
                Id = id,
                CategoryId = categoryId,
                Title = title,
                Summary = summary,
                Content = summary +
                    "\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz." +
                    "\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                ImagePath = $"/images/seed/{image}.svg",
                IsActive = true,
                IsHeadline = headline,
                IsBreaking = breaking,
                Created = date,
                Updated = date
            };
        }
    }
}
