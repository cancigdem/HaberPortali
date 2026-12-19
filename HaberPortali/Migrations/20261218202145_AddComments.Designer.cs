using System;
using HaberPortali.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace HaberPortali.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261218202145_AddComments")]
    partial class AddComments
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.34")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("HaberPortali.Models.AppRole", b =>
                {
                    b.Property<string>("Id")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("ConcurrencyStamp")
                        .IsConcurrencyToken()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Name")
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("NormalizedName")
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.HasKey("Id");

                    b.HasIndex("NormalizedName")
                        .IsUnique()
                        .HasDatabaseName("RoleNameIndex")
                        .HasFilter("[NormalizedName] IS NOT NULL");

                    b.ToTable("AspNetRoles", (string)null);
                });

            modelBuilder.Entity("HaberPortali.Models.AppUser", b =>
                {
                    b.Property<string>("Id")
                        .HasColumnType("nvarchar(450)");

                    b.Property<int>("AccessFailedCount")
                        .HasColumnType("int");

                    b.Property<string>("ConcurrencyStamp")
                        .IsConcurrencyToken()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Email")
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<bool>("EmailConfirmed")
                        .HasColumnType("bit");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<bool>("LockoutEnabled")
                        .HasColumnType("bit");

                    b.Property<DateTimeOffset?>("LockoutEnd")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("NormalizedEmail")
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("NormalizedUserName")
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("PasswordHash")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("PhoneNumber")
                        .HasColumnType("nvarchar(max)");

                    b.Property<bool>("PhoneNumberConfirmed")
                        .HasColumnType("bit");

                    b.Property<string>("SecurityStamp")
                        .HasColumnType("nvarchar(max)");

                    b.Property<bool>("TwoFactorEnabled")
                        .HasColumnType("bit");

                    b.Property<string>("UserName")
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.HasKey("Id");

                    b.HasIndex("NormalizedEmail")
                        .HasDatabaseName("EmailIndex");

                    b.HasIndex("NormalizedUserName")
                        .IsUnique()
                        .HasDatabaseName("UserNameIndex")
                        .HasFilter("[NormalizedUserName] IS NOT NULL");

                    b.ToTable("AspNetUsers", (string)null);
                });

            modelBuilder.Entity("HaberPortali.Models.Category", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("Created")
                        .HasColumnType("datetime2");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTime>("Updated")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("Name")
                        .IsUnique();

                    b.ToTable("Categories");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            IsActive = true,
                            Name = "Gündem",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 2,
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            IsActive = true,
                            Name = "Ekonomi",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 3,
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            IsActive = true,
                            Name = "Spor",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 4,
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            IsActive = true,
                            Name = "Teknoloji",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 5,
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            IsActive = true,
                            Name = "Kültür Sanat",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 6,
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            IsActive = true,
                            Name = "Sağlık",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        });
                });

            modelBuilder.Entity("HaberPortali.Models.Comment", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("Created")
                        .HasColumnType("datetime2");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("NewsId")
                        .HasColumnType("int");

                    b.Property<string>("Text")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<DateTime>("Updated")
                        .HasColumnType("datetime2");

                    b.Property<string>("UserId")
                        .IsRequired()
                        .HasColumnType("nvarchar(450)");

                    b.HasKey("Id");

                    b.HasIndex("NewsId");

                    b.HasIndex("UserId");

                    b.ToTable("Comments");
                });

            modelBuilder.Entity("HaberPortali.Models.News", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<string>("Content")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)")
                        .UseCollation("Turkish_CI_AS");

                    b.Property<DateTime>("Created")
                        .HasColumnType("datetime2");

                    b.Property<string>("ImagePath")
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<bool>("IsBreaking")
                        .HasColumnType("bit");

                    b.Property<bool>("IsHeadline")
                        .HasColumnType("bit");

                    b.Property<string>("Summary")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)")
                        .UseCollation("Turkish_CI_AS");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)")
                        .UseCollation("Turkish_CI_AS");

                    b.Property<DateTime>("Updated")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("CategoryId");

                    b.ToTable("News");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            CategoryId = 1,
                            Content = "Kuzey ve güney mahallelerini birbirine bağlayan hat, yolculuk süresini kısaltmayı hedefliyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/gundem.svg",
                            IsActive = true,
                            IsBreaking = true,
                            IsHeadline = true,
                            Summary = "Kuzey ve güney mahallelerini birbirine bağlayan hat, yolculuk süresini kısaltmayı hedefliyor.",
                            Title = "Şehir merkezinde yeni toplu taşıma hattı hizmete açıldı",
                            Updated = new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 2,
                            CategoryId = 4,
                            Content = "Öğrenci ekibinin hazırladığı uygulama, internet bağlantısı zayıfken de bildirim gönderebiliyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/teknoloji.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = true,
                            Summary = "Öğrenci ekibinin hazırladığı uygulama, internet bağlantısı zayıfken de bildirim gönderebiliyor.",
                            Title = "Üniversite öğrencileri afet bildirimi için mobil uygulama geliştirdi",
                            Updated = new DateTime(2026, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 3,
                            CategoryId = 2,
                            Content = "Genişletilen pazar alanı, küçük üreticilere daha fazla satış noktası sunacak.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 15, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/ekonomi.svg",
                            IsActive = true,
                            IsBreaking = true,
                            IsHeadline = true,
                            Summary = "Genişletilen pazar alanı, küçük üreticilere daha fazla satış noktası sunacak.",
                            Title = "Yerel üreticiler pazarı yeni yerinde açılıyor",
                            Updated = new DateTime(2026, 11, 7, 15, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 4,
                            CategoryId = 3,
                            Content = "Final karşılaşmasını üç sete tamamlayan takım, sezonu namağlup bitirdi.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 13, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/spor.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = true,
                            Summary = "Final karşılaşmasını üç sete tamamlayan takım, sezonu namağlup bitirdi.",
                            Title = "Genç voleybol takımı sezonu kupayla kapattı",
                            Updated = new DateTime(2026, 11, 7, 13, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 5,
                            CategoryId = 5,
                            Content = "Bir ay boyunca açık kalacak sergide geleneksel el sanatlarından örnekler yer alıyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 11, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/kultur.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Bir ay boyunca açık kalacak sergide geleneksel el sanatlarından örnekler yer alıyor.",
                            Title = "Kent müzesinde zanaat sergisi kapılarını açtı",
                            Updated = new DateTime(2026, 11, 7, 11, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 6,
                            CategoryId = 6,
                            Content = "Tarama programı, hafta sonları da devam edecek ve randevusuz başvuru kabul edilecek.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/saglik.svg",
                            IsActive = true,
                            IsBreaking = true,
                            IsHeadline = false,
                            Summary = "Tarama programı, hafta sonları da devam edecek ve randevusuz başvuru kabul edilecek.",
                            Title = "Mahalle sağlık merkezlerinde ücretsiz tarama günleri başlıyor",
                            Updated = new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 7,
                            CategoryId = 1,
                            Content = "Yenilenen sahil yolunda bisiklet şeridi ve yürüyüş alanları kullanıma açıldı.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 6, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/gundem.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Yenilenen sahil yolunda bisiklet şeridi ve yürüyüş alanları kullanıma açıldı.",
                            Title = "Sahil yolunda çevre düzenlemesi tamamlandı",
                            Updated = new DateTime(2026, 11, 7, 6, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 8,
                            CategoryId = 2,
                            Content = "Sekiz hafta sürecek programda iş planı hazırlama ve dijital pazarlama eğitimleri verilecek.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 7, 3, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/ekonomi.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Sekiz hafta sürecek programda iş planı hazırlama ve dijital pazarlama eğitimleri verilecek.",
                            Title = "Girişimci kadınlara yönelik eğitim programı başvuruları sürüyor",
                            Updated = new DateTime(2026, 11, 7, 3, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 9,
                            CategoryId = 3,
                            Content = "Bu yılki yarış için başvuru sayısı, düzenleme kurulunun beklentisinin üzerine çıktı.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 6, 23, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/spor.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Bu yılki yarış için başvuru sayısı, düzenleme kurulunun beklentisinin üzerine çıktı.",
                            Title = "Şehir maratonuna rekor başvuru",
                            Updated = new DateTime(2026, 11, 6, 23, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 10,
                            CategoryId = 4,
                            Content = "Ortaokul öğrencileri atölyelerde basit oyunlar ve web sayfaları tasarlamayı öğreniyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 6, 18, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/teknoloji.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Ortaokul öğrencileri atölyelerde basit oyunlar ve web sayfaları tasarlamayı öğreniyor.",
                            Title = "Okullarda kodlama atölyeleri yaygınlaşıyor",
                            Updated = new DateTime(2026, 11, 6, 18, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 11,
                            CategoryId = 5,
                            Content = "Park alanlarında düzenlenecek gösterimler, tüm izleyicilere ücretsiz olacak.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 6, 14, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/kultur.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Park alanlarında düzenlenecek gösterimler, tüm izleyicilere ücretsiz olacak.",
                            Title = "Açık hava sinema günleri programı duyuruldu",
                            Updated = new DateTime(2026, 11, 6, 14, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            Id = 12,
                            CategoryId = 6,
                            Content = "Haftada birkaç gün yapılan yürüyüşlerin genel sağlığa katkı sağladığı vurgulanıyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.",
                            Created = new DateTime(2026, 11, 6, 9, 0, 0, 0, DateTimeKind.Unspecified),
                            ImagePath = "/images/seed/saglik.svg",
                            IsActive = true,
                            IsBreaking = false,
                            IsHeadline = false,
                            Summary = "Haftada birkaç gün yapılan yürüyüşlerin genel sağlığa katkı sağladığı vurgulanıyor.",
                            Title = "Uzmanlar kış aylarında düzenli yürüyüşü öneriyor",
                            Updated = new DateTime(2026, 11, 6, 9, 0, 0, 0, DateTimeKind.Unspecified)
                        });
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("ClaimType")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ClaimValue")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("RoleId")
                        .IsRequired()
                        .HasColumnType("nvarchar(450)");

                    b.HasKey("Id");

                    b.HasIndex("RoleId");

                    b.ToTable("AspNetRoleClaims", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("ClaimType")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("ClaimValue")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("UserId")
                        .IsRequired()
                        .HasColumnType("nvarchar(450)");

                    b.HasKey("Id");

                    b.HasIndex("UserId");

                    b.ToTable("AspNetUserClaims", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
                {
                    b.Property<string>("LoginProvider")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("ProviderKey")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("ProviderDisplayName")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("UserId")
                        .IsRequired()
                        .HasColumnType("nvarchar(450)");

                    b.HasKey("LoginProvider", "ProviderKey");

                    b.HasIndex("UserId");

                    b.ToTable("AspNetUserLogins", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", b =>
                {
                    b.Property<string>("UserId")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("RoleId")
                        .HasColumnType("nvarchar(450)");

                    b.HasKey("UserId", "RoleId");

                    b.HasIndex("RoleId");

                    b.ToTable("AspNetUserRoles", (string)null);
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
                {
                    b.Property<string>("UserId")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("LoginProvider")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("Name")
                        .HasColumnType("nvarchar(450)");

                    b.Property<string>("Value")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("UserId", "LoginProvider", "Name");

                    b.ToTable("AspNetUserTokens", (string)null);
                });

            modelBuilder.Entity("HaberPortali.Models.Comment", b =>
                {
                    b.HasOne("HaberPortali.Models.News", "News")
                        .WithMany()
                        .HasForeignKey("NewsId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("HaberPortali.Models.AppUser", "User")
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("News");

                    b.Navigation("User");
                });

            modelBuilder.Entity("HaberPortali.Models.News", b =>
                {
                    b.HasOne("HaberPortali.Models.Category", "Category")
                        .WithMany("News")
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Category");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
                {
                    b.HasOne("HaberPortali.Models.AppRole", null)
                        .WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
                {
                    b.HasOne("HaberPortali.Models.AppUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
                {
                    b.HasOne("HaberPortali.Models.AppUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", b =>
                {
                    b.HasOne("HaberPortali.Models.AppRole", null)
                        .WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("HaberPortali.Models.AppUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
                {
                    b.HasOne("HaberPortali.Models.AppUser", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                });

            modelBuilder.Entity("HaberPortali.Models.Category", b =>
                {
                    b.Navigation("News");
                });
#pragma warning restore 612, 618
        }
    }
}
