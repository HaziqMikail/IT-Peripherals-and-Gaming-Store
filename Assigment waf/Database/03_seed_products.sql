-- =============================================
-- 03_seed_products.sql
-- Initial sample products (expand to 30+ products with team data)
-- =============================================

USE Gearhub;
GO

INSERT INTO dbo.Product (CategoryId, Name, Description, Price, StockQuantity, ImagePath) VALUES
(1, 'Keychron K2 Mechanical Keyboard', '75% wireless mechanical keyboard with hot-swappable brown switches.', 349.00, 15, 'https://placehold.co/600x400/417da5/ffffff?text=Keychron+K2'),
(1, 'Razer BlackWidow V3', 'Full-size RGB mechanical gaming keyboard with tactile green switches.', 429.00, 4, 'https://placehold.co/600x400/417da5/ffffff?text=Razer+BlackWidow+V3'),
(2, 'Logitech G Pro X Superlight', 'Ultra-lightweight 63g wireless esports gaming mouse.', 549.00, 12, 'https://placehold.co/600x400/417da5/ffffff?text=Logitech+G+Pro+X+Superlight'),
(2, 'Razer Viper Mini', 'Compact 61g wired gaming mouse with optical switches.', 139.00, 3, 'https://placehold.co/600x400/417da5/ffffff?text=Razer+Viper+Mini'),
(3, 'HyperX Cloud II', '7.1 virtual surround sound gaming headset with memory foam earpads.', 299.00, 10, 'https://placehold.co/600x400/417da5/ffffff?text=HyperX+Cloud+II'),
(3, 'SteelSeries Arctis Nova 1', 'Lightweight multi-platform gaming headset with clear mic.', 249.00, 8, 'https://placehold.co/600x400/417da5/ffffff?text=SteelSeries+Arctis+Nova+1'),
(4, 'ASUS TUF 27" 165Hz Monitor', '27-inch Full HD IPS gaming monitor with 1ms response time.', 899.00, 5, 'https://placehold.co/600x400/417da5/ffffff?text=ASUS+TUF+27+165Hz'),
(4, 'LG UltraGear 24" 144Hz', '24-inch IPS gaming monitor with FreeSync Premium.', 649.00, 7, 'https://placehold.co/600x400/417da5/ffffff?text=LG+UltraGear+24+144Hz'),
(5, 'SteelSeries QcK Large Mousepad', 'Micro-woven cloth surface for precise mouse tracking.', 69.00, 25, 'https://placehold.co/600x400/417da5/ffffff?text=SteelSeries+QcK+Large'),
(5, 'Anker 7-Port USB 3.0 Hub', 'High-speed USB hub for peripherals and accessories.', 119.00, 2, 'https://placehold.co/600x400/417da5/ffffff?text=Anker+7-Port+USB+Hub');
GO
