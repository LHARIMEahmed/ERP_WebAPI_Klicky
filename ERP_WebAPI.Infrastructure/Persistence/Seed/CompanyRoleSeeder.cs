using System;
using System.Security.Claims;
using ERP_WebAPI.Application.Authorization;
using Microsoft.AspNetCore.Identity;
namespace ERP_WebAPI.Infrastructure.Persistence.Seed;

public static class CompanyRoleSeeder
{
    private const string PermissionClaimType = Permissions.ClaimType;

    public static readonly Dictionary<string, string[]> DefaultRolePermissions = new()
    {
        ["Owner"] = new string[]
        {
            // Core
            Permissions.Core.Companies.Read,
            Permissions.Core.Companies.Update,
            Permissions.Core.Users.Read,
            Permissions.Core.Users.Create,
            Permissions.Core.Users.Update,
            Permissions.Core.Users.Delete,
            Permissions.Core.Modules.Read,
            Permissions.Core.Modules.Enable,
            Permissions.Core.Modules.Disable,

            // Security
            Permissions.Security.Roles.Read,
            Permissions.Security.Roles.Create,
            Permissions.Security.Roles.Update,
            Permissions.Security.Roles.Delete,
            Permissions.Security.Roles.AssignPermissions,

            // Sales
            Permissions.Sales.Invoices.Read,
            Permissions.Sales.Invoices.Create,
            Permissions.Sales.Invoices.Update,
            Permissions.Sales.Invoices.Delete,
            Permissions.Sales.Invoices.Post,
            Permissions.Sales.Invoices.Cancel,

            Permissions.Sales.Deliveries.Read,
            Permissions.Sales.Deliveries.Create,
            Permissions.Sales.Deliveries.Update,
            Permissions.Sales.Deliveries.Delete,
            Permissions.Sales.Deliveries.Post,
            Permissions.Sales.Deliveries.Cancel,

            Permissions.Sales.Receipts.Read,
            Permissions.Sales.Receipts.Create,
            Permissions.Sales.Receipts.Update,
            Permissions.Sales.Receipts.Delete,
            Permissions.Sales.Receipts.Post,
            Permissions.Sales.Receipts.Cancel,

            Permissions.Sales.Returns.Read,
            Permissions.Sales.Returns.Create,
            Permissions.Sales.Returns.Update,
            Permissions.Sales.Returns.Delete,
            Permissions.Sales.Returns.Post,
            Permissions.Sales.Returns.Cancel,

            Permissions.Sales.Customers.Read,
            Permissions.Sales.Customers.Create,
            Permissions.Sales.Customers.Update,
            Permissions.Sales.Customers.Delete,

            // Inventory
            Permissions.Inventory.Stock.Read,
            Permissions.Inventory.Stock.StockIn,
            Permissions.Inventory.Stock.StockOut,
            Permissions.Inventory.Stock.Adjust,
            Permissions.Inventory.Stock.Transfer,
            Permissions.Inventory.Stock.Opening,

            Permissions.Inventory.Warehouses.Read,
            Permissions.Inventory.Warehouses.Create,
            Permissions.Inventory.Warehouses.Update,
            Permissions.Inventory.Warehouses.Delete,

            Permissions.Inventory.Reports.Read,
            Permissions.Inventory.Reports.Export,

            // Products
            Permissions.Products.Product.Read,
            Permissions.Products.Product.Create,
            Permissions.Products.Product.Update,
            Permissions.Products.Product.Delete,

            Permissions.Products.Categories.Read,
            Permissions.Products.Categories.Create,
            Permissions.Products.Categories.Update,
            Permissions.Products.Categories.Delete,

            Permissions.Products.UnitOfMeasures.Read,
            Permissions.Products.UnitOfMeasures.Create,
            Permissions.Products.UnitOfMeasures.Update,
            Permissions.Products.UnitOfMeasures.Delete,

            // Expenses
            Permissions.Expenses.Items.Read,
            Permissions.Expenses.Items.Create,
            Permissions.Expenses.Items.Update,
            Permissions.Expenses.Items.Delete,
            Permissions.Expenses.Items.Approve,
            Permissions.Expenses.Items.Reject,

            Permissions.Expenses.Categories.Read,
            Permissions.Expenses.Categories.Create,
            Permissions.Expenses.Categories.Update,
            Permissions.Expenses.Categories.Delete,

            Permissions.Expenses.Stats.Read,
            Permissions.Expenses.Stats.Export,

            // Contacts
            Permissions.Contacts.Contact.Read,
            Permissions.Contacts.Contact.Create,
            Permissions.Contacts.Contact.Update,
            Permissions.Contacts.Contact.Delete,

            // HR
            Permissions.Hr.Employees.Read,
            Permissions.Hr.Employees.Create,
            Permissions.Hr.Employees.Update,
            Permissions.Hr.Employees.Delete,

            Permissions.Hr.Departments.Read,
            Permissions.Hr.Departments.Create,
            Permissions.Hr.Departments.Update,
            Permissions.Hr.Departments.Delete,

            Permissions.Hr.Positions.Read,
            Permissions.Hr.Positions.Create,
            Permissions.Hr.Positions.Update,
            Permissions.Hr.Positions.Delete,

            Permissions.Hr.Payrolls.Read,
            Permissions.Hr.Payrolls.Create,
            Permissions.Hr.Payrolls.Update,
            Permissions.Hr.Payrolls.Delete,
            Permissions.Hr.Payrolls.Calculate,
            Permissions.Hr.Payrolls.Validate,
            Permissions.Hr.Payrolls.Pay,

            Permissions.Hr.LeaveRequests.Read,
            Permissions.Hr.LeaveRequests.Create,
            Permissions.Hr.LeaveRequests.Update,
            Permissions.Hr.LeaveRequests.Delete,
            Permissions.Hr.LeaveRequests.Approve,
            Permissions.Hr.LeaveRequests.Reject,
            Permissions.Hr.LeaveRequests.Cancel,

            // CRM
            Permissions.CRM.Leads.Read,
            Permissions.CRM.Leads.Create,
            Permissions.CRM.Leads.Update,
            Permissions.CRM.Leads.Delete,
            Permissions.CRM.Leads.Convert,

            Permissions.CRM.Customers.Read,
            Permissions.CRM.Customers.Create,
            Permissions.CRM.Customers.Update,
            Permissions.CRM.Customers.Delete,

            // Purchasing
            Permissions.Purchasing.Purchases.Read,
            Permissions.Purchasing.Purchases.Create,
            Permissions.Purchasing.Purchases.Update,
            Permissions.Purchasing.Purchases.Delete,
            Permissions.Purchasing.Purchases.Post,
            Permissions.Purchasing.Purchases.Cancel,

            Permissions.Purchasing.Suppliers.Read,
            Permissions.Purchasing.Suppliers.Create,
            Permissions.Purchasing.Suppliers.Update,
            Permissions.Purchasing.Suppliers.Delete,

            // Import
            Permissions.Import.Jobs.Read,
            Permissions.Import.Jobs.Create,
            Permissions.Import.Jobs.Cancel
        }
    };

