# E-Commerce Blazor Application

A complete e-commerce solution built with Blazor Server, Entity Framework Core, and SQL Server.

## 🚀 Features

- **Product Management**: Browse products with detailed views, image galleries, and search functionality
- **Shopping Cart**: Add products to cart, update quantities, and proceed to checkout
- **User Authentication**: Register, login, logout, and password recovery
- **Order Management**: Place orders, view order history, and track order status
- **Payment Integration**: PayPal payment processing (sandbox mode)
- **Admin Panel**: Manage products, orders, users, and site settings
- **Responsive Design**: Mobile-friendly interface using Blazor Bootstrap
- **Analytics**: Best selling products and featured collections

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 9.0 with Blazor Server
- **Database**: SQL Server with Entity Framework Core 9.0
- **UI Framework**: Blazor Bootstrap
- **Authentication**: ASP.NET Core Identity with cookie authentication
- **Validation**: FluentValidation
- **Payment**: PayPal SDK integration
- **ORM**: Entity Framework Core (Database-First approach)

## 📋 Prerequisites

- .NET 9.0 SDK
- SQL Server LocalDB or SQL Server Express
- Visual Studio 2022 or VS Code
- PayPal Developer Account (for payment testing)

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone <repository-url>
cd "(E-commerce) C# Net Core SQL Database - Entity Framework"
```

### 2. Database Setup
The project uses SQL Server LocalDB. The database files are included in the `SQL Database` folder.

```bash
# Navigate to the project directory
cd OnlineShopBlazorSln/OnlineShopBlazor

# Update database (if needed)
dotnet ef database update
```

### 3. Configuration
Update the connection string in `appsettings.json` if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OnlineShop;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 4. PayPal Configuration
Configure PayPal settings in `appsettings.json`:

```json
{
  "PayPal": {
    "ClientId": "your-paypal-client-id",
    "ClientSecret": "your-paypal-client-secret",
    "Mode": "sandbox"
  }
}
```

### 5. Run the Application
```bash
dotnet run
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`.

## 👤 Default Admin Account

- **Email**: admin@shop.com
- **Password**: admin123

## 📁 Project Structure

```
OnlineShopBlazorSln/
├── OnlineShopBlazor/           # Main Blazor application
│   ├── Components/             # Blazor components
│   ├── Models/                 # Entity models
│   ├── Services/               # Business logic services
│   ├── wwwroot/               # Static files and images
│   └── Program.cs             # Application entry point
├── SQL Database/              # Database files (.mdf, .ldf)
├── Template/                  # Original HTML template
├── Code Helpers/              # Development helper files
└── Images/                    # Documentation images
```

## 🗂️ Database Schema

The application includes the following main entities:

- **Products**: Product information, pricing, and inventory
- **Categories**: Product categorization
- **Users**: User accounts and authentication
- **Orders**: Order management and tracking
- **Cart**: Shopping cart functionality
- **Banners**: Homepage sliders and promotions
- **Settings**: Application configuration

### Key Views
- **BestSellingTemp**: Temporary view for calculating best selling products
- **BestSellingFinal**: Final view showing top products by sales volume

## 🛒 Key Features

### Product Management
- Product catalog with categories
- Image galleries with multiple photos
- Product search and filtering
- Stock management
- Discount pricing

### Shopping Experience
- Add to cart functionality
- Cart management (update, remove items)
- Checkout process with order summary
- PayPal payment integration
- Order confirmation and tracking

### User Management
- User registration with validation
- Secure login/logout
- Password recovery system
- User profile management
- Order history

### Admin Features
- Product CRUD operations
- Order management and status updates
- User management
- Banner and slider management
- Site settings configuration
- Dashboard with analytics

## 🔧 Development

### Adding New Features
1. Create necessary models in the `Models` folder
2. Add database entities and update `OnlineShopContext`
3. Create Blazor components in the `Components` folder
4. Implement business logic in `Services`
5. Update routing in `App.razor`

### Database Migrations
```bash
# Add new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update
```

### Code Helpers
The `Code Helpers` folder contains useful code snippets and templates for common functionality like:
- Database scaffolding commands
- Image upload handlers
- Validation implementations
- Payment processing code
- Authentication workflows

## 🔐 Security Features

- Input validation using FluentValidation
- SQL injection prevention through Entity Framework
- Cross-site scripting (XSS) protection
- Secure password hashing
- Authentication and authorization
- HTTPS enforcement

## 📱 Responsive Design

The application is fully responsive and works on:
- Desktop computers
- Tablets
- Mobile phones

Built with Blazor Bootstrap for consistent styling across devices.

## 🎨 Customization

### Themes and Styling
- Modify CSS in `wwwroot/css/`
- Update Bootstrap variables for theme changes
- Customize component styling in individual `.razor` files

### Adding Payment Methods
The payment system is modular. To add new payment providers:
1. Create a new service implementing the payment interface
2. Add configuration in `appsettings.json`
3. Update the checkout process to include the new option

## 🐛 Troubleshooting

### Common Issues

**Database Connection Errors**
- Ensure SQL Server LocalDB is installed
- Check connection string in `appsettings.json`
- Verify database files exist in `SQL Database` folder

**Missing Product Images**
- Images should be placed in `wwwroot/images/products/`
- Update database records to match actual image filenames
- Ensure proper file permissions

**PayPal Integration Issues**
- Verify ClientId and ClientSecret in configuration
- Check PayPal sandbox account status
- Review PayPal webhook configurations

## 📝 License

This project is for educational and demonstration purposes.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## 📞 Support

For support and questions, please refer to the documentation or create an issue in the repository.

---


