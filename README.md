# 🛒 Online Store IS

## Functional Requirements

### 1. Product and Categories

1.1. Each product have:
- Name
- Description
- Price
- Category

1.2. Products support:
- Add
- Edit
- Read
- Delete

1.3. Categories support:
- Add
- Edit
- Read
- Delete

1.4. Products are organized in categories  
(e.g. electronics, clothing, books, etc.)

1.5. Ability to filter products by category

1.6. Ability to view product details  
(separate page with full information)

1.7. Paging support for products  
(multiple pages if there are many products)

---

### 2. Shopping Cart

2.1. Users can add products to their cart

2.2. The cart must display:
- List of selected products
- Total price per product (price × quantity)
- Total order sum
- Button to finish the order
- Option to remove items

---

### 3. Finishing an Order

3.1. Users must be able to enter:
- Name
- Address
- Phone
- Email

3.2. Order data must be saved in the database

---

## Additional Requirements

1. User registration and login

2. Order history per user

3. Admin panel for managing:
- Products
- Categories
- Orders

---

## Technical Requirements

### Backend
- C# .NET
- ASP.NET Core (MVC) or Web API

### Frontend
- If MVC: Razor Views
- If Web API: React.js

### Database
- SQL Server (or another relational database)

### ORM
- Entity Framework Core or ADO.NET

### Styling
- Bootstrap, Tailwind CSS, or custom CSS