    public static async Task SeedCompanyRolesAsync(
        RoleManager<IdentityRole<Guid>> roleManager,
        int entrepriseId,
        CancellationToken cancellationToken = default)
    {
        foreach (var (displayName, permissions) in DefaultRolePermissions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var scopedRoleName = RoleKey.ForCompany(entrepriseId, displayName);

            var role = await roleManager.FindByNameAsync(scopedRoleName);

            if (role == null)
            {
                role = new IdentityRole<Guid>(scopedRoleName);

                var createResult = await roleManager.CreateAsync(role);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role '{displayName}' for company {entrepriseId}: " +
                        string.Join(", ", createResult.Errors.Select(e => e.Description)));
                }
            }

            var existingClaims = await roleManager.GetClaimsAsync(role);

            var existingPermissions = existingClaims
                .Where(c => c.Type == PermissionClaimType)
                .Select(c => c.Value)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var permission in permissions.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (existingPermissions.Contains(permission))
                    continue;

                var addResult = await roleManager.AddClaimAsync(
                    role,
                    new Claim(PermissionClaimType, permission));

                if (!addResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to add permission '{permission}' to role '{displayName}' " +
                        $"for company {entrepriseId}: " +
                        string.Join(", ", addResult.Errors.Select(e => e.Description)));
                }

                existingPermissions.Add(permission);
            }
        }
    }

    public static string GetOwnerRoleName(int entrepriseId)
    {
        return RoleKey.ForCompany(entrepriseId, "Owner");
    }

    public static string GetAdminRoleName(int entrepriseId)
    {
        return RoleKey.ForCompany(entrepriseId, "Admin");
    }

    public static string GetManagerRoleName(int entrepriseId)
    {
        return RoleKey.ForCompany(entrepriseId, "Manager");
    }

    public static string GetUserRoleName(int entrepriseId)
    {
        return RoleKey.ForCompany(entrepriseId, "User");
    }
}