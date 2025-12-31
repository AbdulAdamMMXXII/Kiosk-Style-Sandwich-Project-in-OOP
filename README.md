# Mia’s Sandwich Shop – Kiosk Ordering System (C# OOP)

A kiosk‑style ordering and payment system developed in **C#** using **Object‑Oriented Programming (OOP)** principles. The system streamlines ordering at Mia’s Sandwich Shop by allowing customers to browse products, add items to a cart, view totals, and generate a receipt. Built in **Visual Studio** using **Windows Forms**.

---

## Object‑Oriented Programming Concepts

This project demonstrates core OOP principles:

### **Encapsulation**
- Product data (ID, name, price, image) stored in well‑defined classes  
- Cart operations hidden behind public methods  

### **Inheritance**
- Shared behaviour extended across UI forms  
- Base logic reused for kiosk pages  

### **Polymorphism**
- Methods overloaded/overridden for flexible behaviour  
- Consistent interfaces for product and cart operations  

### **Abstraction**
- Complex operations (cart totals, receipt generation) simplified behind clean interfaces  

---

## System Features

- Browse food, drink, salad, dessert, and sauce items  
- Add/remove items from a shopping cart  
- Automatic total price calculation  
- Search functionality  
- Receipt generation with:
  - Item list  
  - Total cost  
  - Timestamp  
  - Unique shopping reference  
- Navigation between Home, Kiosk pages, and Receipt page  
- User‑friendly Windows Forms interface  

---

## System Architecture  
KioskDemo/  
├── FormHome.cs           # Home page UI and navigation  
├── FormKiosk1.cs         # Foods & Drinks page  
├── FormKiosk2.cs         # Sauces page  
├── Receipt.cs            # Receipt display page  
├── Product.cs            # Product class (ID, name, price, image)  
└── Cart.cs               # Cart logic (add, remove, total)  


---

## 🛒 Core Classes

### **Product**
Represents an item sold in the shop.  
Properties:
- `Id`
- `Name`
- `Price`
- `Image`

### **Cart**
Manages:
- Adding items  
- Removing items  
- Calculating totals  
- Returning product lists for UI binding  

---

## 🖥️ User Interface Overview

### **Home Page**
- Entry point for the kiosk  
- Buttons to navigate to:
  - Foods & Drinks page  
  - Sauces page  
- Search bar for product lookup  

### **Foods & Drinks Page**
- Tabs for sandwiches, drinks, salads, desserts  
- Each item includes:
  - Image  
  - Description  
  - Price  
  - Click‑to‑add functionality  
- Cart panel with total and remove option  
- “View Receipt” button  

### **Sauces Page**
- Tabs for ketchup, mayonnaise, BBQ  
- Same cart and receipt functionality as above  

### **Receipt Page**
Displays:
- Shop details  
- Purchased items  
- Total price  
- Purchase date/time  
- Unique shopping reference  
- Buttons:
  - “Buy Again”
  - “Go to Home Page”  

---

## 📐 Pseudocode Summary

### **Product Class**
- Stores item details  
- Provides `ToString()` for UI display  

### **Cart Class**
- Holds a list of Product objects  
- Methods:
  - `AddProduct()`
  - `RemoveProduct()`
  - `GetAllProducts()`
  - `GetTotalPrice()`  

### **Forms**
- Each form handles UI events and binds cart data  
- Buttons trigger navigation and cart updates  

---

## 🚀 Future Improvements

- Add database storage for products and orders  
- Implement payment processing  
- Add user authentication for staff  
- Introduce discount codes or loyalty points  
- Improve search with fuzzy matching  
- Add animations or modern UI styling  

---

## Technologies Used

- **C#**
- **.NET Framework / Windows Forms**
- **Visual Studio IDE**
- **OOP principles (Encapsulation, Inheritance, Polymorphism, Abstraction)**

---

## Author

**Abdulrazig I Adam**  
Access to Higher Education Diploma – Computing  
Birmingham Metropolitan College (Sutton Coldfield)

---

## 📄 License

This project is for educational and academic use.

