using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Models;

namespace PosBackendAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // 🔹 DbSet for Products
        public DbSet<CreateProduct> Products { get; set; }

        // 🔹 DbSet for Purchase Stock
        //public DbSet<PurchaseStock> PurchaseStocks { get; set; }

        public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
        public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }

        // 🔹 DbSet for Category
        public DbSet<Category> Categories { get; set; }

        // 🔹 DbSet for Customer
        public DbSet<Customer> Customers { get; set; }

        // 🔹 DbSet for Supplier
        public DbSet<Supplier> Suppliers { get; set; }

        // 🔹 DbSet for Sub-Category
        public DbSet<SubCategory> SubCategories { get; set; }

        // 🔹 DbSet for Sale
        public DbSet<Sale> Sales { get; set; }
        // 🔹 DbSet for Saleitem
        public DbSet<SaleItem> SaleItems { get; set; }

        // 🔹 DbSet for Brand
        public DbSet<Brand> Brands { get; set; }
        // 🔹 DbSet for Unit
        public DbSet<Unit> Units { get; set; }
        // 🔹 DbSet for StockAdjustments
        public DbSet<StockAdjustment> StockAdjustments { get; set; }

        // 🔹 DbSet for Store
        public DbSet<Store> Stores { get; set; }

        // 🔹 DbSet for Warehouse
        
        public DbSet<Warehouse> Warehouses { get; set; }
        // 🔹 DbSet for Sellingtype
        public DbSet<SellingType> SellingTypes { get; set; }
        // 🔹 DbSet for SaleReturn
        public DbSet<SaleReturn> SaleReturns { get; set; }

        public DbSet<PurchaseReturn> PurchaseReturns { get; set; }

        public DbSet<Employee> Employees { get; set; }
        
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        
        public DbSet<Expense> Expenses { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Permission> Permissions { get; set; }

        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<PosSettings> PosSettings { get; set; }

        public DbSet<LedgerCustomerAccount> LedgerCustomerAccounts { get; set; }

        public DbSet<LedgerEntry> LedgerEntries { get; set; }

        // 🔔 NEW: Payment Reminder table
        public DbSet<PaymentReminder> PaymentReminders { get; set; }







        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔹 Configure table name & columns
            modelBuilder.Entity<CreateProduct>(entity =>
            {
                entity.ToTable("products"); // Match MySQL table name
                entity.HasKey(e => e.Id);   // Primary key

                // 🔹 Column mapping with snake_case
                entity.Property(e => e.Store).HasColumnName("store").HasMaxLength(100);
                entity.Property(e => e.Warehouse).HasColumnName("warehouse").HasMaxLength(100);

                entity.Property(e => e.ProductName).HasColumnName("product_name").IsRequired().HasMaxLength(200);
                entity.Property(e => e.SKU).HasColumnName("sku").HasMaxLength(100);

                entity.Property(e => e.SellingType).HasColumnName("selling_type").HasMaxLength(50);

                entity.Property(e => e.Category).HasColumnName("category").IsRequired().HasMaxLength(100);
                entity.Property(e => e.SubCategory).HasColumnName("sub_category").HasMaxLength(100);
                entity.Property(e => e.Brand).HasColumnName("brand").HasMaxLength(100);

                entity.Property(e => e.Unit).HasColumnName("unit").IsRequired().HasMaxLength(50);
                entity.Property(e => e.Location).HasColumnName("location").IsRequired().HasMaxLength(100);
                entity.Property(e => e.PackSize).HasColumnName("pack_size");

                entity.Property(e => e.Barcode).HasColumnName("barcode").HasMaxLength(150);
                entity.Property(e => e.Description).HasColumnName("description");

                entity.Property(e => e.PurchasePrice)
                      .HasColumnName("purchase_price")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.SalePrice)
                      .HasColumnName("sale_price")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.UnitPurchasePrice)
                      .HasColumnName("unit_purchase_price")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.UnitSalePrice)
                      .HasColumnName("unit_sale_price")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.ProfitMarginPercent)
                      .HasColumnName("profit_margin_percent")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.Quantity)
                      .HasColumnName("quantity")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.DiscountPercent)
                      .HasColumnName("discount_percent")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.DiscountPrice)
                      .HasColumnName("discount_price")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.TaxPercent)
                      .HasColumnName("tax_percent")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.Warranty).HasColumnName("warranty").HasMaxLength(100);
                entity.Property(e => e.Manufacturer).HasColumnName("manufacturer").HasMaxLength(150);
                entity.Property(e => e.ManufacturerDate).HasColumnName("manufacturer_date");
                entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");

                entity.Property(e => e.ProductImage)
                .HasColumnName("product_image")
                .HasMaxLength(255)
                .IsRequired(false);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

                // 🔹 Remove Ignore for UnitPurchasePrice and UnitSalePrice
                // 🔹 Optional: TaxPercent now stored in DB
                // entity.Ignore(e => e.TaxPercent); // ab ignore nahi kar rahe
            });

            // ===========================
            // 🔹 POS SETTINGS TABLE
            // ===========================
            modelBuilder.Entity<PosSettings>(entity =>
            {
                entity.ToTable("pos_settings");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.TermsAndConditions)
                      .HasColumnName("terms_and_conditions")
                      .HasColumnType("longtext") // MySQL best for large text
                      .IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });


            // ===========================
            // 🔹 PurchaseStock Table
            // ===========================
            //modelBuilder.Entity<PurchaseStock>(entity =>
            //{
            //    entity.ToTable("purchase_stock");
            //    entity.HasKey(e => e.Id);

            //    // 🔹 Invoice
            //    entity.Property(e => e.InvoiceNo)
            //          .HasColumnName("invoice_no")
            //          .HasMaxLength(50)
            //          .IsRequired();

            //    // 🔹 Supplier Name (NEW → no ID)
            //    entity.Property(e => e.SupplierName)
            //          .HasColumnName("supplier_name")
            //          .HasMaxLength(150)
            //          .IsRequired();

            //    // 🔹 Product info
            //    entity.Property(e => e.Barcode)
            //          .HasColumnName("barcode")
            //          .HasMaxLength(150)
            //          .IsRequired();

            //    entity.Property(e => e.ProductName)
            //          .HasColumnName("product_name")
            //          .HasMaxLength(200)
            //          .IsRequired();

            //    // 🔹 Quantity & Bonus
            //    entity.Property(e => e.Qty)
            //          .HasColumnName("qty")
            //          .IsRequired();

            //    entity.Property(e => e.Bonus)
            //          .HasColumnName("bonus")
            //          .HasDefaultValue(0);

            //    // 🔹 Prices
            //    entity.Property(e => e.PurchasePrice)
            //          .HasColumnName("purchase_price")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    entity.Property(e => e.TotalPurchasePrice)
            //          .HasColumnName("total_purchase_price")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    entity.Property(e => e.SalePrice)
            //          .HasColumnName("sale_price")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    // 🔹 Discounts
            //    entity.Property(e => e.DiscountPercent)
            //          .HasColumnName("discount_percent")
            //          .HasColumnType("decimal(18,2)")
            //          .HasDefaultValue(0);

            //    entity.Property(e => e.DiscountPrice)
            //          .HasColumnName("discount_price")
            //          .HasColumnType("decimal(18,2)")
            //          .HasDefaultValue(0);

            //    // 🔹 Net & Profit
            //    entity.Property(e => e.NetPrice)
            //          .HasColumnName("net_price")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    entity.Property(e => e.ProfitMarginPercent)
            //          .HasColumnName("profit_margin_percent")
            //          .HasColumnType("decimal(18,2)")
            //          .HasDefaultValue(0);

            //    entity.Property(e => e.SalesTaxPercent)
            //          .HasColumnName("sales_tax_percent")
            //          .HasColumnType("decimal(18,2)")
            //          .HasDefaultValue(0);

            //    // 🔹 Final prices
            //    entity.Property(e => e.FinalPrice)
            //          .HasColumnName("final_price")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    entity.Property(e => e.TotalFinalPrice)
            //          .HasColumnName("total_final_price")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    // 🔹 Invoice Total
            //    entity.Property(e => e.TotalPurchaseAmount)
            //          .HasColumnName("total_purchase_amount")
            //          .HasColumnType("decimal(18,2)")
            //          .IsRequired();

            //    // 🔹 Purchase Remark
            //    entity.Property(e => e.PurchaseRemark)
            //          .HasColumnName("purchase_remark")
            //          .HasMaxLength(250);

            //    // 🔹 Timestamps
            //    entity.Property(e => e.CreatedAt)
            //          .HasColumnName("created_at")
            //          .HasColumnType("datetime")
            //          .HasDefaultValueSql("CURRENT_TIMESTAMP");

            //    entity.Property(e => e.UpdatedAt)
            //          .HasColumnName("updated_at")
            //          .HasColumnType("datetime")
            //          .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            //});
            modelBuilder.Entity<PurchaseInvoice>(entity =>
            {
                entity.ToTable("purchase_invoices");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.InvoiceNo)
                      .HasColumnName("invoice_no")
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasIndex(e => e.InvoiceNo).IsUnique();   // ⭐ important

                entity.Property(e => e.SupplierName)
                      .HasColumnName("supplier_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.TotalPurchaseAmount)
                      .HasColumnName("total_purchase_amount")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.PurchaseRemark)
                      .HasColumnName("purchase_remark")
                      .HasMaxLength(250);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<PurchaseInvoiceItem>(entity =>
            {
                entity.ToTable("purchase_invoice_items");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Barcode)
                      .HasColumnName("barcode")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.ProductName)
                      .HasColumnName("product_name")
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(e => e.Qty)
                      .HasColumnName("qty")
                      .IsRequired();

                entity.Property(e => e.Bonus)
                      .HasColumnName("bonus")
                      .HasDefaultValue(0);

                entity.Property(e => e.PurchasePrice)
                      .HasColumnName("purchase_price")
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.TotalPurchasePrice)
                      .HasColumnName("total_purchase_price")
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.SalePrice)
                      .HasColumnName("sale_price")
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.DiscountPercent)
                      .HasColumnName("discount_percent")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.DiscountPrice)
                      .HasColumnName("discount_price")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.NetPrice)
                      .HasColumnName("net_price")
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.ProfitMarginPercent)
                      .HasColumnName("profit_margin_percent")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.SalesTaxPercent)
                      .HasColumnName("sales_tax_percent")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.FinalPrice)
                      .HasColumnName("final_price")
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.TotalFinalPrice)
                      .HasColumnName("total_final_price")
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.PurchaseInvoice)
                      .WithMany(p => p.Items)
                      .HasForeignKey(d => d.PurchaseInvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });


            // ===============================
            // 🔹 CATEGORY TABLE
            // ===============================
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("categories");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CategoryName)
                      .HasColumnName("category_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasMaxLength(20)
                      .IsRequired()
                      .HasDefaultValue("Active");

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            // ===============================
            // 🔹 Customer TABLE
            // ===============================

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("customers");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.CustomerName)
                      .HasColumnName("customer_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Phone)
                      .HasColumnName("phone")
                      .HasMaxLength(20);

                entity.Property(e => e.Email)
                      .HasColumnName("email")
                      .HasMaxLength(150);

                entity.Property(e => e.Address)
                      .HasColumnName("address")
                      .HasMaxLength(250);

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            // ===============================
            // 🔹 Supplier TABLE
            // ===============================

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("suppliers");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.SupplierName)
                      .HasColumnName("supplier_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasColumnName("email")
                      .HasMaxLength(150);

                entity.Property(e => e.Phone)
                      .HasColumnName("phone")
                      .HasMaxLength(20);

                entity.Property(e => e.Address)
                      .HasColumnName("address")
                      .HasMaxLength(250);

                entity.Property(e => e.BookingDay)
                      .HasColumnName("bookingDay")
                      .HasMaxLength(150);

                entity.Property(e => e.SupplyDay)
                      .HasColumnName("supplyDay")
                      .HasMaxLength(150);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            // ===============================
            // 🔹 Sub-category TABLE
            // ===============================
            modelBuilder.Entity<SubCategory>(entity =>
            {
                entity.ToTable("sub_categories");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.SubCategoryName)
                      .HasColumnName("sub_category_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.CategoryId)
                      .HasColumnName("category_id")
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasColumnName("description")
                      .HasMaxLength(250);

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

                entity.HasOne(d => d.Category)
                      .WithMany()
                      .HasForeignKey(d => d.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===========================
            // 🔹 SALES TABLE
            // ===========================
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.ToTable("sales");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.InvoiceNo)
                      .HasColumnName("invoice_no")
                      .HasMaxLength(50);

                entity.Property(e => e.CustomerName)
                      .HasColumnName("customer_name")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.SaleDate)
                      .HasColumnName("sale_date")
                      .HasColumnType("datetime")
                      .IsRequired();

                entity.Property(e => e.SubTotal)
                      .HasColumnName("sub_total")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.DiscountPercent)
                      .HasColumnName("discount_percent")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.FlatDiscount)
                      .HasColumnName("flat_discount")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.MiscAmount)
                      .HasColumnName("misc_amount")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.TotalDiscount)
                      .HasColumnName("total_discount")
                      .HasColumnType("decimal(18,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.GrandTotal)
                      .HasColumnName("grand_total")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UserFullName)
                        .HasColumnName("user_full_name")
                        .HasMaxLength(150)
                        .IsRequired();

                // 🔹 Relationship → one sale → many items
                entity.HasMany(e => e.Items)
                      .WithOne(i => i.Sale)
                      .HasForeignKey(i => i.SaleId)
                      .HasConstraintName("fk_sale_item_sale")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===========================
            // 🔹 SALE ITEMS TABLE
            // ===========================
            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.ToTable("sale_items");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.SaleId)
                      .HasColumnName("sale_id")
                      .IsRequired();

                entity.Property(e => e.ProductName)
                      .HasColumnName("product_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Price)
                      .HasColumnName("price")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.Qty)
                      .HasColumnName("qty")
                      .IsRequired();

                entity.Property(e => e.DiscountPercent)
                      .HasColumnName("discount_percent")
                      .HasColumnType("decimal(5,2)")
                      .HasDefaultValue(0);

                entity.Property(e => e.SubTotal)
                      .HasColumnName("sub_total")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

               
                entity.HasOne(i => i.Sale)
                      .WithMany(s => s.Items)
                      .HasForeignKey(i => i.SaleId)
                      .HasConstraintName("fk_sale_item_sale")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===========================
            // 🔹 Brand TABLE
            // ===========================
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.ToTable("brands");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.BrandName)
                      .HasColumnName("brand_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.HasIndex(e => e.BrandName)
                      .IsUnique();

                entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            });

            // ===========================
            // 🔹 Unit TABLE
            // ===========================
            modelBuilder.Entity<Unit>(entity =>
            {
                entity.ToTable("units");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.UnitName)
                      .HasColumnName("unit_name")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.ShortName)
                      .HasColumnName("short_name")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.HasIndex(e => e.UnitName).IsUnique();
                entity.HasIndex(e => e.ShortName).IsUnique();

                entity.Property(e => e.CreatedAt)
                        .HasColumnName("created_at")
                        .HasColumnType("timestamp")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // ===========================
            // 🔹 Store ITEMS TABLE
            // ===========================

            modelBuilder.Entity<Store>(entity =>
            {
                entity.ToTable("stores");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.StoreName)
                      .HasColumnName("store_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            // ===========================
            // 🔹 Warehouse ITEMS TABLE
            // ===========================

            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.ToTable("warehouses");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.WarehouseName)
                      .HasColumnName("warehouse_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            // ===========================
            // 🔹 Selling type ITEMS TABLE
            // ===========================

            modelBuilder.Entity<SellingType>(entity =>
            {
                entity.ToTable("selling_types");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.SellingTypeName)
                      .HasColumnName("selling_type_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });

            // ===========================
            // 🔹 StockAdjustment TABLE
            // ===========================
            modelBuilder.Entity<StockAdjustment>()
                .HasOne(sa => sa.Product)
                .WithMany()
                .HasForeignKey(sa => sa.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===========================
            // 🔹 SaleReturn TABLE
            // ===========================

            modelBuilder.Entity<SaleReturn>(entity =>
            {
                entity.ToTable("sale_returns");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.SaleId).IsRequired();

                entity.Property(e => e.ProductName)
                      .HasColumnName("product_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.ReturnQty)
                      .HasColumnName("return_qty")
                      .IsRequired();

                entity.Property(e => e.RefundAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.TotalRefundAmount)
                       .HasColumnType("decimal(18,2)");

                entity.Property(e => e.ExtraDiscountPercent)
                      .HasColumnType("decimal(5,2)");

                // ✅ NEW COLUMN: ProfitLoss
                entity.Property(e => e.ProfitLoss)
                      .HasColumnType("decimal(18,2)");


                entity.Property(e => e.CreatedAt);

                entity.HasOne(e => e.Sale)
                      .WithMany()
                      .HasForeignKey(e => e.SaleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            // PurchaseReturn table
            modelBuilder.Entity<PurchaseReturn>(entity =>
            {
                entity.ToTable("purchase_returns");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.PurchaseInvoiceId).IsRequired();

                entity.Property(e => e.SupplierName)
                      .HasColumnName("supplier_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.ProductName)
                      .HasColumnName("product_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.ReturnQty)
                      .HasColumnName("return_qty")
                      .IsRequired();

                entity.Property(e => e.ReturnAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.TotalReturnAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.ExtraChargesPercent)
                      .HasColumnType("decimal(5,2)");

                entity.Property(e => e.CreatedAt);

                entity.HasOne(e => e.PurchaseInvoice)
                      .WithMany()
                      .HasForeignKey(e => e.PurchaseInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===============================
            // 🔹 Employee TABLE
            // ===============================

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employees");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.EmployeeName)
                      .HasColumnName("employee_name")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Phone)
                      .HasColumnName("phone")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasColumnName("email")
                      .HasMaxLength(150);

                entity.Property(e => e.CNIC)
                      .HasColumnName("cnic")
                      .HasMaxLength(15);

                entity.Property(e => e.Designation)
                      .HasColumnName("designation")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Salary)
                      .HasColumnName("salary")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.SalaryDate)
                        .HasColumnName("salary_date")
                        .HasColumnType("datetime")
                        .IsRequired();

                entity.Property(e => e.JoiningDate)
                      .HasColumnName("joining_date")
                      .HasColumnType("datetime")
                      .IsRequired();

                entity.Property(e => e.Address)
                      .HasColumnName("address")
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasColumnName("status")
                      .HasMaxLength(10)
                      .IsRequired();

                // 🔹 NEW: Store relationship
                entity.Property(e => e.StoreId)
                      .HasColumnName("store_id")
                      .IsRequired(false);

                entity.HasOne(e => e.Store)
                      .WithMany()
                      .HasForeignKey(e => e.StoreId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                      .HasColumnName("updated_at")
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            });


            // ===========================
            // EXPENSE CATEGORY TABLE
            // ===========================

            modelBuilder.Entity<ExpenseCategory>(entity =>
            {
                entity.ToTable("expense_categories");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.CategoryName)
                      .HasColumnName("category_name")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasColumnName("description")
                      .HasMaxLength(250);

                entity.Property(e => e.IsActive)
                      .HasColumnName("is_active");

                entity.Property(e => e.CreatedAt);

                entity.Property(e => e.UpdatedAt);
            });


            // ===========================
            // EXPENSE TABLE
            // ===========================

            modelBuilder.Entity<Expense>(entity =>
            {
                entity.ToTable("expenses");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .HasColumnName("title")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasColumnName("description")
                      .HasMaxLength(300);

                entity.Property(e => e.Amount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.PaymentMethod)
                      .HasMaxLength(50);

                entity.Property(e => e.ReferenceNo)
                      .HasMaxLength(100);

                entity.Property(e => e.ExpenseDate);

                entity.Property(e => e.CreatedAt);

                entity.Property(e => e.UpdatedAt);

                entity.HasOne(e => e.Category)
                      .WithMany()
                      .HasForeignKey(e => e.ExpenseCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Attendance Relation
            modelBuilder.Entity<Attendance>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique Username
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();


            // User -> Role Relation
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);   // Role delete hone par users delete na ho


            // RolePermission table setup
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => rp.Id);

            modelBuilder.Entity<RolePermission>()
                .HasIndex(rp => new { rp.RoleId, rp.PermissionId })
                .IsUnique(); // no duplicate permissions for same role

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Auto increment for Id
            modelBuilder.Entity<RolePermission>()
                .Property(rp => rp.Id)
                .ValueGeneratedOnAdd();

            // ===============================
            // 🔹 LedgerCustomerAccount TABLE
            // ===============================

            modelBuilder.Entity<LedgerCustomerAccount>(entity =>
            {
                entity.ToTable("LedgerCustomerAccounts");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.AccountName)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(e => e.EmailAddress)
                      .HasMaxLength(150);

                entity.Property(e => e.ContactNumber)
                      .HasMaxLength(20);

                entity.Property(e => e.Address)
                      .HasMaxLength(250);

                entity.Property(e => e.AccountType)
                     .HasMaxLength(50);

                // ✅ FINAL FIX (ENUM STORE AS INT)
                entity.Property(e => e.Status)
                      .HasConversion<int>()
                      .IsRequired();

                entity.Property(e => e.OpeningBalance)
                      .HasColumnType("decimal(18,2)");
            });

            // ===============================
            // 🔹 LedgerEntry TABLE
            // ===============================

            modelBuilder.Entity<LedgerEntry>(entity =>
            {
                entity.ToTable("LedgerEntries");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description)
                      .HasMaxLength(250);

                entity.Property(e => e.Debit)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.Credit)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.Balance)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Account)
                      .WithMany()
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            // payment reminder table create

            // 🔹 Relationship: Reminder → Customer
            modelBuilder.Entity<PaymentReminder>()
                .HasOne(r => r.Account)
                .WithMany()
                .HasForeignKey(r => r.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

        }








    }
}
