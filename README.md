# ☕ RoastEnToast – Restaurant Website & POS System

## 📖 Project Overview

RoastEnToast is an educational restaurant software project that combines a customer-facing website with a console-based Point of Sale (POS) system.

The project is designed around a small café and restaurant offering sandwiches, pastries, coffee, and other beverages. It demonstrates practical software development skills by combining front-end web development with business logic, inventory management, financial calculations, and local data storage.

## 🌐 Restaurant Website

A responsive, Dutch-language website developed using HTML5 and CSS3.

### Website Pages

- **Home:** Restaurant introduction, product overview, branding, and opening hours.
- **Menu:** A categorized product catalog featuring 15 products with images, descriptions, and VAT-inclusive prices.
- **Contact:** Contact information, clickable telephone and email links, and an embedded Google Maps location.

### Front-End Features

- Responsive layouts for desktop and mobile devices.
- Semantic HTML5 structure.
- CSS Grid and Flexbox layouts.
- CSS custom properties for consistent branding.
- Product cards with images, descriptions, and prices.
- Category-based navigation.
- Hover effects and CSS transitions.
- Accessibility features, including ARIA attributes, alternative image text, and keyboard-accessible skip links.
- Lazy loading for product images and the embedded map.
- Google Maps integration through an iframe.

## 💻 Point of Sale (POS) System

A Dutch-language console application developed entirely in C# to support restaurant operations.

### Order Management

- Product selection using unique product codes.
- Product quantity management.
- Automatic order total calculations.
- Stock availability validation.
- Order confirmation and cancellation.
- Order number and timestamp generation.

### Payment and Financial Calculations

- VAT calculations using a 9% tax rate.
- A 10% customer discount option.
- Percentage-based and custom tips.
- Cash and simulated card payment options.
- Customer change calculations.

### Inventory Management

- Display current product availability.
- Automatically update stock quantities during order entry.
- Restore stock when an order is cancelled.
- Replenish product inventory.
- Save and load product data using local text files.

### Sales and Reporting

- Record sales transactions.
- Track daily revenue.
- Track the number of orders and products sold.
- Display the five best-selling products.
- Save daily sales reports.
- Retrieve previous reports by date.

### Console Interface

- Custom text-based user interface.
- Dynamic console layouts.
- Centered text and formatted tables.
- Keyboard-based navigation.
- User input validation.
- Exception handling for file operations.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development and business logic |
| .NET | Application runtime and development framework |
| HTML5 | Semantic website structure |
| CSS3 | Styling and responsive web design |
| CSS Grid | Responsive grid layouts |
| Flexbox | Navigation and component layouts |
| LINQ | Sorting and retrieving best-selling products |
| System.IO | Local file handling and data persistence |
| Google Maps | Embedded location map |
| Visual Studio | C# application development |
| Visual Studio Code | Front-end development |
| GitHub | Source code hosting and documentation |

## 📂 Project Structure

- `index.html` – Restaurant homepage.
- `menu.html` – Product catalog and pricing.
- `contact.html` – Contact information and location.
- `style.css` – Website styling and responsive layouts.
- `pictures/` – Website images and branding assets.
- `Program.cs` – POS application source code.
- `RoastnToast.csproj` – C# project configuration.
- `RoastnToast.sln` – Visual Studio solution.
- `README.md` – Project documentation.

## 💾 Data Storage

The POS application uses local text files rather than an external database.

- `products.txt` – Product information, prices, and stock quantities.
- `bestellingen.txt` – Order and transaction records.
- `Dagoverzichten/` – Directory intended for daily sales reports.

## ▶️ Getting Started

### Running the Website

1. Download or clone the repository.
2. Open `index.html` in a web browser.
3. Navigate between the Home, Menu, and Contact pages.

### Running the POS System

1. Download or clone the repository.
2. Open `RoastnToast.sln` in Visual Studio.
3. Ensure the required .NET SDK is installed.
4. Create a `Dagoverzichten` directory in the application's working directory for daily reports.
5. Build and run the application.
6. Follow the instructions displayed in the console.

## 🎯 Skills Demonstrated

- C# programming and structured programming.
- Collections, dictionaries, and tuples.
- LINQ and data manipulation.
- File handling and data persistence.
- Exception handling and input validation.
- Financial calculations and business logic.
- Inventory and sales management.
- Semantic HTML and responsive CSS.
- Web accessibility techniques.
- Problem-solving and software development.

## 📌 Project Scope

This project is an educational prototype. The website and POS application operate independently and do not share a live database. Card payments are simulated, and the website serves as an informational product showcase rather than an online ordering platform.

## 🎓 Educational Purpose

Developed as part of my Software Development studies to apply programming and web development concepts to a practical business scenario.

## 👨‍💻 Author

GitHub: **MoaazMoaz**
