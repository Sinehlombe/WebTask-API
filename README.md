# Users and Tasks API

A complete ASP.NET Core Web API for managing users and their tasks, built as a technical assessment solution.

## 🚀 Features

- **User Management**: Full CRUD operations for users
- **Task Management**: Full CRUD operations for tasks  
- **Advanced Filtering**: Filter tasks by status, date, and assigned user
- **Entity Framework**: SQLite database with code-first migrations
- **Swagger Documentation**: Automatic API documentation
- **RESTful Design**: Clean, standards-compliant API endpoints

## 📋 API Endpoints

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


