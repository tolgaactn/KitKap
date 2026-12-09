using Kitkap.Entity.Entities;
using Kitkap.Entity.Entities.Identity;
using KitKap.DataAccess.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KitKap.DataAccess.Contexts
{
    public class KitKapDbContext : IdentityDbContext<AppUser>
    {
        public KitKapDbContext(DbContextOptions<KitKapDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<LoginHistory> LoginHistories { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                    .Property(p => p.Price)
                    .HasPrecision(6, 2);

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(t => t.Amount)
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            modelBuilder.Entity<Product>()
                    .HasOne<AppUser>()
                    .WithMany(u => u.Products)
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoginHistory>()
                    .HasOne<AppUser>()
                    .WithMany(u => u.LoginHistories)
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // ========================================
            // 1. KATEGORİLER
            // ========================================
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Edebiyat", Description = "Roman, hikaye, şiir ve edebiyat eserleri" },
                new Category { Id = 2, Name = "Bilim ve Teknoloji", Description = "Bilim, teknoloji ve mühendislik kitapları" },
                new Category { Id = 3, Name = "Kişisel Gelişim", Description = "Kişisel gelişim ve motivasyon kitapları" },
                new Category { Id = 4, Name = "Tarih", Description = "Tarih ve biyografi kitapları" },
                new Category { Id = 5, Name = "Çocuk Kitapları", Description = "Çocuklar için hikaye ve eğitim kitapları" },
                new Category { Id = 6, Name = "Roman", Description = "Türk ve dünya romanları", ParentCategoryId = 1 },
                new Category { Id = 7, Name = "Hikaye", Description = "Kısa hikaye koleksiyonları", ParentCategoryId = 1 },
                new Category { Id = 8, Name = "Şiir", Description = "Şiir kitapları", ParentCategoryId = 1 },
                new Category { Id = 9, Name = "Klasikler", Description = "Dünya klasikleri", ParentCategoryId = 1 },
                new Category { Id = 10, Name = "Yazılım", Description = "Programlama ve yazılım geliştirme", ParentCategoryId = 2 },
                new Category { Id = 11, Name = "Bilim", Description = "Bilim ve araştırma kitapları", ParentCategoryId = 2 },
                new Category { Id = 12, Name = "Matematik", Description = "Matematik kitapları", ParentCategoryId = 2 }
            );

            // ========================================
            // 2. ABOUT
            // ========================================
            modelBuilder.Entity<About>().HasData(
                new About
                {
                    AboutId = 1,
                    Description = @"KitKap, 2025 yılında kurulan ve ikinci el kitap alışverişini kolaylaştırmayı hedefleyen modern bir e-ticaret platformudur.",
                    Address = "İstanbul / Türkiye",
                    Email = "info@kitkap.com",
                    Phone = "+90 (543) 905 71 36"
                }
            );

            // ========================================
            // 3. ADMIN KULLANICI (SEED DATA)
            // ========================================
            var adminId = "a1b2c3d4-e5f6-4a5b-8c9d-0e1f2a3b4c5d";

            var passwordHasher = new PasswordHasher<AppUser>();
            var adminUser = new AppUser
            {
                Id = adminId,
                UserName = "admin@kitkap.com",
                NormalizedUserName = "ADMIN@KITKAP.COM",
                Email = "admin@kitkap.com",
                NormalizedEmail = "ADMIN@KITKAP.COM",
                EmailConfirmed = true,
                FirstName = "Tolga",
                LastName = "Çetin",
                IsActived = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123!");

            modelBuilder.Entity<AppUser>().HasData(adminUser);

            // ========================================
            // 4. ÜRÜNLER (SEED DATA)
            // ========================================
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Suç ve Ceza",
                    Description = "Dostoyevski'nin en ünlü eserlerinden biri. Bir üniversite öğrencisinin psikolojik çöküşünü anlatan derin bir roman.",
                    Price = 135.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 6,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.VeryGood,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 2,
                    Name = "1984",
                    Description = "George Orwell'in distopik başyapıtı. Totaliter bir rejimin bireyi nasıl yok ettiğini anlatan güçlü bir eser.",
                    Price = 95.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 6,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.LikeNew,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 3,
                    Name = "Sefiller",
                    Description = "Victor Hugo'nun şaheseri. Adalet, sevgi ve insanlık üzerine dokunaklı bir hikaye.",
                    Price = 95.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 9,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.Good,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 4,
                    Name = "Temiz Kod",
                    Description = "Robert C. Martin'in yazılım geliştiriciler için vazgeçilmez kitabı. Okunabilir ve sürdürülebilir kod yazma sanatı.",
                    Price = 345.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 10,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.New,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 5,
                    Name = "C# ile Programlama",
                    Description = "Başlangıçtan ileri seviyeye C# programlama dili. Pratik örnekler ve projelerle desteklenmiş kapsamlı bir kaynak.",
                    Price = 250.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 10,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.VeryGood,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 6,
                    Name = "Atomic Habits",
                    Description = "James Clear'ın küçük alışkanlıkların büyük değişimler yaratabileceğini anlattığı etkileyici kitap.",
                    Price = 170.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 3,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.LikeNew,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 7,
                    Name = "Düşünme Sanatı",
                    Description = "Rolf Dobelli'nin bilişsel yanılgılar ve daha iyi düşünme yolları üzerine rehberi.",
                    Price = 155.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 3,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.Good,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 8,
                    Name = "Sapiens",
                    Description = "Yuval Noah Harari'nin insanlık tarihine farklı bir bakış açısı getiren çığır açan eseri.",
                    Price = 150.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 4,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.VeryGood,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 9,
                    Name = "Safahat",
                    Description = "Mehmet Akif Ersoy'un Türk edebiyatının en önemli şiir eserlerinden biri.",
                    Price = 85.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 8,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.Acceptable,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 10,
                    Name = "Küçük Prens",
                    Description = "Antoine de Saint-Exupéry'nin her yaştan okuyucuya hitap eden efsanevi eseri.",
                    Price = 120.00m,
                    Stock = 1500,
                    OwnerId = adminId,
                    CategoryId = 5,
                    Status = Product.ProductStatus.InStock,
                    ApprovalStatus = Product.ProductApprovalStatus.Approved,
                    Condition = Product.ProductCondition.New,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                }
            );

            // ========================================
            // 5. ÜRÜN GÖRSELLERİ
            // ========================================
            modelBuilder.Entity<ProductImage>().HasData(
                new ProductImage { Id = 1, ProductId = 1, ImageUrl = "/template/assets/images/products/sucveceza.jpg", AltText = "Suç ve Ceza", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 2, ProductId = 2, ImageUrl = "/template/assets/images/products/1984.jpg", AltText = "1984", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 3, ProductId = 3, ImageUrl = "/template/assets/images/products/sefiller.jpg", AltText = "Sefiller", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 4, ProductId = 4, ImageUrl = "/template/assets/images/products/temizkod.jpg", AltText = "Temiz Kod", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 5, ProductId = 5, ImageUrl = "/template/assets/images/products/programlama.jpg", AltText = "C# ile Programlama", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 6, ProductId = 6, ImageUrl = "/template/assets/images/products/atomichabits.jpg", AltText = "Atomic Habits", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 7, ProductId = 7, ImageUrl = "/template/assets/images/products/dusunmesanati.jpg", AltText = "Düşünme Sanatı", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 8, ProductId = 8, ImageUrl = "/template/assets/images/products/sapiens.jpg", AltText = "Sapiens", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 9, ProductId = 9, ImageUrl = "/template/assets/images/products/safahat.jpg", AltText = "Safahat", IsMain = true, CreatedAt = DateTime.UtcNow },
                new ProductImage { Id = 10, ProductId = 10, ImageUrl = "/template/assets/images/products/kucukprens.jpg", AltText = "Küçük Prens", IsMain = true, CreatedAt = DateTime.UtcNow }
            );

            // ========================================
            // İLİŞKİLER
            // ========================================
            modelBuilder.Entity<ShoppingCart>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne<AppUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.UserId).IsUnique(false);
                entity.HasIndex(e => new { e.UserId, e.IsCheckedOut });
                entity.HasIndex(e => new { e.GuestId, e.IsCheckedOut });
                entity.HasMany(e => e.Items)
                      .WithOne(i => i.ShoppingCart)
                      .HasForeignKey(i => i.ShoppingCartId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ShoppingCartItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Product)
                      .WithMany()
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.Property(i => i.Quantity).IsRequired();
                entity.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne<AppUser>()
                    .WithMany()
                    .HasForeignKey(o => o.BuyerId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(o => o.ShippingAddress)
                    .WithMany()
                    .HasForeignKey(o => o.ShippingAddressId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.Items)
                    .WithOne(i => i.Order)
                    .HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(o => o.Transaction)
                    .WithOne(t => t.Order)
                    .HasForeignKey<Transaction>(t => t.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.Property(o => o.SubTotal).HasPrecision(18, 2);
                entity.Property(o => o.ShippingCost).HasPrecision(18, 2);
                entity.Property(o => o.CommissionAmount).HasPrecision(18, 2);
                entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Product)
                    .WithMany()
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUser>()
                    .WithMany()
                    .HasForeignKey(e => e.SellerId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(i => i.Quantity).IsRequired();
                entity.Property(i => i.UnitPrice).HasPrecision(18, 2);
                entity.Property(i => i.CommissionRate).HasPrecision(5, 2);
                entity.Property(i => i.CommissionAmount).HasPrecision(18, 2);
                entity.Property(i => i.SellerAmount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<AppUser>()
                      .Property(u => u.Balance)
                      .HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}