🚀 BirFikrimVar – Idea Sharing Web Application

**BirFikrimVar** (Turkish for *“I Have an Idea”*) is a web platform that allows users to share ideas as posts. Users can register, log in, create public or private posts, like other posts, comment, and manage their content.  
This project is built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server** following the MVC architecture.

---

## ✅ Features

- 🔐 User Registration & Login  
- 📝 Create, Edit, Delete Posts (CRUD)  
- 🌍 Public or Private Post Visibility  
- 👤 My Posts Page (Only user’s posts)  
- 👍 Like System (Each user can like only once per post)  
- 💬 Comment System  
- 🔎 Search posts by Title or Content  
- 🎯 Dynamic Navbar (Shows Login/Register only if not logged in)   
- 🗄 EF Core Code-First Migrations  
- 📱 Responsive UI using Bootstrap 5

---

## 🛠 Technologies Used

| Technology            | Purpose                          |
|-----------------------|----------------------------------|
| C# (.NET 8)           | Backend Programming Language     |
| ASP.NET Core MVC      | Web Framework                    |
| Entity Framework Core | ORM (Database Communication)     |
| SQL Server            | Database                         |
| Razor Pages           | View Template Engine             |
| Bootstrap 5           | Frontend Responsiveness          |
| Visual Studio 2022    | IDE                              |

---
## 📁 Project Structure
BirFikrimVar/
│
├── Controllers/
│   ├── AccountController.cs         # Login, Register, Logout
│   ├── PostController.cs            # CRUD, Like, Comment, MyPosts
│
├── Models/
│   ├── User.cs                      # Users table
│   ├── Post.cs                      # Posts table
│   ├── Comment.cs                   # Comments table
│   ├── Like.cs                      # Likes table
│
├── Data/
│   └── ApplicationDbContext.cs      # EF Core DbContext (tables + relations)
│
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   └── Post/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Details.cshtml
│       └── MyPosts.cshtml
│
├── wwwroot/                         # CSS, JS, Bootstrap, images
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json                 # Database connection
├── Program.cs
└── README.md


