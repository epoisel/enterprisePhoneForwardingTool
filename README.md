# Ten4 Phone Forward Automation System

An automated phone forwarding management system for help desk agents to schedule and manage phone forwards across clinic locations using the Ten4 phone system.

## 🎯 Project Goal

Eliminate manual phone unforwarding tasks by automating the scheduling and execution of phone forward/unforward operations, reducing help desk ticket queue overhead.

## 🏗️ Architecture

- **Frontend:** React 18 + TypeScript + Vite
- **Backend:** ASP.NET Core 8.0 Web API + C#
- **Database:** SQL Server with Entity Framework Core
- **Scheduler:** Hangfire for background job processing
- **API Integration:** Ten4 Phone System API (pending access)

## 📁 Project Structure

```
ten4/
├── frontend/              # React frontend application
│   ├── src/
│   │   ├── components/   # Reusable UI components
│   │   ├── pages/        # Page components
│   │   ├── services/     # API client services
│   │   ├── hooks/        # Custom React hooks
│   │   ├── types/        # TypeScript type definitions
│   │   └── utils/        # Helper functions
│   └── package.json
│
├── backend/
│   └── PhoneForwardAPI/   # ASP.NET Core Web API
│       ├── Controllers/   # API endpoints
│       ├── Models/        # Entity models
│       ├── Services/      # Business logic
│       ├── Data/          # EF Core DbContext
│       ├── Jobs/          # Hangfire background jobs
│       └── Program.cs
│
├── PROJECT_OVERVIEW.md    # Detailed project documentation
├── Ten4PhoneForward.sln   # .NET solution file
└── README.md              # This file
```

## 🚀 Getting Started

### Prerequisites

- **Node.js** 18+ and npm
- **.NET 8 SDK**
- **SQL Server** (LocalDB, Express, or full version)
- **Git**

### Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

The frontend will be available at `http://localhost:5173`

### Backend Setup

```bash
cd backend/PhoneForwardAPI
dotnet restore
dotnet run
```

The API will be available at `https://localhost:7000` (and `http://localhost:5000`)

### Database Setup

1. Update connection string in `appsettings.json`
2. Run migrations:
```bash
cd backend/PhoneForwardAPI
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 📋 Core Features

### ✅ Current Features (In Development)
- [ ] Oracle number search
- [ ] Phone selection interface
- [ ] Forward creation with destination number
- [ ] Scheduled unforward setup
- [ ] Active forwards dashboard
- [ ] Background job processing (Hangfire)
- [ ] Error notification system
- [ ] Audit logging

### 🔮 Planned Features
- [ ] Ten4 API integration (once access granted)
- [ ] Email/SMS notifications
- [ ] Bulk forward operations
- [ ] Forward templates
- [ ] Advanced reporting
- [ ] Mobile responsive design

## 🔧 Development Workflow

### Adding New Features

1. Update `PROJECT_OVERVIEW.md` with feature details
2. Create database migrations if needed
3. Implement backend API endpoints
4. Add frontend UI components
5. Test integration
6. Update documentation

### API Development (Without Ten4 Access)

Currently using mock Ten4 API responses for development. Once API access is granted:
1. Update `Ten4ApiClient` service with actual endpoints
2. Configure authentication (API key/OAuth)
3. Update request/response models
4. Test thoroughly with staging environment

## 🧪 Testing

### Frontend
```bash
cd frontend
npm run test
```

### Backend
```bash
cd backend/PhoneForwardAPI
dotnet test
```

## 📦 Deployment

### Frontend
```bash
cd frontend
npm run build
# Deploy dist/ folder to web server
```

### Backend
```bash
cd backend/PhoneForwardAPI
dotnet publish -c Release
# Deploy to IIS or hosting platform
```

## 🔐 Environment Variables

### Backend (`appsettings.json` / Environment)
```
ConnectionStrings__DefaultConnection  - SQL Server connection string
Ten4Api__BaseUrl                      - Ten4 API base URL
Ten4Api__ApiKey                       - Ten4 API authentication key
Jwt__SecretKey                        - JWT signing key
Email__SmtpServer                     - SMTP server for notifications
Email__FromAddress                    - Sender email address
```

### Frontend (`.env`)
```
VITE_API_BASE_URL                     - Backend API URL
```

## 📚 Documentation

- **[PROJECT_OVERVIEW.md](PROJECT_OVERVIEW.md)** - Comprehensive project documentation with architecture, database schema, API structure, and development phases
- **API Documentation** - Available at `/swagger` when running backend in Development mode

## 🤝 Contributing

### Code Style
- **Frontend:** Follow ESLint configuration
- **Backend:** Follow standard C# conventions
- Use meaningful variable/function names
- Add comments for complex logic
- Write unit tests for new features

### Git Workflow
1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes and commit: `git commit -m "Add feature description"`
3. Push to branch: `git push origin feature/feature-name`
4. Create pull request for review

## ⚠️ Important Notes

- **Ten4 API Access:** Currently in development without API access. Using mock responses.
- **Error Handling:** Comprehensive error handling and retry logic implemented for production reliability
- **Security:** Never commit sensitive data (API keys, connection strings) to version control
- **Time Zones:** Ensure proper time zone handling for scheduled unforwards across clinics

## 📞 Support

For questions or issues:
1. Check `PROJECT_OVERVIEW.md` for detailed documentation
2. Review existing issues/tickets
3. Contact help desk team lead

## 📄 License

Internal company project - All rights reserved

---

**Project Status:** Initial Setup Complete - Development Phase  
**Last Updated:** December 12, 2025

