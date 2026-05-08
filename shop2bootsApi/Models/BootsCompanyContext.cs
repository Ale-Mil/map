using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace shop2bootsApi.Models;

public partial class BootsCompanyContext : DbContext
{
    public BootsCompanyContext()
    {
    }

    public BootsCompanyContext(DbContextOptions<BootsCompanyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CategoryGood> CategoryGoods { get; set; }

    public virtual DbSet<ComposionOrder> ComposionOrders { get; set; }

    public virtual DbSet<Maker> Makers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderPoint> OrderPoints { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductsName> ProductsNames { get; set; }

    public virtual DbSet<RolesEmployee> RolesEmployees { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoryGood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("category_goods_pkey");

            entity.ToTable("category_goods");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
        });

        modelBuilder.Entity<ComposionOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("composion_orders_pkey");

            entity.ToTable("composion_orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articul)
                .HasMaxLength(50)
                .HasColumnName("articul");
            entity.Property(e => e.OrderFk).HasColumnName("order_fk");
            entity.Property(e => e.ProductFk).HasColumnName("product_fk");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.OrderFkNavigation).WithMany(p => p.ComposionOrders)
                .HasForeignKey(d => d.OrderFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("composion_orders_order_fk_fkey");

            entity.HasOne(d => d.ProductFkNavigation).WithMany(p => p.ComposionOrders)
                .HasForeignKey(d => d.ProductFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("composion_orders_product_fk_fkey");
        });

        modelBuilder.Entity<Maker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("makers_pkey");

            entity.ToTable("makers");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Maker1)
                .HasMaxLength(50)
                .HasColumnName("maker");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.DataOrder).HasColumnName("data_order");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.OrderPointFk).HasColumnName("order_point_fk");
            entity.Property(e => e.Status)
                .HasColumnType("character varying")
                .HasColumnName("status");
            entity.Property(e => e.UserFk).HasColumnName("user_fk");

            entity.HasOne(d => d.OrderPointFkNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderPointFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_order_point_fk_fkey");

            entity.HasOne(d => d.UserFkNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserFk)
                .HasConstraintName("orders_user_fk_fkey");
        });

        modelBuilder.Entity<OrderPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("order_points_pkey");

            entity.ToTable("order_points");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasColumnType("character varying")
                .HasColumnName("address");
            entity.Property(e => e.City)
                .HasColumnType("character varying")
                .HasColumnName("city");
            entity.Property(e => e.PostalCode).HasColumnName("postal_code");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");

            entity.ToTable("products");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articul)
                .HasColumnType("character varying")
                .HasColumnName("articul");
            entity.Property(e => e.CategoryGoodFk).HasColumnName("category_good_fk");
            entity.Property(e => e.CurrentDiscount).HasColumnName("current_discount");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.MakerFk).HasColumnName("maker_fk");
            entity.Property(e => e.Measurement)
                .HasMaxLength(100)
                .HasColumnName("measurement");
            entity.Property(e => e.Photo)
                .HasColumnType("character varying")
                .HasColumnName("photo");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.ProductNameFk).HasColumnName("product_name_fk");
            entity.Property(e => e.QuantityInStock).HasColumnName("quantity_in_stock");
            entity.Property(e => e.SupplierFk).HasColumnName("supplier_fk");

            entity.HasOne(d => d.CategoryGoodFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryGoodFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_category_good_fk_fkey");

            entity.HasOne(d => d.MakerFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.MakerFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_maker_fk_fkey");

            entity.HasOne(d => d.ProductNameFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductNameFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_product_name_fk_fkey");

            entity.HasOne(d => d.SupplierFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.SupplierFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_supplier_fk_fkey");
        });

        modelBuilder.Entity<ProductsName>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_name_pkey");

            entity.ToTable("products_name");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ProductName)
                .HasMaxLength(50)
                .HasColumnName("product_name");
        });

        modelBuilder.Entity<RolesEmployee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_employees_pkey");

            entity.ToTable("roles_employees");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Role)
                .HasMaxLength(150)
                .HasColumnName("role");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("suppliers_pkey");

            entity.ToTable("suppliers");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Supplier1)
                .HasMaxLength(100)
                .HasColumnName("supplier");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_employees_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('user_employees_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Firstname)
                .HasMaxLength(100)
                .HasColumnName("firstname");
            entity.Property(e => e.Lastname)
                .HasMaxLength(150)
                .HasColumnName("lastname");
            entity.Property(e => e.Login)
                .HasMaxLength(150)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(150)
                .HasColumnName("password");
            entity.Property(e => e.Patronymic)
                .HasColumnType("character varying")
                .HasColumnName("patronymic");
            entity.Property(e => e.RoleEmloyeesFk).HasColumnName("role_emloyees_fk");

            entity.HasOne(d => d.RoleEmloyeesFkNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleEmloyeesFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_employees_role_emloyees_fk_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
