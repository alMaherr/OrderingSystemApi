# Ordering System Api

## Purpose
- A small ordering system API with a database to handle simple shop task such as viewing products, 
placing an order, viewing an order and updating order's status

## Version 1 features
- View Products
- Place Orders
- View Orders
- Update Order's Status
- Product Creation

## Rules
- An order must contain at least one item
- Product prices must be greater than zero
- The quantity of each item in an order must be greater than zero
- An order cannot exceed the available stock
- An order keeps the product's price from the time it was placed

## Data model
- **Product:** Id, name, price, stock quantity
- **Order:** Id, placed time, status
- **OrderItem:** order Id, product Id, quantity, price per item when ordered
- An order can contain multiple order items. Each order item refers to one product.

## Out of scope
- User Accounts
- Payments
- Frontend