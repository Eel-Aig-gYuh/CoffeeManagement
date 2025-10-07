use coffeshopdb;


INSERT INTO Categories (Id, Name, CreatedAt) VALUES
(1, 'Coffee', '2025-09-16 08:00:00'),
(2, 'Tea',    '2025-09-18 08:00:00'),
(3, 'Bakery', '2025-09-21 08:00:00');

INSERT INTO Products 
(Id, Name, Price, CategoryId, StockQuantity, CreatedAt, UpdatedAt, Description) 
VALUES
(1, 'Espresso',   2.50, 1, 100, '2025-09-17 08:00:00', NULL, 'Strong and rich coffee shot'),
(2, 'Cappuccino', 3.20, 1,  75, '2025-09-19 08:00:00', '2025-09-24 08:00:00', 'Espresso with steamed milk and foam'),
(3, 'Green Tea',  2.00, 2,  50, '2025-09-20 08:00:00', NULL, 'Refreshing tea with antioxidants'),
(4, 'Black Tea',  1.80, 2,  60, '2025-09-21 08:00:00', '2025-09-25 08:00:00', 'Classic strong black tea'),
(5, 'Croissant',  2.75, 3,  30, '2025-09-22 08:00:00', NULL, 'Buttery French pastry');

use coffeshopdb;
-- Thêm dữ liệu cho bảng Categories
INSERT INTO Categories (Id, Name, CreatedAt) VALUES
(4, 'Smoothies', '2025-09-22 08:00:00'),
(5, 'Desserts', '2025-09-23 08:00:00'),
(6, 'Cold Drinks', '2025-09-24 08:00:00'),
(7, 'Hot Drinks', '2025-09-25 08:00:00'),
(8, 'Sandwiches', '2025-09-26 08:00:00');

-- Thêm dữ liệu cho bảng Products
INSERT INTO Products 
(Id, Name, Price, CategoryId, StockQuantity, CreatedAt, UpdatedAt, Description) 
VALUES
-- Coffee drinks
(6, 'Americano', 2.80, 1, 120, '2025-09-23 08:00:00', NULL, 'Espresso diluted with hot water for a lighter taste'),
(7, 'Latte', 3.50, 1, 90, '2025-09-24 08:00:00', NULL, 'Smooth espresso with steamed milk and light foam'),
(8, 'Mocha', 4.20, 1, 65, '2025-09-25 08:00:00', '2025-09-27 08:00:00', 'Rich espresso with chocolate syrup and steamed milk'),
(9, 'Macchiato', 3.80, 1, 55, '2025-09-26 08:00:00', NULL, 'Espresso with a dollop of foamed milk'),
(10, 'Flat White', 3.60, 1, 70, '2025-09-27 08:00:00', NULL, 'Double espresso with microfoam milk'),
(11, 'Vietnamese Coffee', 3.00, 1, 40, '2025-09-28 08:00:00', NULL, 'Strong coffee with condensed milk, served hot or iced'),

-- Tea varieties
(12, 'Earl Grey', 2.20, 2, 45, '2025-09-22 08:00:00', NULL, 'Classic black tea with bergamot oil'),
(13, 'Chamomile Tea', 2.40, 2, 35, '2025-09-23 08:00:00', NULL, 'Soothing herbal tea perfect for relaxation'),
(14, 'Jasmine Tea', 2.60, 2, 40, '2025-09-24 08:00:00', '2025-09-26 08:00:00', 'Fragrant green tea scented with jasmine flowers'),
(15, 'Oolong Tea', 2.80, 2, 25, '2025-09-25 08:00:00', NULL, 'Traditional Chinese tea with complex flavor'),
(16, 'Matcha Latte', 4.50, 2, 30, '2025-09-26 08:00:00', NULL, 'Premium Japanese green tea powder with steamed milk'),

-- Bakery items
(17, 'Blueberry Muffin', 3.25, 3, 20, '2025-09-23 08:00:00', NULL, 'Fresh baked muffin with juicy blueberries'),
(18, 'Chocolate Chip Cookie', 2.00, 3, 50, '2025-09-24 08:00:00', NULL, 'Classic cookie loaded with chocolate chips'),
(19, 'Danish Pastry', 3.80, 3, 15, '2025-09-25 08:00:00', '2025-09-27 08:00:00', 'Flaky pastry with sweet cream filling'),
(20, 'Banana Bread', 2.90, 3, 25, '2025-09-26 08:00:00', NULL, 'Moist homemade banana bread slice'),
(21, 'Bagel with Cream Cheese', 3.50, 3, 35, '2025-09-27 08:00:00', NULL, 'Fresh bagel served with cream cheese'),

