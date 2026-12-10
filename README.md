# Instagram – Social Media Platform

A full-stack social media platform inspired by Instagram, built using **ASP.NET Core Web API, Angular, Entity Framework Core, and Microsoft SQL Server**.

The application is designed to provide a modern social networking experience where users can create profiles, share posts and stories, interact with other users, discover content, and communicate through messaging.

## Project Overview

Instagram is a full-stack web application following a frontend-backend architecture. The backend provides RESTful APIs, business logic, authentication, and database operations, while the Angular frontend delivers a responsive and interactive user experience.

## Technology Stack

### Backend
- ASP.NET Core Web API
- C#
- .NET 11
- Entity Framework Core 11
- SQL Server
- JWT Authentication
- RESTful API Architecture

### Frontend
- Angular 22
- TypeScript
- HTML5
- SCSS
- Bootstrap
- Bootstrap Icons
- RxJS

### Development Tools
- Visual Studio Code
- SQL Server Management Studio
- Swagger UI
- Git and GitHub

## Features

### Authentication and User Management
- User registration and login
- JWT-based authentication
- Protected API endpoints
- User profiles
- Profile editing and profile image updates
- Account settings

### Posts and Content
- Create and publish posts
- Multiple media support
- Post details
- Like and unlike posts
- Comments on posts
- Save and unsave posts
- Home feed

### Stories
- Create and publish stories
- View stories
- Story viewing functionality

### Social Interactions
- Follow and unfollow users
- Follow requests
- Accept and reject follow requests
- Followers and following lists
- Block and unblock users

### Notifications
- User notifications
- Unread notification count
- Mark notifications as read
- Mark all notifications as read
- Delete notifications

### Messaging
- One-to-one messaging
- Group chat functionality

### Search and Discovery
- Search functionality
- Explore posts
- Suggested users
- Popular posts

## Application Architecture

The solution is organized into separate backend and frontend applications.

### Backend Structure

```text
Instagram.Backend/
├── Instagram.API/
├── Instagram.Application/
├── Instagram.Domain/
└── Instagram.Infrastructure/
```

- **API:** Controllers, HTTP endpoints, authentication and application configuration.
- **Application:** Business logic, services, DTOs and interfaces.
- **Domain:** Core entities and domain models.
- **Infrastructure:** Entity Framework Core, database configuration and repository implementations.

### Frontend Structure

```text
Instagram.Frontend/
└── src/
    └── app/
        ├── core/
        │   ├── guards/
        │   ├── interceptors/
        │   └── services/
        ├── features/
        │   ├── auth/
        │   ├── home/
        │   ├── profile/
        │   ├── posts/
        │   ├── stories/
        │   ├── follow/
        │   ├── notifications/
        │   └── explore/
        └── shared/
```

## Database

The application uses Microsoft SQL Server with Entity Framework Core for data access and database management.

Database name: `InstagramDB`

The backend uses Entity Framework Core migrations to manage database schema changes.

## Getting Started

### Prerequisites

- .NET SDK 11
- Node.js and npm
- Angular CLI 22
- SQL Server
- SQL Server Management Studio
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/Shreyashmoon123/Instagram-Social-Media-Platform.git
cd Instagram-Social-Media-Platform
```

### 2. Backend Setup

Navigate to the backend project:

```bash
cd Instagram.Backend
```

Restore dependencies:

```bash
dotnet restore
```

Configure your SQL Server connection string and JWT settings using your local configuration or .NET User Secrets.

Run the API:

```bash
dotnet run --project Instagram.API
```

The API is configured to run locally at:

```text
http://localhost:5046
```

Swagger documentation:

```text
http://localhost:5046/swagger
```

### 3. Frontend Setup

Open another terminal and navigate to the frontend:

```bash
cd Instagram.Frontend
```

Install dependencies:

```bash
npm install
```

Start the Angular development server:

```bash
ng serve
```

Open the application:

```text
http://localhost:4200
```

## API Base URL

```text
http://localhost:5046/api
```

## Development Status

This repository contains the current development snapshot of the Instagram social media platform. Backend modules and core frontend functionality have been implemented, with additional frontend modules and UI improvements being developed.

The project is being developed incrementally, with the goal of delivering a complete full-stack social media application.

## Future Enhancements

- Complete remaining frontend modules
- Improve responsive design for mobile and tablet devices
- Reels and short-video experience
- Real-time messaging improvements
- Media storage integration
- Performance and UI enhancements

## Author

**Shreyash Katiyar**

GitHub: [Shreyashmoon123](https://github.com/Shreyashmoon123)

---

⭐ If you find this project interesting, consider giving the repository a star!
