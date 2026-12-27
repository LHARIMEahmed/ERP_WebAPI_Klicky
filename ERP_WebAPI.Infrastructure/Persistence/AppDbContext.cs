using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Contacts;
using ERP_WebAPI.Domain.Entites.Core;
using ERP_WebAPI.Domain.Entites.CRM;
using ERP_WebAPI.Domain.Entites.Expenses;
using ERP_WebAPI.Domain.Entites.HR;
using ERP_WebAPI.Domain.Entites.Import;
using ERP_WebAPI.Domain.Entites.Inventory;
using ERP_WebAPI.Domain.Entites.Products;
using ERP_WebAPI.Domain.Entites.Purchase;
using ERP_WebAPI.Domain.Entites.Sales;
using ERP_WebAPI.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERP_WebAPI.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>,Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<Branche> Branches => Set<Branche>();
    public DbSet<Domain.Entites.Core.DocumentSequence> DocumentSequences => Set<Domain.Entites.Core.DocumentSequence>();
    public DbSet<Entreprise> Entreprises => Set<Entreprise>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<ModuleEntreprise> ModuleEntreprises => Set<ModuleEntreprise>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeDocument> EmployeeDocuments => Set<EmployeeDocument>();
    public DbSet<Departement> Departements => Set<Departement>();
    public DbSet<Position> JobPositions => Set<Position>();
    public DbSet<EmployeeLeave> EmployeeLeaveRequests => Set<EmployeeLeave>();
    public DbSet<LeaveAttachment> LeaveAttachments => Set<LeaveAttachment>();
    public DbSet<Payroll> Payrolls => Set<Payroll>();
    public DbSet<PayrollDetail> PayrollDetails => Set<PayrollDetail>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<SalesInvoiceLine> SalesInvoiceLines => Set<SalesInvoiceLine>();
    public DbSet<SalesDelivery> SalesDeliveries => Set<SalesDelivery>();
    public DbSet<SalesDeliveryLine> SalesDeliveryLines => Set<SalesDeliveryLine>();
    public DbSet<SalesReceipt> SalesReceipts => Set<SalesReceipt>();
    public DbSet<SalesReceiptAllocation> SalesReceiptAllocations => Set<SalesReceiptAllocation>();
    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();
    public DbSet<SalesReturnLine> SalesReturnLines => Set<SalesReturnLine>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<InventoryDocument> InventoryDocuments => Set<InventoryDocument>();
    public DbSet<InventoryDocumentLine> InventoryDocumentLines => Set<InventoryDocumentLine>();
    public DbSet<Domain.Entites.Purchase.DocumentSequence> PurchasingDocumentSequences => Set<Domain.Entites.Purchase.DocumentSequence>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();
    public DbSet<PurchaseInvoiceLine> PurchaseInvoiceLines => Set<PurchaseInvoiceLine>();
    public DbSet<PurchaseReturn> PurchaseReturns => Set<PurchaseReturn>();
    public DbSet<PurchaseReturnLine> PurchaseReturnLines => Set<PurchaseReturnLine>();
    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();
    public DbSet<SupplierPaymentAllocation> SupplierPaymentAllocations => Set<SupplierPaymentAllocation>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();
    public DbSet<ImportJobResult> ImportJobResults => Set<ImportJobResult>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );

        modelBuilder.HasSequence<int>("SalesInvoiceSeq")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.HasSequence<int>("SalesDeliverySeq")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.HasSequence<int>("SalesReceiptSeq")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.HasSequence<int>("SalesReturnSeq")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.HasSequence<int>("InventoryDocumentSeq")
            .StartsAt(1)
            .IncrementsBy(1);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(EntiteAuditable).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(EntiteAuditable.RowVersion))
                    .IsRowVersion();
            }
        }
        }
}
