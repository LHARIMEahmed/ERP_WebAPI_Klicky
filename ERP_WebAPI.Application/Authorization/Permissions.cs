using System;

namespace ERP_WebAPI.Application.Authorization;

public static class Permissions
{
    public const string ClaimType = "permission";
    
    public static class Sales
    {
        public static class Invoices
        {
            public const string Read = "sales.invoices.read";
            public const string Create = "sales.invoices.create";
            public const string Update = "sales.invoices.update";
            public const string Delete = "sales.invoices.delete";

            public const string Post = "sales.invoices.post";
            public const string Cancel = "sales.invoices.cancel";
        }

        public static class Deliveries
        {
            public const string Read = "sales.deliveries.read";
            public const string Create = "sales.deliveries.create";
            public const string Update = "sales.deliveries.update";
            public const string Delete = "sales.deliveries.delete";

            public const string Post = "sales.deliveries.post";
            public const string Cancel = "sales.deliveries.cancel";
        }

        public static class Receipts
        {
            public const string Read = "sales.receipts.read";
            public const string Create = "sales.receipts.create";
            public const string Update = "sales.receipts.update";
            public const string Delete = "sales.receipts.delete";

            public const string Post = "sales.receipts.post";
            public const string Cancel = "sales.receipts.cancel";
        }

        public static class Returns
        {
            public const string Read = "sales.returns.read";
            public const string Create = "sales.returns.create";
            public const string Update = "sales.returns.update";
            public const string Delete = "sales.returns.delete";

            public const string Post = "sales.returns.post";
            public const string Cancel = "sales.returns.cancel";
        }

        public static class Customers
        {
            public const string Read = "sales.customers.read";
            public const string Create = "sales.customers.create";
            public const string Update = "sales.customers.update";
            public const string Delete = "sales.customers.delete";
        }
    }

    public static class Inventory
    {
        public static class Stock
        {
            public const string Read = "inventory.stock.read";

            public const string StockIn = "inventory.stock.stock-in";
            public const string StockOut = "inventory.stock.stock-out";
            public const string Adjust = "inventory.stock.adjust";
            public const string Transfer = "inventory.stock.transfer";
            public const string Opening = "inventory.stock.opening";
        }

        public static class Warehouses
        {
            public const string Read = "inventory.warehouses.read";
            public const string Create = "inventory.warehouses.create";
            public const string Update = "inventory.warehouses.update";
            public const string Delete = "inventory.warehouses.delete";
        }

        public static class Reports
        {
            public const string Read = "inventory.reports.read";
            public const string Export = "inventory.reports.export";
        }
    }

    public static class Products
    {
        public static class Product
        {
            public const string Read = "products.product.read";
            public const string Create = "products.product.create";
            public const string Update = "products.product.update";
            public const string Delete = "products.product.delete";
        }

        public static class Categories
        {
            public const string Read = "products.categories.read";
            public const string Create = "products.categories.create";
            public const string Update = "products.categories.update";
            public const string Delete = "products.categories.delete";
        }

        public static class UnitOfMeasures
        {
            public const string Read = "products.unit-of-measures.read";
            public const string Create = "products.unit-of-measures.create";
            public const string Update = "products.unit-of-measures.update";
            public const string Delete = "products.unit-of-measures.delete";
        }
    }

    public static class Expenses
    {
        public static class Items
        {
            public const string Read = "expenses.items.read";
            public const string Create = "expenses.items.create";
            public const string Update = "expenses.items.update";
            public const string Delete = "expenses.items.delete";

            public const string Approve = "expenses.items.approve";
            public const string Reject = "expenses.items.reject";
        }

        public static class Categories
        {
            public const string Read = "expenses.categories.read";
            public const string Create = "expenses.categories.create";
            public const string Update = "expenses.categories.update";
            public const string Delete = "expenses.categories.delete";
        }

        public static class Stats
        {
            public const string Read = "expenses.stats.read";
            public const string Export = "expenses.stats.export";
        }
    }

