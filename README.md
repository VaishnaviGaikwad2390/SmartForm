# SmartForm – Dynamic Form Management System

SmartForm is a dynamic, database-driven form application developed using **.NET 8 Web API**, **SQL Server**, and **React**. Form fields, validation rules, dropdown values, and default settings are managed through backend configuration, allowing form updates without changing frontend code.

## Features

* Dynamic form generation from API configuration
* JWT-based authentication and authorization
* Client-side and server-side validation
* Required field indicators and inline error messages
* Dynamic dropdown options and default values
* Swagger/OpenAPI documentation
* SQL Server database integration
* Docker support and unit testing

## API Endpoints

* **POST `/api/auth/login`** – User authentication
* **GET `/api/form-config`** – Retrieve form configuration
* **POST `/api/form-submit`** – Validate and save form data

## Running the Application

### Backend

```powershell
dotnet restore
dotnet ef database update
dotnet run --project SmartForm.Api
```

API URL: `http://localhost:5000`

Swagger: `http://localhost:5000/swagger`

### Demo Credentials

| Username | Password |
| -------- | -------- |
| demo     | Demo@123 |

### Frontend

```powershell
cd client
npm install
npm run dev
```

Frontend URL: `http://localhost:5173`

## Project Structure

```text
SmartForm.Api/            # API Controllers, JWT, Swagger
SmartForm.Core/           # Entities and DTOs
SmartForm.Infrastructure/ # Database and Services
SmartForm.Tests/          # Unit Tests
client/                   # React Frontend
database/                 # SQL Schema & JSON Schema
README.md
```

## Deliverables

* Dynamic Form UI
* Form Configuration API
* Form Submission API
* Database Schema & JSON Schema
* Setup Documentation

This project demonstrates a scalable and configurable form architecture where form changes can be managed entirely through database configuration without requiring frontend modifications.
