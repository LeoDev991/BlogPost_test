# BlogPost API

A clean, modular and scalable API for creating blog posts and comments, following best practices in architecture, testing, validation and extensibility. Designed as a showcase for modern .NET backend development, this project is optimized for real-world scenarios while remaining lightweight and easy to run locally.

---

## Technologies Used

- **.NET 8**
- **Entity Framework Core** (InMemory for development/testing)
- **FluentValidation** (for input validation)
- **AutoMapper** (for DTO <-> Domain mapping)
- **xUnit** (unit testing framework)
- **Moq** (mocking dependencies)
- **FluentAssertions** (expressive assertions)
- **ASP.NET Core Web API**

---

## Architecture & Design Patterns

The application was structured using **clean architecture principles**, focusing on:

- **Separation of concerns**: Controllers, Services, Repositories, and Validators are isolated and testable.
- **Dependency Injection**: All services and repositories are injected using the built-in DI container.
- **Unit of Work Pattern**: Abstracts transactions and aggregates repositories.
- **Repository Pattern**: Abstracts data access layer, supports mocking and testing.
- **DTOs and Mapping**: Strong use of DTOs to isolate domain logic and control data exposure.
- **Validation Layer**: Uses FluentValidation to enforce input rules and ensure data integrity.

---

## Notes on Development vs. Production

- **Image Upload**:  
  For simplicity, uploaded images are currently stored in the project root directory.  
  > In a production environment, this should be replaced by cloud storage such as **Azure Blob Storage** or **Amazon S3**.

- **Database**:  
  The project uses an **InMemory database** to speed up development and simplify testing.  
  > In production, you should switch to a robust database like **PostgreSQL**, **SQL Server**, or **MongoDB**, depending on your requirements.

---

## Validation Rules

- `CreateBlogPostDto`
  - Title is required and limited to 100 characters.
  - Content is required.
  - Image (optional): Must be a valid image file (`.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.webp`) and less than 10MB.

- `CreateCommentDto`
  - Content is required and must not exceed 500 characters.

---

## Testing

All core functionalities are covered by unit tests, including:

- Services
- Validators
- Repository calls
- Validation errors

To run all tests:

```bash
dotnet test
```

---

## How to Run the Project

1. **Clone the repository**

```bash
git clone https://github.com/LuanDucate/BlogPost_test.git
cd blogpost-api
```

2. **Restore dependencies**

```bash
dotnet restore
```

3. **Run the application**

```bash
dotnet run
```

4. **Access the API**

Once the server is running, navigate to:

```
https://localhost:7054/swagger
```

> Swagger UI is enabled for easy testing and documentation of endpoints.

---

## API Features

- ✅ Create blog posts with optional image uploads
- ✅ Add comments to blog posts
- ✅ Full validation on all inputs
- ✅ Well-tested services and logic
- ✅ Swagger support for testing the API

---

## Final Notes

This project was developed to demonstrate a high standard of code quality for an international backend position.  
It prioritizes **testability**, **clean code**, **scalability**, and **real-world architecture** patterns commonly used in enterprise systems.

---

### Coding Challenge

You are tasked with designing and implementing a RESTful API for managing a simple blogging platform.  
The core functionality of this platform includes managing blog posts and their associated comments.

**Requirements:**

**Data Models:**
- Create two data models: `BlogPost` and `Comment`.  
  A `BlogPost` has a `title` and `content`, and each blog post can have multiple `Comment` objects associated with it.

**API Endpoints:**
- `GET /api/posts`: This endpoint should return a list of all blog posts, including their titles and the number of comments associated with each post.
- `POST /api/posts`: Create a new blog post.
- `GET /api/posts/{id}`: Retrieve a specific blog post by its ID, including its title, content, and a list of associated comments.
- `POST /api/posts/{id}/comments`: Add a new comment to a specific blog post.

**Challenge Submission:**

Please send an email to the hiring manager including a GitHub link to the code you created at your earliest convenience.  
Bear in mind that the code should be production ready, but it's okay to not complete it in full.  
Please don't dedicate more than 4 hours to work on this project.  
Please add a README with instructions to run it, and what would be your next steps if you had more time available.