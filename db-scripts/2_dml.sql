-- FoodCampus DML Script
-- Target: SQL Server (Somee limits 30MB)
-- Insert 15 restaurants maximum
INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES 
('Burger Universe', 'Hamburguesas', '11:00', '22:00'),
('Pizza Planet', 'Pizzas', '12:00', '23:00'),
('Taco Fiesta', 'Tacos', '09:00', '16:00'),
('Sushi Zen', 'Sushi', '12:00', '21:00'),
('Pasta Paradise', 'Pastas', '13:00', '21:30'),
('Vegan Bites', 'Vegano', '08:00', '18:00'),
('Cafe Scholar', 'Cafe e infusiones', '07:00', '20:00'),
('Chicken Express', 'Pollo Frito', '10:00', '21:00'),
('Wok & Roll', 'Comida Asiatica', '11:00', '22:00'),
('Kebab House', 'Kebabs', '12:00', '02:00'),
('Healthy Bowls', 'Ensaladas', '08:00', '19:00'),
('Sandwich Bar', 'Sandwiches', '07:00', '18:00'),
('Dessert Dream', 'Dulces', '10:00', '21:00'),
('Burrito Loco', 'Burritos', '11:00', '23:00'),
('Campus Dining', 'Comida Casera', '07:30', '16:30');

-- Insert historical orders
INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES (1, '2026-03-01 12:30:00', 25.00);
INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES (2, '2026-03-02 14:15:00', 30.00);
INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES (1, '2026-03-03 18:45:00', 0.00);

-- Insert historical order details
-- Order 1 has 2 items
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES (1, 101, 2, 120.50);
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES (1, 105, 1, 45.00);
-- Order 2 has 1 item
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES (2, 203, 3, 210.00);
-- Order 3 has 1 item
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES (3, 301, 1, 80.00);
