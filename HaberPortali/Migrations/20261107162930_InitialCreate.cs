using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace HaberPortali.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "News",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, collation: "Turkish_CI_AS"),
                    Summary = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, collation: "Turkish_CI_AS"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false, collation: "Turkish_CI_AS"),
                    ImagePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsBreaking = table.Column<bool>(type: "bit", nullable: false),
                    IsHeadline = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News", x => x.Id);
                    table.ForeignKey(
                        name: "FK_News_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Gündem", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Ekonomi", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Spor", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Teknoloji", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Kültür Sanat", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), true, "Sağlık", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "News",
                columns: new[] { "Id", "CategoryId", "Content", "Created", "ImagePath", "IsActive", "IsBreaking", "IsHeadline", "Summary", "Title", "Updated" },
                values: new object[,]
                {
                    { 1, 1, "Kuzey ve güney mahallelerini birbirine bağlayan hat, yolculuk süresini kısaltmayı hedefliyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/gundem.svg", true, true, true, "Kuzey ve güney mahallelerini birbirine bağlayan hat, yolculuk süresini kısaltmayı hedefliyor.", "Şehir merkezinde yeni toplu taşıma hattı hizmete açıldı", new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 4, "Öğrenci ekibinin hazırladığı uygulama, internet bağlantısı zayıfken de bildirim gönderebiliyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/teknoloji.svg", true, false, true, "Öğrenci ekibinin hazırladığı uygulama, internet bağlantısı zayıfken de bildirim gönderebiliyor.", "Üniversite öğrencileri afet bildirimi için mobil uygulama geliştirdi", new DateTime(2026, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 2, "Genişletilen pazar alanı, küçük üreticilere daha fazla satış noktası sunacak.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 15, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/ekonomi.svg", true, true, true, "Genişletilen pazar alanı, küçük üreticilere daha fazla satış noktası sunacak.", "Yerel üreticiler pazarı yeni yerinde açılıyor", new DateTime(2026, 11, 7, 15, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 3, "Final karşılaşmasını üç sete tamamlayan takım, sezonu namağlup bitirdi.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/spor.svg", true, false, true, "Final karşılaşmasını üç sete tamamlayan takım, sezonu namağlup bitirdi.", "Genç voleybol takımı sezonu kupayla kapattı", new DateTime(2026, 11, 7, 13, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 5, "Bir ay boyunca açık kalacak sergide geleneksel el sanatlarından örnekler yer alıyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/kultur.svg", true, false, false, "Bir ay boyunca açık kalacak sergide geleneksel el sanatlarından örnekler yer alıyor.", "Kent müzesinde zanaat sergisi kapılarını açtı", new DateTime(2026, 11, 7, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 6, "Tarama programı, hafta sonları da devam edecek ve randevusuz başvuru kabul edilecek.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/saglik.svg", true, true, false, "Tarama programı, hafta sonları da devam edecek ve randevusuz başvuru kabul edilecek.", "Mahalle sağlık merkezlerinde ücretsiz tarama günleri başlıyor", new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 1, "Yenilenen sahil yolunda bisiklet şeridi ve yürüyüş alanları kullanıma açıldı.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 6, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/gundem.svg", true, false, false, "Yenilenen sahil yolunda bisiklet şeridi ve yürüyüş alanları kullanıma açıldı.", "Sahil yolunda çevre düzenlemesi tamamlandı", new DateTime(2026, 11, 7, 6, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 2, "Sekiz hafta sürecek programda iş planı hazırlama ve dijital pazarlama eğitimleri verilecek.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 7, 3, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/ekonomi.svg", true, false, false, "Sekiz hafta sürecek programda iş planı hazırlama ve dijital pazarlama eğitimleri verilecek.", "Girişimci kadınlara yönelik eğitim programı başvuruları sürüyor", new DateTime(2026, 11, 7, 3, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 3, "Bu yılki yarış için başvuru sayısı, düzenleme kurulunun beklentisinin üzerine çıktı.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 6, 23, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/spor.svg", true, false, false, "Bu yılki yarış için başvuru sayısı, düzenleme kurulunun beklentisinin üzerine çıktı.", "Şehir maratonuna rekor başvuru", new DateTime(2026, 11, 6, 23, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 4, "Ortaokul öğrencileri atölyelerde basit oyunlar ve web sayfaları tasarlamayı öğreniyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 6, 18, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/teknoloji.svg", true, false, false, "Ortaokul öğrencileri atölyelerde basit oyunlar ve web sayfaları tasarlamayı öğreniyor.", "Okullarda kodlama atölyeleri yaygınlaşıyor", new DateTime(2026, 11, 6, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, 5, "Park alanlarında düzenlenecek gösterimler, tüm izleyicilere ücretsiz olacak.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 6, 14, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/kultur.svg", true, false, false, "Park alanlarında düzenlenecek gösterimler, tüm izleyicilere ücretsiz olacak.", "Açık hava sinema günleri programı duyuruldu", new DateTime(2026, 11, 6, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, 6, "Haftada birkaç gün yapılan yürüyüşlerin genel sağlığa katkı sağladığı vurgulanıyor.\n\nBu metin, Haber Portalı ders projesindeki sayfaları göstermek için hazırlanmış kurgusal bir örnek haberdir. Gerçek bir kişi, kurum veya olayı anlatmaz.\n\nYönetim panelinden haber metni, kategorisi ve görseli değiştirilebilir. Haber pasife alındığında ziyaretçilere görünmez; son dakika veya manşet işareti verildiğinde ilgili alanlarda listelenir.", new DateTime(2026, 11, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), "/images/seed/saglik.svg", true, false, false, "Haftada birkaç gün yapılan yürüyüşlerin genel sağlığa katkı sağladığı vurgulanıyor.", "Uzmanlar kış aylarında düzenli yürüyüşü öneriyor", new DateTime(2026, 11, 6, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_News_CategoryId",
                table: "News",
                column: "CategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "News");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
