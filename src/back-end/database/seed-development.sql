-- Fictitious data for LOCAL DEVELOPMENT and tests only. Never run it in production.
-- The values follow the "balance + statement" rules, so check-consistency.sql returns no rows.
-- 90000000-0000-0000-0000-000000000001 is a fictitious login of the owner: the author (created_by) of every record.

insert into products (id, name, description, unit_price, stock_quantity, made_to_order, status) values
    ('10000000-0000-0000-0000-000000000001', 'Cookie de Doce de Leite', 'Recheado com doce de leite', 8.00, 18, false, 'active'),
    ('10000000-0000-0000-0000-000000000002', 'Cookie Triplo Chocolate', 'Massa de cacau e gotas de chocolate', 9.50, 0, false, 'active'),
    ('10000000-0000-0000-0000-000000000003', 'Cookie Red Velvet', 'Sob encomenda, com cream cheese', 12.00, 0, true, 'inactive');

-- Customer pre-registered by the owner: only name and phone, no login (RN-22).
insert into customers (id, full_name, phone, balance) values
    ('20000000-0000-0000-0000-000000000001', 'Cliente Exemplo', '5541900000000', -13.00);

-- Confirmed order registered by the owner: 2 x 8.00 + 1 x 9.50 = 25.50.
insert into orders (id, customer_id, created_by, origin, status, notes, total_amount, confirmed_at) values
    ('30000000-0000-0000-0000-000000000001', '20000000-0000-0000-0000-000000000001',
     '90000000-0000-0000-0000-000000000001', 'admin', 'confirmed', 'Entregar depois do almoço', 25.50, now());

insert into order_items (order_id, product_id, product_name, unit_price, quantity, delivery_date, requires_owner_contact) values
    ('30000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000001', 'Cookie de Doce de Leite', 8.00, 2, current_date + 1, false),
    ('30000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000002', 'Cookie Triplo Chocolate', 9.50, 1, current_date + 1, false);

-- Stock statement: production of the week, then the sale above. Doce de leite: +20 - 2 = 18. Triplo chocolate: +1 - 1 = 0.
insert into stock_movements (product_id, quantity_change, reason, order_id, created_by) values
    ('10000000-0000-0000-0000-000000000001', 20, 'production', null, '90000000-0000-0000-0000-000000000001'),
    ('10000000-0000-0000-0000-000000000001', -2, 'sale', '30000000-0000-0000-0000-000000000001', '90000000-0000-0000-0000-000000000001'),
    ('10000000-0000-0000-0000-000000000002', 1, 'production', null, '90000000-0000-0000-0000-000000000001'),
    ('10000000-0000-0000-0000-000000000002', -1, 'sale', '30000000-0000-0000-0000-000000000001', '90000000-0000-0000-0000-000000000001');

-- Money statement: balance = 10.00 (pix) + 2.50 (credit) - 25.50 (order) = -13.00 (still owes 13.00).
insert into payments (customer_id, amount, paid_at, method, created_by) values
    ('20000000-0000-0000-0000-000000000001', 10.00, now(), 'pix', '90000000-0000-0000-0000-000000000001');

insert into credits (customer_id, amount, reason, product_id, created_by) values
    ('20000000-0000-0000-0000-000000000001', 2.50, 'adjustment', null, '90000000-0000-0000-0000-000000000001');