-- Smoothies
(22, 'Tropical Smoothie', 5.20, 4, 20, '2025-09-23 08:00:00', NULL, 'Mango, pineapple, and coconut blend'),
(23, 'Berry Blast', 4.80, 4, 25, '2025-09-24 08:00:00', NULL, 'Mixed berries with yogurt and honey'),
(24, 'Green Power', 5.50, 4, 18, '2025-09-25 08:00:00', '2025-09-26 08:00:00', 'Spinach, apple, banana, and ginger smoothie'),
(25, 'Chocolate Peanut Butter', 5.80, 4, 15, '2025-09-26 08:00:00', NULL, 'Rich chocolate and peanut butter protein smoothie'),

-- Desserts
(26, 'Tiramisu', 4.50, 5, 12, '2025-09-24 08:00:00', NULL, 'Classic Italian dessert with coffee-soaked ladyfingers'),
(27, 'Cheesecake Slice', 4.20, 5, 18, '2025-09-25 08:00:00', NULL, 'Creamy New York style cheesecake'),
(28, 'Chocolate Brownie', 3.60, 5, 22, '2025-09-26 08:00:00', '2025-09-28 08:00:00', 'Fudgy chocolate brownie with nuts'),
(29, 'Apple Pie', 3.80, 5, 16, '2025-09-27 08:00:00', NULL, 'Traditional apple pie with cinnamon'),
(30, 'Ice Cream Sundae', 4.80, 5, 20, '2025-09-28 08:00:00', NULL, 'Vanilla ice cream with chocolate sauce and nuts'),

-- Cold Drinks
(31, 'Iced Coffee', 3.20, 6, 80, '2025-09-23 08:00:00', NULL, 'Refreshing cold brew coffee served over ice'),
(32, 'Frappuccino', 4.50, 6, 45, '2025-09-24 08:00:00', NULL, 'Blended ice coffee with whipped cream'),
(33, 'Lemonade', 2.80, 6, 60, '2025-09-25 08:00:00', '2025-09-27 08:00:00', 'Fresh squeezed lemon juice with sparkling water'),
(34, 'Iced Tea', 2.50, 6, 70, '2025-09-26 08:00:00', NULL, 'Chilled black tea with lemon slice'),
(35, 'Cold Brew', 3.80, 6, 35, '2025-09-27 08:00:00', NULL, 'Smooth cold-extracted coffee concentrate'),

-- Hot Drinks
(36, 'Hot Chocolate', 3.40, 7, 50, '2025-09-24 08:00:00', NULL, 'Rich chocolate drink topped with marshmallows'),
(37, 'Chai Latte', 3.60, 7, 40, '2025-09-25 08:00:00', NULL, 'Spiced tea blend with steamed milk'),
(38, 'Golden Milk Latte', 4.20, 7, 25, '2025-09-26 08:00:00', '2025-09-28 08:00:00', 'Turmeric latte with coconut milk and spices'),
(39, 'Peppermint Tea', 2.60, 7, 30, '2025-09-27 08:00:00', NULL, 'Soothing herbal tea with fresh mint'),

-- Sandwiches
(40, 'Club Sandwich', 6.50, 8, 25, '2025-09-25 08:00:00', NULL, 'Triple-decker with turkey, bacon, lettuce, and tomato'),
(41, 'Grilled Cheese', 4.80, 8, 30, '2025-09-26 08:00:00', NULL, 'Classic grilled cheese with tomato soup'),
(42, 'BLT', 5.20, 8, 28, '2025-09-27 08:00:00', '2025-09-28 08:00:00', 'Bacon, lettuce, and tomato on toasted bread'),
(43, 'Veggie Wrap', 5.80, 8, 20, '2025-09-28 08:00:00', NULL, 'Fresh vegetables with hummus in tortilla wrap'),
(44, 'Tuna Melt', 5.60, 8, 22, '2025-09-28 08:00:00', NULL, 'Tuna salad sandwich with melted cheese');
