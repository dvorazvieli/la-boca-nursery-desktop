# La Boca – Plant Nursery Desktop App (C# / WPF)

A Windows desktop application for a plant nursery: customers browse the catalog, build an order and attach a greeting card; the manager maintains products, categories, customers, cities, orders and greeting cards from a password-protected management area.

High-school matriculation (Bagrut) final project in software engineering, 6 study units (2024). Written entirely by hand, without AI tools. The interface is in Hebrew (RTL).

> **Two versions of the same system.** Later, in my software engineering studies, I rebuilt La Boca from scratch as a full-stack web store with Node.js, Express and MongoDB: [la-boca-nursery-store](https://github.com/dvorazvieli/la-boca-nursery-store).

![Store](screenshots/store.png)

## Features

**Customer side**
- Catalog filtered by category, product page with quantity and add-to-cart
- Stock check: a customer cannot order more than the quantity in stock, and stock is reduced when an order is placed
- Order form with customer details, delivery city and a greeting card chosen from a gallery

**Management area (password protected)**
- Customers, products, categories, cities and greeting cards: add, edit, deactivate
- Product image upload from disk
- Orders list and order details
- Change the manager password

**Input validation** with custom WPF `ValidationRule` classes: Israeli ID number (check digit), mobile phone, e-mail, Hebrew-only text, numbers and ranges.

## Screens

| Product page | Order details |
|---|---|
| ![Product](screenshots/product.png) | ![Order details](screenshots/order-details.png) |

| Manager – edit product |
|---|
| ![Edit product](screenshots/admin-edit-product.png) |

## Architecture

```
MyProgectDV/
  Model/        Entity Framework 6 data model (database first, .edmx)
  BL/           service classes per entity (business logic and data access)
  UI/           management pages (XAML + code-behind)
  UIC/          customer pages and user controls (XAML + code-behind)
  Pictures/     product images and design assets
  AgeRangeRule.cs   custom validation rules
  myDB.mdf      SQL Server LocalDB database with demo data
database/
  schema-and-demo-data.sql   the same database as a SQL script
```

8 tables: Products, Categories, Customers, Cities, Order, ProductsInOrder, WishPage (greeting cards), Pass (manager password), with foreign keys between them.

## Tech stack

C#, .NET Framework 4.7.2, WPF (XAML), Entity Framework 6, SQL Server LocalDB.

## Running locally

1. Open `MyProgectDV.sln` in Visual Studio 2019 or later (with the ".NET desktop development" workload, which includes SQL Server LocalDB).
2. Restore NuGet packages (Visual Studio does this on build).
3. Run. The app attaches `myDB.mdf` automatically.

The database contains demo data only. The demo manager password is `12345678`.
