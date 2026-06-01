using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EducationDE.Entities;

public partial class DbGiaDemoFdbContext : DbContext
{
    public DbGiaDemoFdbContext()
    {
    }

    public DbGiaDemoFdbContext(DbContextOptions<DbGiaDemoFdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderproduct> Orderproducts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseFirebird("DataSource=localhost;Port=3050;Database=/db/gia/demo.fdb;Username=sysdba;Password=student");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.Addressid).HasName("RDB$PRIMARY31");

            entity.ToTable("ADDRESS");

            entity.HasIndex(e => e.Addressid, "RDB$PRIMARY31").IsUnique();

            entity.Property(e => e.Addressid).HasColumnName("ADDRESSID");
            entity.Property(e => e.Addressname)
                .HasMaxLength(200)
                .HasColumnName("ADDRESSNAME");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Categoryid).HasName("RDB$PRIMARY20");

            entity.ToTable("CATEGORY");

            entity.HasIndex(e => e.Categoryid, "RDB$PRIMARY20").IsUnique();

            entity.Property(e => e.Categoryid).HasColumnName("CATEGORYID");
            entity.Property(e => e.Categoryname)
                .HasMaxLength(50)
                .HasColumnName("CATEGORYNAME");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.Manufacturerid).HasName("RDB$PRIMARY21");

            entity.ToTable("MANUFACTURER");

            entity.HasIndex(e => e.Manufacturerid, "RDB$PRIMARY21").IsUnique();

            entity.Property(e => e.Manufacturerid).HasColumnName("MANUFACTURERID");
            entity.Property(e => e.Manufacturername)
                .HasMaxLength(50)
                .HasColumnName("MANUFACTURERNAME");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Orderid).HasName("RDB$PRIMARY32");

            entity.ToTable("ORDER");

            entity.HasIndex(e => e.Orderstatus, "RDB$FOREIGN33");

            entity.HasIndex(e => e.Orderaddress, "RDB$FOREIGN34");

            entity.HasIndex(e => e.Orderuser, "RDB$FOREIGN35");

            entity.HasIndex(e => e.Orderid, "RDB$PRIMARY32").IsUnique();

            entity.Property(e => e.Orderid).HasColumnName("ORDERID");
            entity.Property(e => e.Orderaddress).HasColumnName("ORDERADDRESS");
            entity.Property(e => e.Ordercode).HasColumnName("ORDERCODE");
            entity.Property(e => e.Orderdate)
                .HasColumnType("DATE")
                .HasColumnName("ORDERDATE");
            entity.Property(e => e.Orderdateissue)
                .HasColumnType("DATE")
                .HasColumnName("ORDERDATEISSUE");
            entity.Property(e => e.Orderstatus).HasColumnName("ORDERSTATUS");
            entity.Property(e => e.Orderuser).HasColumnName("ORDERUSER");

            entity.HasOne(d => d.OrderaddressNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Orderaddress)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("INTEG_36");

            entity.HasOne(d => d.OrderstatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Orderstatus)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("INTEG_35");

            entity.HasOne(d => d.OrderuserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Orderuser)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("INTEG_37");
        });

        modelBuilder.Entity<Orderproduct>(entity =>
        {
            entity.HasKey(e => e.Orderproductid).HasName("RDB$PRIMARY39");

            entity.ToTable("ORDERPRODUCT");

            entity.HasIndex(e => e.Order, "RDB$FOREIGN40");

            entity.HasIndex(e => e.Product, "RDB$FOREIGN41");

            entity.HasIndex(e => e.Orderproductid, "RDB$PRIMARY39").IsUnique();

            entity.Property(e => e.Orderproductid).HasColumnName("ORDERPRODUCTID");
            entity.Property(e => e.Order).HasColumnName("ORDER");
            entity.Property(e => e.Orderproductcount).HasColumnName("ORDERPRODUCTCOUNT");
            entity.Property(e => e.Product)
                .HasMaxLength(10)
                .HasColumnName("PRODUCT");

            entity.HasOne(d => d.OrderNavigation).WithMany(p => p.Orderproducts)
                .HasForeignKey(d => d.Order)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("INTEG_44");

            entity.HasOne(d => d.ProductNavigation).WithMany(p => p.Orderproducts)
                .HasForeignKey(d => d.Product)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("INTEG_45");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Productarticul).HasName("RDB$PRIMARY23");

            entity.ToTable("PRODUCT");

            entity.HasIndex(e => e.Supplier, "RDB$FOREIGN24");

            entity.HasIndex(e => e.Manufacturer, "RDB$FOREIGN25");

            entity.HasIndex(e => e.Category, "RDB$FOREIGN26");

            entity.HasIndex(e => e.Productarticul, "RDB$PRIMARY23").IsUnique();

            entity.Property(e => e.Productarticul)
                .HasMaxLength(30)
                .HasColumnName("PRODUCTARTICUL");
            entity.Property(e => e.Category).HasColumnName("CATEGORY");
            entity.Property(e => e.Countinstock).HasColumnName("COUNTINSTOCK");
            entity.Property(e => e.Description)
                .HasMaxLength(2000)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Discount).HasColumnName("DISCOUNT");
            entity.Property(e => e.Manufacturer).HasColumnName("MANUFACTURER");
            entity.Property(e => e.Photopath)
                .HasMaxLength(200)
                .HasColumnName("PHOTOPATH");
            entity.Property(e => e.Productname)
                .HasMaxLength(300)
                .HasColumnName("PRODUCTNAME");
            entity.Property(e => e.Productprice)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("PRODUCTPRICE");
            entity.Property(e => e.Productunit)
                .HasMaxLength(100)
                .HasColumnName("PRODUCTUNIT");
            entity.Property(e => e.Supplier).HasColumnName("SUPPLIER");

            entity.HasOne(d => d.CategoryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Category)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_28");

            entity.HasOne(d => d.ManufacturerNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Manufacturer)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_27");

            entity.HasOne(d => d.SupplierNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Supplier)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_26");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Roleid).HasName("RDB$PRIMARY27");

            entity.ToTable("ROLE");

            entity.HasIndex(e => e.Roleid, "RDB$PRIMARY27").IsUnique();

            entity.Property(e => e.Roleid).HasColumnName("ROLEID");
            entity.Property(e => e.Rolename)
                .HasMaxLength(50)
                .HasColumnName("ROLENAME");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Statusid).HasName("RDB$PRIMARY30");

            entity.ToTable("STATUS");

            entity.HasIndex(e => e.Statusid, "RDB$PRIMARY30").IsUnique();

            entity.Property(e => e.Statusid).HasColumnName("STATUSID");
            entity.Property(e => e.Statusname)
                .HasMaxLength(50)
                .HasColumnName("STATUSNAME");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Supplierid).HasName("RDB$PRIMARY22");

            entity.ToTable("SUPPLIER");

            entity.HasIndex(e => e.Supplierid, "RDB$PRIMARY22").IsUnique();

            entity.Property(e => e.Supplierid).HasColumnName("SUPPLIERID");
            entity.Property(e => e.Suppliername)
                .HasMaxLength(100)
                .HasColumnName("SUPPLIERNAME");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("RDB$PRIMARY28");

            entity.ToTable("USER");

            entity.HasIndex(e => e.Role, "RDB$FOREIGN29");

            entity.HasIndex(e => e.Userid, "RDB$PRIMARY28").IsUnique();

            entity.Property(e => e.Userid).HasColumnName("USERID");
            entity.Property(e => e.Firstname)
                .HasMaxLength(50)
                .HasColumnName("FIRSTNAME");
            entity.Property(e => e.Lastname)
                .HasMaxLength(50)
                .HasColumnName("LASTNAME");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("LOGIN");
            entity.Property(e => e.Middlename)
                .HasMaxLength(50)
                .HasColumnName("MIDDLENAME");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Role).HasColumnName("ROLE");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_31");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
