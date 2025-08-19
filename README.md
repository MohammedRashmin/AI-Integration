# 🚀 Poddy - AI-Powered Business Management API

A comprehensive .NET 8 backend API for managing user onboarding, business registration, and loyalty programs with AI integration using OpenRouter.

## ✨ Features

### 🔐 **User Management**
- User registration and authentication
- JWT token-based security
- BCrypt password hashing
- Role-based access control

### 🏢 **Business Management**
- Complete CRUD operations for businesses
- Business profile management
- Industry categorization
- Contact information handling

### 🎯 **Loyalty Program Management**
- Create and manage loyalty programs
- Points system integration
- Reward tracking
- Customer engagement features

### 🤖 **AI Integration**
- **OpenRouter API** integration
- **DeepSeek AI model** (`deepseek/deepseek-chat-v3-0324:free`)
- AI-powered business description generation
- Intelligent loyalty program suggestions
- Natural language processing capabilities

## 🛠️ Technology Stack

- **Framework**: .NET 8 (ASP.NET Core)
- **Database**: SQL Server LocalDB
- **ORM**: Entity Framework Core
- **Authentication**: JWT (JSON Web Tokens)
- **AI Provider**: OpenRouter API
- **Documentation**: Swagger/OpenAPI
- **Password Hashing**: BCrypt.Net-Next

## 📋 Prerequisites

- .NET 8 SDK
- SQL Server LocalDB
- Visual Studio 2022 or VS Code
- OpenRouter API Key

## 🚀 Quick Start

### 1. Clone the Repository
```bash
git clone https://github.com/MohammedRashmin/AI-Integration.git
cd AI-Integration
```

### 2. Configure Database
The application uses SQL Server LocalDB. Ensure it's installed and running.

### 3. Configure API Keys
Update `appsettings.json` with your OpenRouter API key:
```json
{
  "OpenRouter": {
    "ApiKey": "your-openrouter-api-key-here",
    "Url": "https://openrouter.ai/api/v1/chat/completions"
  }
}
```

### 4. Install Dependencies
```bash
cd Poddy
dotnet restore
```

### 5. Run the Application
```bash
dotnet run
```

### 6. Access Swagger UI
Open your browser and navigate to:
- **HTTP**: `http://localhost:5195`
- **HTTPS**: `https://localhost:7195`

## 📚 API Endpoints

### 🔐 Authentication
- `POST /api/users/register` - User registration
- `POST /api/users/login` - User authentication

### 🏢 Business Management
- `GET /api/businesses` - Get all businesses
- `GET /api/businesses/{id}` - Get business by ID
- `POST /api/businesses` - Create new business
- `PUT /api/businesses/{id}` - Update business
- `DELETE /api/businesses/{id}` - Delete business

### 🎯 Loyalty Programs
- `GET /api/loyalty` - Get all loyalty programs
- `GET /api/loyalty/{id}` - Get loyalty program by ID
- `POST /api/loyalty` - Create new loyalty program
- `PUT /api/loyalty/{id}` - Update loyalty program
- `DELETE /api/loyalty/{id}` - Delete loyalty program

### 🤖 AI Services
- `POST /api/ai/generate-business-description` - Generate AI business description
- `POST /api/ai/generate-loyalty-suggestions` - Generate AI loyalty suggestions

## 🔐 Authentication

All protected endpoints require JWT Bearer token authentication:

```http
Authorization: Bearer your-jwt-token-here
```

### Getting a JWT Token:
1. Register a user: `POST /api/users/register`
2. Login: `POST /api/users/login`
3. Use the returned token in subsequent requests

## 🗄️ Database Schema

### Users Table
- Id (Primary Key)
- Username (Unique)
- Email (Unique)
- PasswordHash
- CreatedAt
- UpdatedAt

### Businesses Table
- Id (Primary Key)
- Name
- Description
- Industry
- ContactEmail
- ContactPhone
- Address
- UserId (Foreign Key)
- CreatedAt
- UpdatedAt

### LoyaltyPrograms Table
- Id (Primary Key)
- Name
- Description
- PointsRequired
- Rewards
- BusinessId (Foreign Key)
- CreatedAt
- UpdatedAt

## 🤖 AI Integration Details

### OpenRouter Configuration
- **Model**: `deepseek/deepseek-chat-v3-0324:free`
- **API**: OpenRouter AI
- **Features**: Business description generation, loyalty program suggestions

### AI Endpoints Usage
```json
// Generate Business Description
POST /api/ai/generate-business-description
{
  "businessName": "Coffee Shop",
  "industry": "Food & Beverage",
  "description": "A cozy coffee shop in downtown"
}

// Generate Loyalty Suggestions
POST /api/ai/generate-loyalty-suggestions
{
  "businessType": "Retail",
  "targetAudience": "Young professionals",
  "currentProgram": "Basic points system"
}
```

## 🧪 Testing

### Using Swagger UI
1. Open the application URL
2. Use the interactive Swagger interface
3. Test all endpoints with proper authentication

### Using VS Code REST Client
Use the provided `Poddy.http` file for testing endpoints directly in VS Code.

## 🔧 Development

### Project Structure
```
Poddy/
├── Controllers/     # API Controllers
├── Models/         # Entity Models
├── DTOs/          # Data Transfer Objects
├── Services/      # Business Logic
├── Data/          # Database Context
├── Middleware/    # Custom Middleware
└── Properties/    # Configuration
```

### Adding New Features
1. Create model in `Models/`
2. Add DTOs in `DTOs/`
3. Implement service in `Services/`
4. Create controller in `Controllers/`
5. Update database context if needed

## 📝 License

This project is licensed under the MIT License.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## 📞 Support

For support and questions, please open an issue on GitHub.

---

**Built with ❤️ using .NET 8 and OpenRouter AI**
