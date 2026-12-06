-- Consistency check of the "balance + statement" pattern (docs/04, D-39).
-- Lists every customer whose stored balance differs from payments + credits - confirmed orders (RN-10)
-- and every product whose stored stock differs from the sum of its stock movements (RN-23).
-- No rows = everything is consistent. Safe to run in production (read only).

with customer_totals as (
    select
        customer.id,
        customer.balance as stored_value,
        coalesce((select sum(payment.amount)
                    from payments as payment
                   where payment.customer_id = customer.id), 0) as total_paid,
        coalesce((select sum(credit.amount)
                    from credits as credit
                   where credit.customer_id = customer.id), 0) as total_credited,
        coalesce((select sum(customer_order.total_amount)
                    from orders as customer_order
                   where customer_order.customer_id = customer.id
                     and customer_order.status = 'confirmed'), 0) as total_confirmed_orders
    from customers as customer
),
customer_balances as (
    select id, stored_value, total_paid + total_credited - total_confirmed_orders as expected_value
      from customer_totals
),
product_stocks as (
    select
        product.id,
        product.stock_quantity as stored_value,
        coalesce((select sum(movement.quantity_change)
                    from stock_movements as movement
                   where movement.product_id = product.id), 0) as expected_value
    from products as product
)
select 'customer balance' as problem, id, stored_value, expected_value
  from customer_balances
 where stored_value <> expected_value
union all
select 'product stock' as problem, id, stored_value, expected_value
  from product_stocks
 where stored_value <> expected_value;
