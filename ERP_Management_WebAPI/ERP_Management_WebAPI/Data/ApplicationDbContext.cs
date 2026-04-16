using System;
using System.Collections.Generic;
using ERP_Management_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP_Management_WebAPI.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<POByProjectModel> POByProjectModels { get; set; }
    public virtual DbSet<MPRByProjectModel> MPRByProjectModels { get; set; }

    public virtual DbSet<LoginLog> LoginLogs { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialCategory> MaterialCategories { get; set; }

    public virtual DbSet<MaterialDetail> MaterialDetails { get; set; }

    public virtual DbSet<Module> Modules { get; set; }

    public virtual DbSet<MprDetail> MprDetails { get; set; }

    public virtual DbSet<MprDetailAudit> MprDetailAudits { get; set; }

    public virtual DbSet<MprHeader> MprHeaders { get; set; }

    public virtual DbSet<Origin> Origins { get; set; }

    public virtual DbSet<PermissionAuditLog> PermissionAuditLogs { get; set; }

    public virtual DbSet<PoDeliveryTracking> PoDeliveryTrackings { get; set; }

    public virtual DbSet<PoDetail> PoDetails { get; set; }

    public virtual DbSet<PoHead> PoHeads { get; set; }

    public virtual DbSet<PoPaymentHistory> PoPaymentHistories { get; set; }

    public virtual DbSet<PoPaymentSchedule> PoPaymentSchedules { get; set; }

    public virtual DbSet<PoPrintRequestHistory> PoPrintRequestHistories { get; set; }

    public virtual DbSet<PoReviseTransaction> PoReviseTransactions { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProjectInfo> ProjectInfos { get; set; }

    public virtual DbSet<RirDetail> RirDetails { get; set; }

    public virtual DbSet<RirHead> RirHeads { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleDetailedPermission> RoleDetailedPermissions { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<Standard> Standards { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierBankAccount> SupplierBankAccounts { get; set; }

    public virtual DbSet<SupplierCertificate> SupplierCertificates { get; set; }

    public virtual DbSet<SupplierContact> SupplierContacts { get; set; }

    public virtual DbSet<SuppliersAudit> SuppliersAudits { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDetailedPermission> UserDetailedPermissions { get; set; }

    public virtual DbSet<UserPermission> UserPermissions { get; set; }

    public virtual DbSet<VwMprFullInfo> VwMprFullInfos { get; set; }

    public virtual DbSet<VwPoFullInfo> VwPoFullInfos { get; set; }

    public virtual DbSet<VwPoPaymentSummary> VwPoPaymentSummaries { get; set; }

    public virtual DbSet<VwStockByWarehouse> VwStockByWarehouses { get; set; }

    public virtual DbSet<VwSupplierDebtSummary> VwSupplierDebtSummaries { get; set; }

    public virtual DbSet<VwSupplierFullInfo> VwSupplierFullInfos { get; set; }

    public virtual DbSet<VwUserEffectivePermission> VwUserEffectivePermissions { get; set; }

    public virtual DbSet<VwWarehouseStock> VwWarehouseStocks { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<WarehouseExport> WarehouseExports { get; set; }

    public virtual DbSet<WarehouseImport> WarehouseImports { get; set; }

    public virtual DbSet<WarehouseItem> WarehouseItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:dlhivietnam.database.windows.net,1433;Initial Catalog=MPR_Management;User ID=DLHI_Admin;Password=Hoangquyen@1905;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    //Scaffold-DbContext "Server=tcp:dlhivietnam.database.windows.net,1433;Initial Catalog=MPR_Management;User ID=DLHI_Admin;Password=Hoangquyen@1905;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context ApplicationDbContext -Force

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MPRByProjectModel>(entity =>
        {
            entity.HasNoKey();
            entity.ToView(null); // Nói với EF rằng đây không phải là bảng, đừng tạo bảng khi Migration
        });
        modelBuilder.Entity<POByProjectModel>(entity =>
        {
            entity.HasNoKey();
            entity.ToView(null); // Nói với EF rằng đây không phải là bảng, đừng tạo bảng khi Migration
        });

        modelBuilder.Entity<LoginLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Login_Lo__2D26E7AEC8A60C46");

            entity.ToTable("Login_Log");

            entity.Property(e => e.LogId).HasColumnName("Log_ID");
            entity.Property(e => e.FailReason)
                .HasMaxLength(200)
                .HasColumnName("Fail_Reason");
            entity.Property(e => e.IpNote)
                .HasMaxLength(100)
                .HasColumnName("IP_Note");
            entity.Property(e => e.IsSuccess)
                .HasDefaultValue(false)
                .HasColumnName("Is_Success");
            entity.Property(e => e.LoginTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Login_Time");
            entity.Property(e => e.UserId).HasColumnName("User_ID");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.LoginLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Login_Log__User___0A338187");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MaterialId).HasName("PK__Material__6BFE1D28B40CF223");

            entity.HasIndex(e => e.MaterialCode, "UQ__Material__047B7CDB8C39BBD8").IsUnique();

            entity.Property(e => e.MaterialId).HasColumnName("material_id");
            entity.Property(e => e.CatId).HasColumnName("cat_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("material_code");
            entity.Property(e => e.MaterialName)
                .HasMaxLength(255)
                .HasColumnName("material_name");
            entity.Property(e => e.Specifications).HasColumnName("specifications");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Cat).WithMany(p => p.Materials)
                .HasForeignKey(d => d.CatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Material_Category");
        });

        modelBuilder.Entity<MaterialCategory>(entity =>
        {
            entity.HasKey(e => e.CatId).HasName("PK__Material__DD5DDDBD4F96E465");

            entity.ToTable("Material_Categories");

            entity.Property(e => e.CatId).HasColumnName("cat_id");
            entity.Property(e => e.CatName)
                .HasMaxLength(100)
                .HasColumnName("cat_name");
        });

        modelBuilder.Entity<MaterialDetail>(entity =>
        {
            entity.HasKey(e => e.MaterialDetailId).HasName("PK__Material__3E48371DD8422642");

            entity.ToTable("Material_Detail");

            entity.Property(e => e.MaterialDetailId).HasColumnName("material_detail_id");
            entity.Property(e => e.ItemCodeExisted)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("item_code_existed");
            entity.Property(e => e.MaterialDetailCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("material_detail_code");
            entity.Property(e => e.MaterialDetailName)
                .HasMaxLength(100)
                .HasColumnName("material_detail_name");
            entity.Property(e => e.MaterialDetailNumber)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("material_detail_number");
        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("PK__Modules__1DE4E028BECD90DE");

            entity.HasIndex(e => e.ModuleCode, "UQ__Modules__4BE7616E8CD1A90A").IsUnique();

            entity.Property(e => e.ModuleId).HasColumnName("Module_ID");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(50)
                .HasColumnName("Module_Code");
            entity.Property(e => e.ModuleName)
                .HasMaxLength(100)
                .HasColumnName("Module_Name");
            entity.Property(e => e.SortOrder)
                .HasDefaultValue(0)
                .HasColumnName("Sort_Order");
        });

        modelBuilder.Entity<MprDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__MPR_Deta__473083311286B522");

            entity.ToTable("MPR_Details", tb => tb.HasTrigger("trg_MPR_Detail_Audit"));

            entity.Property(e => e.DetailId).HasColumnName("Detail_ID");
            entity.Property(e => e.CWidthMm).HasColumnName("C_Width_mm");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.DWebMm).HasColumnName("D_Web_mm");
            entity.Property(e => e.DepthMm).HasColumnName("Depth_mm");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DwgBoqReceiveDate).HasColumnName("DWG_BOQ_Receive_Date");
            entity.Property(e => e.EFlangeMm).HasColumnName("E_Flange_mm");
            entity.Property(e => e.FLengthMm).HasColumnName("F_Length_mm");
            entity.Property(e => e.IssueDate).HasColumnName("Issue_Date");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("item_name");
            entity.Property(e => e.ItemNo).HasColumnName("Item_No");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.MprId).HasColumnName("MPR_ID");
            entity.Property(e => e.MpsInfo)
                .HasMaxLength(100)
                .HasColumnName("MPS_Info");
            entity.Property(e => e.QtyPerSheet).HasColumnName("Qty_Per_Sheet");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Rev)
                .HasMaxLength(50)
                .HasColumnName("REV");
            entity.Property(e => e.ThicknessMm).HasColumnName("Thickness_mm");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.UsageLocation)
                .HasMaxLength(200)
                .HasColumnName("Usage_Location");
            entity.Property(e => e.WeightKg)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_kg");

            entity.HasOne(d => d.Mpr).WithMany(p => p.MprDetails)
                .HasForeignKey(d => d.MprId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MPR_Detai__MPR_I__3D5E1FD2");
        });

        modelBuilder.Entity<MprDetailAudit>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__MPR_Deta__EDBEC7592D4D59A7");

            entity.ToTable("MPR_Detail_Audit");

            entity.Property(e => e.AuditId).HasColumnName("Audit_ID");
            entity.Property(e => e.ActionType)
                .HasMaxLength(10)
                .HasColumnName("Action_Type");
            entity.Property(e => e.ChangedBy)
                .HasMaxLength(100)
                .HasColumnName("Changed_By");
            entity.Property(e => e.ChangedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Changed_Date");
            entity.Property(e => e.DepthMm)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Depth_mm");
            entity.Property(e => e.DetailId).HasColumnName("Detail_ID");
            entity.Property(e => e.FLengthMm)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("F_Length_mm");
            entity.Property(e => e.ItemName)
                .HasMaxLength(255)
                .HasColumnName("item_name");
            entity.Property(e => e.ItemNo)
                .HasMaxLength(50)
                .HasColumnName("Item_No");
            entity.Property(e => e.MprId).HasColumnName("MPR_ID");
            entity.Property(e => e.OldValueJson).HasColumnName("Old_Value_JSON");
            entity.Property(e => e.QtyPerSheet)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Qty_Per_Sheet");
            entity.Property(e => e.ThicknessMm)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Thickness_mm");
            entity.Property(e => e.WeightKg)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_kg");
        });

        modelBuilder.Entity<MprHeader>(entity =>
        {
            entity.HasKey(e => e.MprId).HasName("PK__MPR_Head__B904CAAD0D7CC706");

            entity.ToTable("MPR_Header");

            entity.HasIndex(e => e.MprNo, "UQ__MPR_Head__B9049DAECFD9F5DD").IsUnique();

            entity.Property(e => e.MprId).HasColumnName("MPR_ID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(100)
                .HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("Project_Code");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(200)
                .HasColumnName("Project_Name");
            entity.Property(e => e.Requestor).HasMaxLength(100);
            entity.Property(e => e.RequiredDate).HasColumnName("Required_Date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("New");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Amount");
        });

        modelBuilder.Entity<Origin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Origins__3213E83F5884B313");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<PermissionAuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Permissi__3214EC27CA0E12EB");

            entity.ToTable("Permission_Audit_Log");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ActionDetail)
                .HasMaxLength(500)
                .HasColumnName("Action_Detail");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Changed_At");
            entity.Property(e => e.ChangedBy)
                .HasMaxLength(100)
                .HasColumnName("Changed_By");
            entity.Property(e => e.UserId).HasColumnName("User_ID");
        });

        modelBuilder.Entity<PoDeliveryTracking>(entity =>
        {
            entity.HasKey(e => e.TrackId).HasName("PK__PO_Deliv__7A74F8C05ADD10F2");

            entity.ToTable("PO_DeliveryTracking");

            entity.Property(e => e.TrackId).HasColumnName("TrackID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Pono)
                .HasMaxLength(100)
                .HasColumnName("PONo");
            entity.Property(e => e.ReceiverNote).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
        });

        modelBuilder.Entity<PoDetail>(entity =>
        {
            entity.HasKey(e => e.PoDetailId).HasName("PK__PO_Detai__43C85995DFE59399");

            entity.ToTable("PO_Detail", tb =>
                {
                    tb.HasTrigger("trg_PO_Detail_Audit");
                    tb.HasTrigger("trg_PO_Detail_UpdateAmount");
                });

            entity.Property(e => e.PoDetailId).HasColumnName("PO_Detail_ID");
            entity.Property(e => e.Amount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Asize)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Bsize)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Csize)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryLocation).HasMaxLength(500);
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("item_name");
            entity.Property(e => e.ItemNo).HasColumnName("Item_No");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.MprDetailId).HasColumnName("MPR_Detail_ID");
            entity.Property(e => e.Mpsno)
                .HasMaxLength(100)
                .HasColumnName("MPSNo");
            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.Price)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.QtyPerSheet).HasColumnName("Qty_Per_Sheet");
            entity.Property(e => e.Received).HasDefaultValue(0);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.Vat)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("VAT");
            entity.Property(e => e.WeightKg)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_kg");

            entity.HasOne(d => d.MprDetail).WithMany(p => p.PoDetails)
                .HasForeignKey(d => d.MprDetailId)
                .HasConstraintName("FK_PO_Detail_MPR_Details");

            entity.HasOne(d => d.Po).WithMany(p => p.PoDetails)
                .HasForeignKey(d => d.PoId)
                .HasConstraintName("FK_PO_Detail_PO_Head");
        });

        modelBuilder.Entity<PoHead>(entity =>
        {
            entity.HasKey(e => e.PoId).HasName("PK__PO_head__5ECDB69D678C7758");

            entity.ToTable("PO_head");

            entity.HasIndex(e => e.Pono, "UQ__PO_head__5F02AA8685B060E3").IsUnique();

            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.Agreement).HasMaxLength(100);
            entity.Property(e => e.Approved).HasMaxLength(100);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.IsImported).HasColumnName("IS_Imported");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(100)
                .HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PaymentTerm)
                .HasMaxLength(200)
                .HasDefaultValue("")
                .HasColumnName("Payment_Term");
            entity.Property(e => e.PoDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("PO_Date");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.Prepared).HasMaxLength(100);
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(255)
                .HasColumnName("Project_Name");
            entity.Property(e => e.Reviewed).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("New");
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");
            entity.Property(e => e.TotalAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Amount");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);

            entity.HasOne(d => d.MprNoNavigation).WithMany(p => p.PoHeads)
                .HasPrincipalKey(p => p.MprNo)
                .HasForeignKey(d => d.MprNo)
                .HasConstraintName("FK_PO_Head_MPR_Header");
        });

        modelBuilder.Entity<PoPaymentHistory>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__PO_Payme__DA6C7FE1A51AC48D");

            entity.ToTable("PO_Payment_History");

            entity.HasIndex(e => e.PaymentDate, "IX_PayHist_Date");

            entity.HasIndex(e => e.PoId, "IX_PayHist_PO");

            entity.HasIndex(e => e.SupplierId, "IX_PayHist_Supp");

            entity.Property(e => e.PaymentId).HasColumnName("Payment_ID");
            entity.Property(e => e.AmountPaid)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Amount_Paid");
            entity.Property(e => e.BankName)
                .HasMaxLength(100)
                .HasColumnName("Bank_Name");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("VND");
            entity.Property(e => e.ExchangeRate)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Exchange_Rate");
            entity.Property(e => e.Notes).HasMaxLength(300);
            entity.Property(e => e.PaymentDate).HasColumnName("Payment_Date");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasDefaultValue("Chuyển khoản")
                .HasColumnName("Payment_Method");
            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.ScheduleId).HasColumnName("Schedule_ID");
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");
            entity.Property(e => e.TransactionNo)
                .HasMaxLength(100)
                .HasColumnName("Transaction_No");

            entity.HasOne(d => d.Po).WithMany(p => p.PoPaymentHistories)
                .HasForeignKey(d => d.PoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PO_Paymen__PO_ID__1B5E0D89");

            entity.HasOne(d => d.Schedule).WithMany(p => p.PoPaymentHistories)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK__PO_Paymen__Sched__1A69E950");
        });

        modelBuilder.Entity<PoPaymentSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__PO_Payme__8C4D3BBB6354E77A");

            entity.ToTable("PO_Payment_Schedule");

            entity.HasIndex(e => e.PoId, "IX_PaySched_PO");

            entity.Property(e => e.ScheduleId).HasColumnName("Schedule_ID");
            entity.Property(e => e.AmountPlan)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Amount_Plan");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.DeliveryRef)
                .HasMaxLength(100)
                .HasColumnName("Delivery_Ref");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.DotTt)
                .HasDefaultValue(1)
                .HasColumnName("Dot_TT");
            entity.Property(e => e.DueDate).HasColumnName("Due_Date");
            entity.Property(e => e.PayMethod)
                .HasMaxLength(50)
                .HasDefaultValue("Full")
                .HasColumnName("Pay_Method");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(50)
                .HasDefaultValue("Chuyển khoản")
                .HasColumnName("Payment_Type");
            entity.Property(e => e.PercentTt)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("Percent_TT");
            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Chưa TT");

            entity.HasOne(d => d.Po).WithMany(p => p.PoPaymentSchedules)
                .HasForeignKey(d => d.PoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PO_Paymen__PO_ID__11D4A34F");
        });

        modelBuilder.Entity<PoPrintRequestHistory>(entity =>
        {
            entity.HasKey(e => e.PrintId).HasName("PK__PO_Print__7A32169E09FE54F2");

            entity.ToTable("PO_PrintRequestHistory");

            entity.HasIndex(e => e.PrintedDate, "IX_PrintRequestHistory_Date");

            entity.HasIndex(e => e.Pono, "IX_PrintRequestHistory_PONo");

            entity.Property(e => e.PrintId).HasColumnName("Print_ID");
            entity.Property(e => e.AmountNet)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Amount_Net");
            entity.Property(e => e.AmountTotal)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Amount_Total");
            entity.Property(e => e.AmountVat)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Amount_VAT");
            entity.Property(e => e.DotLabel)
                .HasMaxLength(10)
                .HasColumnName("Dot_Label");
            entity.Property(e => e.DotTt).HasColumnName("Dot_TT");
            entity.Property(e => e.Pono)
                .HasMaxLength(100)
                .HasColumnName("PONo");
            entity.Property(e => e.PrintedBy)
                .HasMaxLength(100)
                .HasColumnName("Printed_By");
            entity.Property(e => e.PrintedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Printed_Date");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(200)
                .HasColumnName("Project_Name");
            entity.Property(e => e.SupplierShort)
                .HasMaxLength(100)
                .HasColumnName("Supplier_Short");
        });

        modelBuilder.Entity<PoReviseTransaction>(entity =>
        {
            entity.HasKey(e => e.PoTransId).HasName("PK__PO_Revis__4CE3DA512BAA5AD8");

            entity.ToTable("PO_Revise_Transactions");

            entity.Property(e => e.PoTransId).HasColumnName("po_trans_id");
            entity.Property(e => e.ColumnNameChange)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("column_name_change");
            entity.Property(e => e.ItemNo).HasColumnName("item_no");
            entity.Property(e => e.NewValue)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("new_value");
            entity.Property(e => e.OldJsonValue).HasColumnName("old_json_value");
            entity.Property(e => e.OldValue)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("old_value");
            entity.Property(e => e.PoId).HasColumnName("po_id");
            entity.Property(e => e.TransDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("trans_date");

            entity.HasOne(d => d.Po).WithMany(p => p.PoReviseTransactions)
                .HasForeignKey(d => d.PoId)
                .HasConstraintName("FK_PO_Transaction_PO");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Products__3213E83FBDD33681");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AThinkness)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("a_thinkness");
            entity.Property(e => e.BDepth)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("b_depth");
            entity.Property(e => e.CWitdth)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("c_witdth");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.DWeb)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("d_web");
            entity.Property(e => e.Des2)
                .HasMaxLength(50)
                .HasColumnName("des_2");
            entity.Property(e => e.EFlag)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("e_flag");
            entity.Property(e => e.FLength)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_length");
            entity.Property(e => e.GWeight)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("g_weight");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Picture).HasColumnName("picture");
            entity.Property(e => e.PictureLink)
                .HasMaxLength(200)
                .HasColumnName("picture_link");
            entity.Property(e => e.ProdMaterialCateId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("prod_material_cate_id");
            entity.Property(e => e.ProdMaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prod_material_code");
            entity.Property(e => e.ProdMaterialDetailId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("prod_material_detail_id");
            entity.Property(e => e.ProdMaterialId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("prod_material_id");
            entity.Property(e => e.ProdOriginId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("prod_origin_id");
            entity.Property(e => e.ProdStandardId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("prod_standard_id");
            entity.Property(e => e.UsedNote)
                .HasMaxLength(100)
                .HasColumnName("used_note");
        });

        modelBuilder.Entity<ProjectInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProjectI__3214EC07539761C0");

            entity.ToTable("ProjectInfo");

            entity.HasIndex(e => e.ProjectCode, "UQ__ProjectI__2F3A49484A1194A5").IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Customer).HasMaxLength(255);
            entity.Property(e => e.DeliveryNoteLink)
                .HasMaxLength(500)
                .HasColumnName("DeliveryNote_Link");
            entity.Property(e => e.InvLink)
                .HasMaxLength(500)
                .HasColumnName("INV_Link");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.MprLink)
                .HasMaxLength(500)
                .HasColumnName("MPR_link");
            entity.Property(e => e.Mprcode)
                .HasMaxLength(100)
                .HasColumnName("MPRCode");
            entity.Property(e => e.Pjbudget)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PJBudget");
            entity.Property(e => e.Pjweight)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PJWeight");
            entity.Property(e => e.PnkLink).HasColumnName("PNK_LINK");
            entity.Property(e => e.PoLink)
                .HasMaxLength(500)
                .HasColumnName("PO_Link");
            entity.Property(e => e.Pocode)
                .HasMaxLength(50)
                .HasColumnName("POCode");
            entity.Property(e => e.ProjectCode).HasMaxLength(50);
            entity.Property(e => e.ProjectName).HasMaxLength(255);
            entity.Property(e => e.RirLink)
                .HasMaxLength(500)
                .HasColumnName("RIR_link");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Hoạt động");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);
        });

        modelBuilder.Entity<RirDetail>(entity =>
        {
            entity.HasKey(e => e.RirDetailId).HasName("PK__RIR_deta__4DE75183DB9E5476");

            entity.ToTable("RIR_detail");

            entity.Property(e => e.RirDetailId).HasColumnName("RIR_Detail_ID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Heatno).HasMaxLength(100);
            entity.Property(e => e.IdCode)
                .HasMaxLength(100)
                .HasColumnName("ID_Code");
            entity.Property(e => e.InspectResult)
                .HasMaxLength(20)
                .HasColumnName("Inspect_Result");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("item_name");
            entity.Property(e => e.ItemNo).HasColumnName("Item_No");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.Mtrno)
                .HasMaxLength(100)
                .HasColumnName("MTRno");
            entity.Property(e => e.PoDetailId).HasColumnName("PO_Detail_ID");
            entity.Property(e => e.QtyPerSheet).HasColumnName("Qty_Per_Sheet");
            entity.Property(e => e.QtyReceived)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Qty_Received");
            entity.Property(e => e.QtyRequired)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Qty_Required");
            entity.Property(e => e.RirId).HasColumnName("RIR_ID");
            entity.Property(e => e.Size).HasMaxLength(100);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Updated_Date");

            entity.HasOne(d => d.Rir).WithMany(p => p.RirDetails)
                .HasForeignKey(d => d.RirId)
                .HasConstraintName("FK_RIR_detail_RIR_head");
        });

        modelBuilder.Entity<RirHead>(entity =>
        {
            entity.HasKey(e => e.RirId).HasName("PK__RIR_head__2756AFDA9B5AEDD1");

            entity.ToTable("RIR_head");

            entity.HasIndex(e => e.RirNo, "UQ__RIR_head__2755744867DE907E").IsUnique();

            entity.Property(e => e.RirId).HasColumnName("RIR_ID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Customer).HasMaxLength(255);
            entity.Property(e => e.IssueDate).HasColumnName("Issue_Date");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(100)
                .HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(255)
                .HasColumnName("Project_Name");
            entity.Property(e => e.RirNo)
                .HasMaxLength(50)
                .HasColumnName("RIR_No");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ kiểm tra");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__D80AB49B427DFA5E");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__035DB749AF3EE5EB").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("Role_ID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("Is_Active");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("Role_Name");
        });

        modelBuilder.Entity<RoleDetailedPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role_Det__3214EC277B328270");

            entity.ToTable("Role_Detailed_Permissions");

            entity.HasIndex(e => new { e.RoleId, e.ModuleCode, e.ActionName }, "UQ__Role_Det__2E63468301ECC324").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ActionName)
                .HasMaxLength(100)
                .HasColumnName("Action_Name");
            entity.Property(e => e.IsGranted).HasColumnName("Is_Granted");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(50)
                .HasColumnName("Module_Code");
            entity.Property(e => e.RoleId).HasColumnName("Role_ID");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.RpId).HasName("PK__Role_Per__850C7721D2E99379");

            entity.ToTable("Role_Permissions");

            entity.HasIndex(e => new { e.RoleId, e.ModuleId }, "UQ_Role_Module").IsUnique();

            entity.Property(e => e.RpId).HasColumnName("RP_ID");
            entity.Property(e => e.CanCreate)
                .HasDefaultValue(false)
                .HasColumnName("Can_Create");
            entity.Property(e => e.CanDelete)
                .HasDefaultValue(false)
                .HasColumnName("Can_Delete");
            entity.Property(e => e.CanEdit)
                .HasDefaultValue(false)
                .HasColumnName("Can_Edit");
            entity.Property(e => e.CanExport)
                .HasDefaultValue(false)
                .HasColumnName("Can_Export");
            entity.Property(e => e.CanView)
                .HasDefaultValue(false)
                .HasColumnName("Can_View");
            entity.Property(e => e.ModuleId).HasColumnName("Module_ID");
            entity.Property(e => e.RoleId).HasColumnName("Role_ID");

            entity.HasOne(d => d.Module).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.ModuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Role_Perm__Modul__725BF7F6");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Role_Perm__Role___7167D3BD");
        });

        modelBuilder.Entity<Standard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Standard__3213E83F02D1B147");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(225)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__83918D9833C677A3");

            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");
            entity.Property(e => e.BankAccount)
                .HasMaxLength(100)
                .HasColumnName("Bank_Account");
            entity.Property(e => e.BankName)
                .HasMaxLength(255)
                .HasColumnName("Bank_Name");
            entity.Property(e => e.Cert).HasMaxLength(255);
            entity.Property(e => e.CompanyAddress)
                .HasMaxLength(500)
                .HasColumnName("Company_Address");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(255)
                .HasColumnName("Company_Name");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(200)
                .HasColumnName("Contact_Person");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(50)
                .HasColumnName("Contact_Phone");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(100)
                .HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.ShortName)
                .HasMaxLength(100)
                .HasColumnName("Short_Name");
            entity.Property(e => e.SupplierType)
                .HasMaxLength(100)
                .HasColumnName("Supplier_Type");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(50)
                .HasColumnName("Tax_Code");
            entity.Property(e => e.Website).HasMaxLength(255);
        });

        modelBuilder.Entity<SupplierBankAccount>(entity =>
        {
            entity.HasKey(e => e.BankAccountId).HasName("PK__Supplier__F13071013716FF4B");

            entity.ToTable("Supplier_Bank_Accounts");

            entity.Property(e => e.BankAccountId).HasColumnName("BankAccount_ID");
            entity.Property(e => e.AccountHolder)
                .HasMaxLength(200)
                .HasColumnName("Account_Holder");
            entity.Property(e => e.BankAccount)
                .HasMaxLength(100)
                .HasColumnName("Bank_Account");
            entity.Property(e => e.BankBranch)
                .HasMaxLength(255)
                .HasColumnName("Bank_Branch");
            entity.Property(e => e.BankName)
                .HasMaxLength(255)
                .HasColumnName("Bank_Name");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("VND");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsPrimary).HasDefaultValue(false);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierBankAccounts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Supplier___Suppl__2BFE89A6");
        });

        modelBuilder.Entity<SupplierCertificate>(entity =>
        {
            entity.HasKey(e => e.CertId).HasName("PK__Supplier__39D7380BFCCBDE48");

            entity.ToTable("Supplier_Certificates");

            entity.Property(e => e.CertId).HasColumnName("Cert_ID");
            entity.Property(e => e.CertFilePath)
                .HasMaxLength(500)
                .HasColumnName("Cert_File_Path");
            entity.Property(e => e.CertName)
                .HasMaxLength(255)
                .HasColumnName("Cert_Name");
            entity.Property(e => e.CertNumber)
                .HasMaxLength(100)
                .HasColumnName("Cert_Number");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.ExpiryDate).HasColumnName("Expiry_Date");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IssueDate).HasColumnName("Issue_Date");
            entity.Property(e => e.IssuedBy)
                .HasMaxLength(255)
                .HasColumnName("Issued_By");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierCertificates)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Supplier___Suppl__2CF2ADDF");
        });

        modelBuilder.Entity<SupplierContact>(entity =>
        {
            entity.HasKey(e => e.ContactId).HasName("PK__Supplier__82ACC1CD61778850");

            entity.ToTable("Supplier_Contacts");

            entity.Property(e => e.ContactId).HasColumnName("Contact_ID");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(200)
                .HasColumnName("Contact_Person");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsPrimary).HasDefaultValue(false);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Position).HasMaxLength(100);
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierContacts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Supplier___Suppl__2DE6D218");
        });

        modelBuilder.Entity<SuppliersAudit>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__Supplier__EDBEC759CA18B017");

            entity.ToTable("Suppliers_Audit");

            entity.Property(e => e.AuditId).HasColumnName("Audit_ID");
            entity.Property(e => e.ActionType)
                .HasMaxLength(50)
                .HasColumnName("Action_Type");
            entity.Property(e => e.ChangedBy)
                .HasMaxLength(100)
                .HasColumnName("Changed_By");
            entity.Property(e => e.ChangedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Changed_Date");
            entity.Property(e => e.NewValue).HasColumnName("New_Value");
            entity.Property(e => e.OldValue).HasColumnName("Old_Value");
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SuppliersAudits)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK__Suppliers__Suppl__2EDAF651");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Units__3213E83F2AFF19FD");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("unit_price");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__206D9190FE48AA29");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4A01238E9").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("User_ID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("Full_Name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("Is_Active");
            entity.Property(e => e.LastLogin)
                .HasColumnType("datetime")
                .HasColumnName("Last_Login");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(50)
                .HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");
            entity.Property(e => e.MustChangePassword)
                .HasDefaultValue(false)
                .HasColumnName("Must_Change_Password");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(256)
                .HasColumnName("Password_Hash");
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.RoleId).HasColumnName("Role_ID");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__Role_ID__7AF13DF7");
        });

        modelBuilder.Entity<UserDetailedPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User_Det__3214EC27D1E5F1F4");

            entity.ToTable("User_Detailed_Permissions");

            entity.HasIndex(e => new { e.UserId, e.ModuleCode, e.ActionName }, "UQ__User_Det__D6046388606D630B").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ActionName)
                .HasMaxLength(100)
                .HasColumnName("Action_Name");
            entity.Property(e => e.IsGranted).HasColumnName("Is_Granted");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(50)
                .HasColumnName("Module_Code");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Updated_At");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100)
                .HasColumnName("Updated_By");
            entity.Property(e => e.UserId).HasColumnName("User_ID");
        });

        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(e => e.UpId).HasName("PK__User_Per__86DC95D036ECF69C");

            entity.ToTable("User_Permissions");

            entity.HasIndex(e => new { e.UserId, e.ModuleId }, "UQ_User_Module").IsUnique();

            entity.Property(e => e.UpId).HasColumnName("UP_ID");
            entity.Property(e => e.CanCreate)
                .HasDefaultValue(false)
                .HasColumnName("Can_Create");
            entity.Property(e => e.CanDelete)
                .HasDefaultValue(false)
                .HasColumnName("Can_Delete");
            entity.Property(e => e.CanEdit)
                .HasDefaultValue(false)
                .HasColumnName("Can_Edit");
            entity.Property(e => e.CanExport)
                .HasDefaultValue(false)
                .HasColumnName("Can_Export");
            entity.Property(e => e.CanView)
                .HasDefaultValue(false)
                .HasColumnName("Can_View");
            entity.Property(e => e.ModuleId).HasColumnName("Module_ID");
            entity.Property(e => e.UserId).HasColumnName("User_ID");

            entity.HasOne(d => d.Module).WithMany(p => p.UserPermissions)
                .HasForeignKey(d => d.ModuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_Perm__Modul__02925FBF");

            entity.HasOne(d => d.User).WithMany(p => p.UserPermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_Perm__User___019E3B86");
        });

        modelBuilder.Entity<VwMprFullInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_MPR_Full_Info");

            entity.Property(e => e.CWidthMm).HasColumnName("C_Width_mm");
            entity.Property(e => e.DWebMm).HasColumnName("D_Web_mm");
            entity.Property(e => e.DepthMm).HasColumnName("Depth_mm");
            entity.Property(e => e.EFlangeMm).HasColumnName("E_Flange_mm");
            entity.Property(e => e.FLengthMm).HasColumnName("F_Length_mm");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("item_name");
            entity.Property(e => e.ItemNo).HasColumnName("Item_No");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(200)
                .HasColumnName("Project_Name");
            entity.Property(e => e.QtyPerSheet).HasColumnName("Qty_Per_Sheet");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Requestor).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.ThicknessMm).HasColumnName("Thickness_mm");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.WeightKg).HasColumnName("Weight_kg");
        });

        modelBuilder.Entity<VwPoFullInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_PO_FullInfo");

            entity.Property(e => e.Agreement).HasMaxLength(100);
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Approved).HasMaxLength(100);
            entity.Property(e => e.Asize).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Bsize).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Csize).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeliveryLocation).HasMaxLength(500);
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("item_name");
            entity.Property(e => e.ItemNo).HasColumnName("Item_No");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.Mpsno)
                .HasMaxLength(100)
                .HasColumnName("MPSNo");
            entity.Property(e => e.PoDate).HasColumnName("PO_Date");
            entity.Property(e => e.PoDetailId).HasColumnName("PO_Detail_ID");
            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.Prepared).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(255)
                .HasColumnName("Project_Name");
            entity.Property(e => e.QtyPerSheet).HasColumnName("Qty_Per_Sheet");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Reviewed).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Amount");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.Vat)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("VAT");
            entity.Property(e => e.WeightKg)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_kg");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);
        });

        modelBuilder.Entity<VwPoPaymentSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_PO_Payment_Summary");

            entity.Property(e => e.AmountRemaining)
                .HasColumnType("decimal(38, 0)")
                .HasColumnName("Amount_Remaining");
            entity.Property(e => e.DoneDots).HasColumnName("Done_Dots");
            entity.Property(e => e.IsOverdue).HasColumnName("Is_Overdue");
            entity.Property(e => e.LastPaymentDate).HasColumnName("Last_Payment_Date");
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.NextDueDate).HasColumnName("Next_Due_Date");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(8)
                .HasColumnName("Payment_Status");
            entity.Property(e => e.PercentPaid)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("Percent_Paid");
            entity.Property(e => e.PoDate).HasColumnName("PO_Date");
            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(255)
                .HasColumnName("Project_Name");
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(255)
                .HasColumnName("Supplier_Name");
            entity.Property(e => e.SupplierShort)
                .HasMaxLength(100)
                .HasColumnName("Supplier_Short");
            entity.Property(e => e.TotalDots).HasColumnName("Total_Dots");
            entity.Property(e => e.TotalPaid)
                .HasColumnType("decimal(38, 0)")
                .HasColumnName("Total_Paid");
            entity.Property(e => e.TotalPlan)
                .HasColumnType("decimal(38, 0)")
                .HasColumnName("Total_Plan");
            entity.Property(e => e.TotalPoAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_PO_Amount");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);
        });

        modelBuilder.Entity<VwStockByWarehouse>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Stock_By_Warehouse");

            entity.Property(e => e.Heatno).HasMaxLength(100);
            entity.Property(e => e.IdCode)
                .HasMaxLength(100)
                .HasColumnName("ID_Code");
            entity.Property(e => e.ImportDate).HasColumnName("Import_Date");
            entity.Property(e => e.ImportId).HasColumnName("Import_ID");
            entity.Property(e => e.ImportNo)
                .HasMaxLength(50)
                .HasColumnName("Import_No");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("Item_Name");
            entity.Property(e => e.Manager).HasMaxLength(100);
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.Mtrno)
                .HasMaxLength(100)
                .HasColumnName("MTRno");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("Project_Code");
            entity.Property(e => e.QtyExported)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Qty_Exported");
            entity.Property(e => e.QtyImport)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Qty_Import");
            entity.Property(e => e.QtyStock)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Qty_Stock");
            entity.Property(e => e.Size).HasMaxLength(200);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(100)
                .HasColumnName("Warehouse_Code");
            entity.Property(e => e.WarehouseId).HasColumnName("Warehouse_ID");
            entity.Property(e => e.WarehouseName)
                .HasMaxLength(255)
                .HasColumnName("Warehouse_Name");
            entity.Property(e => e.WarehouseType)
                .HasMaxLength(50)
                .HasColumnName("Warehouse_Type");
            entity.Property(e => e.WeightExported)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Weight_Exported");
            entity.Property(e => e.WeightImport)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_Import");
            entity.Property(e => e.WeightStock)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Weight_Stock");
        });

        modelBuilder.Entity<VwSupplierDebtSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Supplier_Debt_Summary");

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.OverduePoCount).HasColumnName("Overdue_PO_Count");
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(255)
                .HasColumnName("Supplier_Name");
            entity.Property(e => e.SupplierShort)
                .HasMaxLength(100)
                .HasColumnName("Supplier_Short");
            entity.Property(e => e.TotalDebt)
                .HasColumnType("decimal(38, 0)")
                .HasColumnName("Total_Debt");
            entity.Property(e => e.TotalPaid)
                .HasColumnType("decimal(38, 0)")
                .HasColumnName("Total_Paid");
            entity.Property(e => e.TotalPo).HasColumnName("Total_PO");
            entity.Property(e => e.TotalPoValue)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Total_PO_Value");
        });

        modelBuilder.Entity<VwSupplierFullInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Supplier_FullInfo");

            entity.Property(e => e.BankAccount)
                .HasMaxLength(100)
                .HasColumnName("Bank_Account");
            entity.Property(e => e.BankName)
                .HasMaxLength(255)
                .HasColumnName("Bank_Name");
            entity.Property(e => e.Cert).HasMaxLength(255);
            entity.Property(e => e.CompanyAddress)
                .HasMaxLength(500)
                .HasColumnName("Company_Address");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(255)
                .HasColumnName("Company_Name");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(200)
                .HasColumnName("Contact_Person");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(50)
                .HasColumnName("Contact_Phone");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.ShortName)
                .HasMaxLength(100)
                .HasColumnName("Short_Name");
            entity.Property(e => e.SupplierId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Supplier_ID");
            entity.Property(e => e.SupplierType)
                .HasMaxLength(100)
                .HasColumnName("Supplier_Type");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(50)
                .HasColumnName("Tax_Code");
            entity.Property(e => e.TotalBankAccounts).HasColumnName("Total_Bank_Accounts");
            entity.Property(e => e.TotalCertificates).HasColumnName("Total_Certificates");
            entity.Property(e => e.TotalContacts).HasColumnName("Total_Contacts");
            entity.Property(e => e.Website).HasMaxLength(255);
        });

        modelBuilder.Entity<VwUserEffectivePermission>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_User_Effective_Permissions");

            entity.Property(e => e.CanCreate).HasColumnName("Can_Create");
            entity.Property(e => e.CanDelete).HasColumnName("Can_Delete");
            entity.Property(e => e.CanEdit).HasColumnName("Can_Edit");
            entity.Property(e => e.CanExport).HasColumnName("Can_Export");
            entity.Property(e => e.CanView).HasColumnName("Can_View");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("Full_Name");
            entity.Property(e => e.IsCustomOverride).HasColumnName("Is_Custom_Override");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(50)
                .HasColumnName("Module_Code");
            entity.Property(e => e.ModuleId).HasColumnName("Module_ID");
            entity.Property(e => e.ModuleName)
                .HasMaxLength(100)
                .HasColumnName("Module_Name");
            entity.Property(e => e.RoleId).HasColumnName("Role_ID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("Role_Name");
            entity.Property(e => e.UserId).HasColumnName("User_ID");
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<VwWarehouseStock>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Warehouse_Stock");

            entity.Property(e => e.Heatno).HasMaxLength(100);
            entity.Property(e => e.IdCode)
                .HasMaxLength(100)
                .HasColumnName("ID_Code");
            entity.Property(e => e.ImportDate).HasColumnName("Import_Date");
            entity.Property(e => e.ImportId).HasColumnName("Import_ID");
            entity.Property(e => e.ImportNo)
                .HasMaxLength(50)
                .HasColumnName("Import_No");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("Item_Name");
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.MprNo)
                .HasMaxLength(50)
                .HasColumnName("MPR_No");
            entity.Property(e => e.Mtrno)
                .HasMaxLength(100)
                .HasColumnName("MTRno");
            entity.Property(e => e.PoDate).HasColumnName("PO_Date");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("Project_Code");
            entity.Property(e => e.QtyExported)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Qty_Exported");
            entity.Property(e => e.QtyImport)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Qty_Import");
            entity.Property(e => e.QtyStock)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Qty_Stock");
            entity.Property(e => e.Size).HasMaxLength(200);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.WeightExported)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Weight_Exported");
            entity.Property(e => e.WeightImport)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_Import");
            entity.Property(e => e.WeightStock)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Weight_Stock");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.WarehouseId).HasName("PK__Warehous__3D90D0348A697A61");

            entity.HasIndex(e => e.ProjectCode, "IX_Warehouses_ProjectCode");

            entity.HasIndex(e => e.WarehouseType, "IX_Warehouses_Type");

            entity.HasIndex(e => e.WarehouseCode, "UQ__Warehous__04FAB6E550F8BC1F").IsUnique();

            entity.Property(e => e.WarehouseId).HasColumnName("Warehouse_ID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.DeptAbbr)
                .HasMaxLength(50)
                .HasColumnName("Dept_Abbr");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Manager).HasMaxLength(100);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(100)
                .HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("Project_Code");
            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(100)
                .HasColumnName("Warehouse_Code");
            entity.Property(e => e.WarehouseName)
                .HasMaxLength(255)
                .HasColumnName("Warehouse_Name");
            entity.Property(e => e.WarehouseType)
                .HasMaxLength(50)
                .HasColumnName("Warehouse_Type");
        });

        modelBuilder.Entity<WarehouseExport>(entity =>
        {
            entity.HasKey(e => e.ExportId).HasName("PK__Warehous__A52FB9F8D40ABE6E");

            entity.ToTable("Warehouse_Export");

            entity.Property(e => e.ExportId).HasColumnName("Export_ID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.ExportDate).HasColumnName("Export_Date");
            entity.Property(e => e.ExportNo)
                .HasMaxLength(50)
                .HasColumnName("Export_No");
            entity.Property(e => e.ExportTo)
                .HasMaxLength(200)
                .HasColumnName("Export_To");
            entity.Property(e => e.IdCode)
                .HasMaxLength(100)
                .HasColumnName("ID_Code");
            entity.Property(e => e.ImportId).HasColumnName("Import_ID");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("Item_Name");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("Project_Code");
            entity.Property(e => e.Purpose).HasMaxLength(300);
            entity.Property(e => e.QtyExport)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Qty_Export");
            entity.Property(e => e.Size).HasMaxLength(200);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.WarehouseId).HasColumnName("Warehouse_ID");
            entity.Property(e => e.WeightKg)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_kg");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);

            entity.HasOne(d => d.Warehouse).WithMany(p => p.WarehouseExports)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("FK__Warehouse__Wareh__4865BE2A");
        });

        modelBuilder.Entity<WarehouseImport>(entity =>
        {
            entity.HasKey(e => e.ImportId).HasName("PK__Warehous__5DB5E4C91860E517");

            entity.ToTable("Warehouse_Import");

            entity.Property(e => e.ImportId).HasColumnName("Import_ID");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.Heatno).HasMaxLength(100);
            entity.Property(e => e.IdCode)
                .HasMaxLength(100)
                .HasColumnName("ID_Code");
            entity.Property(e => e.ImportDate).HasColumnName("Import_Date");
            entity.Property(e => e.ImportNo)
                .HasMaxLength(50)
                .HasColumnName("Import_No");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Item_Code");
            entity.Property(e => e.ItemId).HasColumnName("Item_ID");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("Item_Name");
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.Mtrno)
                .HasMaxLength(100)
                .HasColumnName("MTRno");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PoDetailId).HasColumnName("PO_Detail_ID");
            entity.Property(e => e.PoId).HasColumnName("PO_ID");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("Project_Code");
            entity.Property(e => e.QcCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("QC_Code");
            entity.Property(e => e.QcStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QC_Status");
            entity.Property(e => e.QtyImport)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Qty_Import");
            entity.Property(e => e.RirId).HasColumnName("RIR_ID");
            entity.Property(e => e.Size).HasMaxLength(200);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.WarehouseId).HasColumnName("Warehouse_ID");
            entity.Property(e => e.WeightKg)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Weight_kg");
            entity.Property(e => e.WorkorderNo).HasMaxLength(100);

            entity.HasOne(d => d.Po).WithMany(p => p.WarehouseImports)
                .HasForeignKey(d => d.PoId)
                .HasConstraintName("FK__Warehouse__PO_ID__27F8EE98");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.WarehouseImports)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("FK__Warehouse__Wareh__4959E263");
        });

        modelBuilder.Entity<WarehouseItem>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__Warehous__3FB50F946135C349");

            entity.ToTable("Warehouse_Items");

            entity.Property(e => e.ItemId).HasColumnName("Item_ID");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_Date");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ItemCode)
                .HasMaxLength(100)
                .HasColumnName("Item_Code");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .HasColumnName("Item_Name");
            entity.Property(e => e.Material).HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(200);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("UNIT");
            entity.Property(e => e.WeightPerUnit)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("Weight_Per_Unit");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
