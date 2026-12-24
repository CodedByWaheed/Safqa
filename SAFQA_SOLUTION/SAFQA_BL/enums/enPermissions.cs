using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.enums
{
    [Flags]
    public enum enPermissions : long
    {
        Customer = 0,
        ManageProducts = 1,
        ManageCategories = 2,
        ManageOrders = 4,
        ManagePayments = 8 ,
        ManagePurchases = 16,
        ManageDeliveries = 32,
        ManageSuppliers = 64,
        ManageUsers = 128,
        ManageRoles = 256,
        ManageAuditLogs = 512,
        ViewReports = 1024,
        ManageBidding = 2048
    }
}
