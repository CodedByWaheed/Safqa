
BEGIN TRANSACTION;

-- Permissions
INSERT INTO dbo.Permissions (PermissionName, BitValue)
VALUES
('ManageProducts',   1),
('ManageCategories', 2),
('ManageOrders',     4),
('ManagePayments',   8),
('ManagePurchases',  16),
('ManageDeliveries', 32),
('ManageSuppliers',  64),
('ManageUsers',      128),
('ManageRoles',      256),
('ManageAuditLogs',  512),
('ViewReports',      1024);

-- Roles
INSERT INTO dbo.Roles (RoleName, IsStaff, PermissionMask)
VALUES
('Customer', 0, 0),
('Admin', 1, 2047);

-- Units
INSERT INTO dbo.Units (UnitName, UnitSymbol)
VALUES
('Kilogram', 'kg'),
('Gram', 'g'),
('Liter', 'L'),
('Milliliter', 'ml'),
('Piece', 'pcs'),
('Package', 'pack'),
('Box', 'box'),
('Bottle', 'bottle');

COMMIT TRANSACTION;
GO