    public static class Core
    {
        public static class Companies
        {
            public const string Read = "core.companies.read";
            public const string Update = "core.companies.update";
        }

        public static class Users
        {
            public const string Read = "core.users.read";
            public const string Create = "core.users.create";
            public const string Update = "core.users.update";
            public const string Delete = "core.users.delete";
        }

        public static class Modules
        {
            public const string Read = "core.modules.read";
            public const string Create = "core.modules.create";
            public const string Update = "core.modules.update";
            public const string Delete = "core.modules.delete";
            public const string Enable = "core.modules.enable";
            public const string Disable = "core.modules.disable";
        }
    }

    public static class Security
    {
        public static class Roles
        {
            public const string Read = "security.roles.read";
            public const string Create = "security.roles.create";
            public const string Update = "security.roles.update";
            public const string Delete = "security.roles.delete";
            public const string AssignPermissions = "security.roles.assign-permissions";
        }
    }

    public static class Contacts
    {
        public static class Contact
        {
            public const string Read = "contacts.contacts.read";
            public const string Create = "contacts.contacts.create";
            public const string Update = "contacts.contacts.update";
            public const string Delete = "contacts.contacts.delete";
        }
    }

    public static class Hr
    {
        public static class Payrolls
        {
            public const string Read = "hr.payrolls.read";
            public const string Create = "hr.payrolls.create";
            public const string Update = "hr.payrolls.update";
            public const string Delete = "hr.payrolls.delete";

            public const string Calculate = "hr.payrolls.calculate";
            public const string Validate = "hr.payrolls.validate";
            public const string Pay = "hr.payrolls.pay";
        }

        public static class LeaveRequests
        {
            public const string Read = "hr.leave-requests.read";
            public const string Create = "hr.leave-requests.create";
            public const string Update = "hr.leave-requests.update";
            public const string Delete = "hr.leave-requests.delete";

            public const string Approve = "hr.leave-requests.approve";
            public const string Reject = "hr.leave-requests.reject";
            public const string Cancel = "hr.leave-requests.cancel";
        }

        public static class Positions
        {
            public const string Read = "hr.positions.read";
            public const string Create = "hr.positions.create";
            public const string Update = "hr.positions.update";
            public const string Delete = "hr.positions.delete";
        }

        public static class Departments
        {
            public const string Read = "hr.departments.read";
            public const string Create = "hr.departments.create";
            public const string Update = "hr.departments.update";
            public const string Delete = "hr.departments.delete";
        }

        public static class Employees
        {
            public const string Read = "hr.employees.read";
            public const string Create = "hr.employees.create";
            public const string Update = "hr.employees.update";
            public const string Delete = "hr.employees.delete";
        }
    }

    public static class CRM
    {
        public static class Leads
        {
            public const string Read = "crm.leads.read";
            public const string Create = "crm.leads.create";
            public const string Update = "crm.leads.update";
            public const string Delete = "crm.leads.delete";

            public const string Convert = "crm.leads.convert";
        }

        public static class Customers
        {
            public const string Read = "crm.customers.read";
            public const string Create = "crm.customers.create";
            public const string Update = "crm.customers.update";
            public const string Delete = "crm.customers.delete";
        }
    }

    public static class Purchasing
    {
        public static class Purchases
        {
            public const string Read = "purchasing.purchases.read";
            public const string Create = "purchasing.purchases.create";
            public const string Update = "purchasing.purchases.update";
            public const string Delete = "purchasing.purchases.delete";

            public const string Post = "purchasing.purchases.post";
            public const string Cancel = "purchasing.purchases.cancel";
        }

        public static class Suppliers
        {
            public const string Read = "purchasing.suppliers.read";
            public const string Create = "purchasing.suppliers.create";
            public const string Update = "purchasing.suppliers.update";
            public const string Delete = "purchasing.suppliers.delete";
        }
    }

    public static class Import
    {
        public static class Jobs
        {
            public const string Read = "import.jobs.read";
            public const string Create = "import.jobs.create";
            public const string Cancel = "import.jobs.cancel";
        }
    }
}
