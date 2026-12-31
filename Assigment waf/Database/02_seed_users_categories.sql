-- =============================================
-- 02_seed_users_categories.sql
-- Seeds default categories and accounts
-- =============================================

USE Gearhub;
GO

INSERT INTO dbo.Category (Name) VALUES
('Keyboards'),
('Mice'),
('Headsets'),
('Monitors'),
('Gaming Accessories');
GO

-- Default accounts (Admin@123 and Customer@123)
-- Note: Replace with SHA-256 / hashed values when hashing is enabled in code
INSERT INTO dbo.AppUser (FullName, Email, PasswordHash, Role) VALUES
('Admin User', 'admin@shop.local', 'Admin@123', 'Admin'),
('Sample Customer', 'customer@shop.local', 'Customer@123', 'Customer');
GO
