

A complete ASP.NET Core Web API for managing users and their tasks, built as a technical assessment solution.



- **User Management**: Full CRUD operations for users
- **Task Management**: Full CRUD operations for tasks  
- **Advanced Filtering**: Filter tasks by status, date, and assigned user
- **Entity Framework**: SQLite database with code-first migrations
- **Swagger Documentation**: Automatic API documentation
- **RESTful Design**: Clean, standards-compliant API endpoints



### Users Controller
- `GET /api/Users` - Get all users
- `GET /api/Users/{id}` - Get user by ID
- `POST /api/Users` - Create a new user
- `PUT /api/Users/{id}` - Update a user
- `DELETE /api/Users/{id}` - Delete a user

### Tasks Controller  
- `GET /api/Tasks` - Get all tasks
- `GET /api/Tasks/{id}` - Get task by ID
- `POST /api/Tasks` - Create a new task
- `PUT /api/Tasks/{id}` - Update a task
- `DELETE /api/Tasks/{id}` - Delete a task
- `GET /api/Tasks/active` - Get all active tasks (not expired)
- `GET /api/Tasks/expired` - Get all expired tasks
- `GET /api/Tasks/date/{date}` - Get tasks by specific date
- `GET /api/Tasks/user/{userId}` - Get tasks by assigned user


 ASP.NET Core 8.0
 SQLite with Entity Framework Core
 Entity Framework Core 9.0
 Swagger/OpenAPI
 None (optional enhancement)
 
```bash
   git clone https://github.com/Sinehlombe/WebTask-API.git.git
   cd WevTask-API

dotnet restore
dotnet build
dotnet ef database update
dotnet run

 API: http://localhost:5035

Swagger UI: http://localhost:5035/swagger

Id: int (Primary Key)
Username: string (Required)
Email: string (Required)  
Password: string (Required)

Id: int (Primary Key)
Title: string (Required)
Description: string
AssigneeId: int (Foreign Key to Users)
DueDate: DateTime (Required)

curl -X POST "http://localhost:5035/api/Users" \
  -H "Content-Type: application/json" \
  -d '{"username": "johnsmith", "email": "john@email.com", "password": "SecurePass123!"}'

curl -X POST "http://localhost:5035/api/Tasks" \
  -H "Content-Type: application/json" \
  -d '{"title": "Complete Project", "description": "Finish API documentation", "assigneeId": 1, "dueDate": "2024-12-31T00:00:00Z"}'

curl "http://localhost:5035/api/Tasks/active"

WebTaskAPI/
├── Controllers/
│   ├── UsersController.cs
│   └── TasksController.cs
├── Models/
│   ├── User.cs
│   ├── TaskItem.cs
│   └── AppDbContext.cs
├── Migrations/
│   └── (Entity Framework migration files)
├── Program.cs
├── appsettings.json
└── WebTaskAPI.csproj

dotnet ef migrations add MigrationName
dotnet ef database update
dotnet test

