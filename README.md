# CodeShop-Online-Store
A full-featured online store platform allowing users to browse products and manage a shopping cart.
# CodeShop

A full-stack e-commerce application for purchasing programming-related products and services. Built with Angular 20 frontend and .NET 8.0 backend with Entity Framework Core.

## 📋 Project Overview

CodeShop is a modern e-commerce platform designed for developers to browse and purchase coding tools, services, and products from various tech companies. The application features a shopping cart system, product catalog, order management, and customer account functionality.

## 🏗️ Architecture

The project follows a layered architecture pattern:

```
CodeShop-Online-Store/
├── CodeShop/              # Angular Frontend (v20.3)
│   ├── src/
│   │   ├── app/
│   │   │   ├── home-page/
│   │   │   ├── menu/
│   │   │   ├── product-details/
│   │   │   ├── shopping-cart/
│   │   │   ├── my-purchase/
│   │   │   ├── order-complete/
│   │   │   ├── about/
│   │   │   ├── not-found/
│   │   │   ├── models/
│   │   │   └── services/
│   │   └── assets/
│   └── public/
│
├── CodeShopAPI/          # .NET 8.0 Backend
│   ├── CodeShopApi/      # Web API Project
│   │   └── Controllers/
│   ├── Bll/              # Business Logic Layer
│   ├── IBll/             # BLL Interfaces
│   ├── Dal/              # Data Access Layer
│   ├── IDal/             # DAL Interfaces
│   └── DTO/              # Data Transfer Objects
│
└── sql/                  # Database Scripts
```

## 🚀 Technologies Used

### Frontend
- **Framework:** Angular 20.3
- **Language:** TypeScript 5.9
- **HTTP Client:** Angular HttpClient with RxJS
- **Routing:** Angular Router
- **Server-Side Rendering:** Angular SSR
- **Testing:** Jasmine & Karma

### Backend
- **Framework:** ASP.NET Core 8.0
- **Language:** C# 
- **ORM:** Entity Framework Core 8.0
- **Database:** SQL Server
- **API Documentation:** Swagger/OpenAPI
- **Architecture:** Layered (BLL/DAL/DTO pattern)

### Key Features
- Product catalog management
- Shopping cart functionality
- Customer account management
- Order processing and history
- Purchase details tracking
- Company and category management
- RESTful API design

## 📦 Prerequisites

### Frontend
- Node.js 20.x or higher
- npm or yarn
- Angular CLI 20.3.9

### Backend
- .NET 8.0 SDK
- SQL Server (LocalDB, Express, or full version)
- Visual Studio 2022 or Visual Studio Code (with C# extension)

## ⚙️ Installation

### Frontend Setup

1. Navigate to the Angular project directory:
```bash
cd CodeShop/CodeShop
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
npm start
# or
ng serve
```

The application will be available at `http://localhost:4200/`

### Backend Setup

1. Navigate to the API project directory:
```bash
cd CodeShop/CodeShopAPI
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Update the database connection string in `CodeShopApi/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CodeShopDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

4. Run the database scripts from the `sql/` folder to set up the database structure and initial data

5. Run the API:
```bash
cd CodeShopApi
dotnet run
```

The API will be available at `https://localhost:5001` (or the port specified in launchSettings.json)

## 🗄️ Database Setup

1. Ensure SQL Server is running on your machine
2. Run the SQL scripts located in the `sql/` folder in the following order:
   - First script: Database creation and schema
   - Second script: Initial data population

## 📁 Project Structure

### Frontend Components
- **home-page**: Landing page with featured products
- **menu**: Navigation and product categories
- **product-details**: Detailed product information view
- **shopping-cart**: Cart management and checkout
- **my-purchase**: Order history for customers
- **order-complete**: Order confirmation page
- **about**: Information about the platform
- **not-found**: 404 error page

### Backend Layers

#### Controllers
- `ProductController`: Product CRUD operations
- `CustomerController`: Customer management
- `PurchaseController`: Order processing
- `PurchaseDetailsController`: Order line items management

#### Data Models (DTO)
- `ProductDTO`: Product information
- `CustomerDTO`: Customer data
- `PurchaseDTO`: Order information
- `PurchaseDetailsDTO`: Order item details

## 🔧 Development

### Frontend Development

#### Running in development mode:
```bash
npm start
```

#### Building for production:
```bash
npm run build
```

#### Running tests:
```bash
npm test
```

#### Linting and formatting:
The project uses Prettier with custom configuration for Angular templates

### Backend Development

#### Build the solution:
```bash
dotnet build
```

#### Run with hot reload:
```bash
dotnet watch run
```

#### Access Swagger API documentation:
Navigate to `https://localhost:5001/swagger` when the API is running

## 🌐 API Endpoints

### Products
- `GET /api/Product` - Get all products
- `GET /api/Product/{id}` - Get product by ID
- `POST /api/Product` - Create new product
- `PUT /api/Product/{id}` - Update product
- `DELETE /api/Product/{id}` - Delete product

### Customers
- `GET /api/Customer` - Get all customers
- `GET /api/Customer/{id}` - Get customer by ID
- `POST /api/Customer` - Register new customer
- `PUT /api/Customer/{id}` - Update customer
- `DELETE /api/Customer/{id}` - Delete customer

### Purchases
- `GET /api/Purchase` - Get all purchases
- `GET /api/Purchase/{id}` - Get purchase by ID
- `POST /api/Purchase` - Create new purchase
- `PUT /api/Purchase/{id}` - Update purchase
- `DELETE /api/Purchase/{id}` - Delete purchase

### Purchase Details
- `GET /api/PurchaseDetails` - Get all purchase details
- `GET /api/PurchaseDetails/{id}` - Get detail by ID
- `POST /api/PurchaseDetails` - Add purchase detail
- `PUT /api/PurchaseDetails/{id}` - Update detail
- `DELETE /api/PurchaseDetails/{id}` - Delete detail

## 🧪 Testing

### Frontend Tests
```bash
cd CodeShop/CodeShop
npm test
```

### Backend Tests
Add your test projects and run:
```bash
dotnet test
```

## 📝 Configuration

### Angular Configuration
- `angular.json`: Angular CLI configuration
- `tsconfig.json`: TypeScript compiler options
- `package.json`: Dependencies and scripts

### .NET Configuration
- `appsettings.json`: Application settings and connection strings
- `appsettings.Development.json`: Development-specific settings
- `launchSettings.json`: Launch profiles for debugging

## 🔐 CORS Configuration

The API is configured to accept requests from `http://localhost:4200` by default. Update the CORS policy in `Program.cs` if your frontend runs on a different port.

## 📄 License

This project is a learning/educational project. Please add appropriate license information if you plan to distribute or use it commercially.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📞 Support

For questions or issues, please open an issue in the repository.

## 🎯 Future Enhancements

- User authentication and authorization (JWT)
- Payment gateway integration
- Product image upload functionality
- Advanced search and filtering
- Product reviews and ratings
- Admin dashboard
- Email notifications
- Mobile responsive improvements
- Internationalization (i18n)
- Performance optimizations

## 🏃‍♂️ Quick Start Guide

1. **Clone the repository**
2. **Setup database**: Run SQL scripts from `sql/` folder
3. **Start backend**: `cd CodeShopAPI/CodeShopApi && dotnet run`
4. **Start frontend**: `cd CodeShop/CodeShop && npm install && npm start`
5. **Open browser**: Navigate to `http://localhost:4200`
6. **Explore API**: Visit `https://localhost:5001/swagger`

---

Built with ❤️ for developers by developers
