# Online Food Delivery Portal – Routing in ASP.NET Core MVC

# Scenario Overview

A food delivery company is developing a web application using ASP.NET Core MVC.

The application demonstrates:

- URL Routing
- Custom Routes
- Attribute Routing
- Route Constraints
- SEO-friendly clean URLs

---

# User Stories

| User Story ID | Description |
|---|---|
| US-101 | As a customer, I want clean URLs so that navigation becomes easier |
| US-102 | As an admin, I want custom routes for restaurant modules |
| US-103 | As a developer, I want attribute routing for better API management |
| US-104 | As a system, I want route constraints to prevent invalid URLs |

---

# Technologies Used

- ASP.NET Core MVC
- C#
- Visual Studio

---

# Project Structure

FoodDeliveryApp

- Controllers
  - RestaurantController.cs
- Program.cs
- appsettings.json

---

# Features Implemented

## 1. Default Routing
Used default routing to navigate between controller actions using controller/action URL pattern.

Example:
- /Restaurant/Menu

---

## 2. Custom Routing
Implemented custom route for food ordering module to create SEO-friendly URLs.

Example:
- /order-food

---

## 3. Attribute Routing
Used attribute routing directly on controller and action methods for better route management.

Example:
- /restaurant/menu

---

## 4. Route Constraints
Applied route constraints to restrict invalid URL parameters and improve security.

Example:
- /restaurant/details/10

Invalid Example:
- /restaurant/details/abc

---

# Example URLs

| URL | Purpose |
|---|---|
| /Restaurant/Menu | Default Routing |
| /order-food | Custom Routing |
| /restaurant/menu | Attribute Routing |
| /restaurant/details/10 | Route Constraint |

---

# Best Practices Followed

- Used meaningful route names
- Kept URLs short and readable
- Applied route constraints for validation
- Maintained consistent naming conventions
- Implemented SEO-friendly URLs

---

# Output

The application successfully demonstrates:

- URL Routing
- Custom Routing
- Attribute Routing
- Routing Constraints

using clean and readable URLs in ASP.NET Core MVC.

---

# Conclusion

This project demonstrates how routing works in ASP.NET Core MVC using multiple routing techniques. The implementation improves navigation, readability, URL management, and validation within the Online Food Delivery Portal.
