# AuthSystem — ASP.NET Core Identity Login & Registration System

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-blue?style=flat&logo=microsoft)
![EF Core](https://img.shields.io/badge/Entity_Framework-Core-orange?style=flat)
![SQLite](https://img.shields.io/badge/Database-SQLite-lightblue?style=flat&logo=sqlite)

> **Project 3** — Secure User Registration & Login System using ASP.NET Core Identity with role-based authentication and a premium dark UI.

---

## 🚀 Features

- ✅ **User Registration** with full form validation
- 🔐 **Secure Login** — passwords hashed with PBKDF2 (built-in Identity)
- 👥 **Role-Based Authorization** — Admin, Manager, User roles
- 🛡️ **Role-Specific Dashboards** — each role sees different content
- 👨‍💼 **Admin Panel** — manage users, change roles, delete accounts
- 🍪 **Cookie Session Management** — 8-hour sliding expiry, HTTP-Only
- 🔒 **Anti-CSRF Protection** — Anti-Forgery tokens on all forms
- 🔒 **Account Lockout** — 5 failed attempts → 5-minute lockout
- 🎨 **Premium Dark UI** — glassmorphism, animated cards, responsive

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 9 MVC |
| Auth System | ASP.NET Core Identity |
| Database | Entity Framework Core + SQLite |
| UI | Vanilla CSS Dark Theme + Bootstrap Icons |
| Password Hashing | PBKDF2 (built into Identity) |

---

## 📁 Project Structure

```
AuthSystem/
├── Controllers/
│   ├── AccountController.cs     ← Register, Login, Logout
│   ├── DashboardController.cs   ← Role-based dashboards
│   └── AdminController.cs       ← User management (Admin only)
├── Data/
│   └── ApplicationDbContext.cs  ← EF Core + Identity context
├── Models/
│   └── ApplicationUser.cs       ← Extended IdentityUser
├── ViewModels/
│   ├── RegisterViewModel.cs
│   ├── LoginViewModel.cs
│   └── UserManagementViewModel.cs
├── Views/
│   ├── Account/                 ← Login, Register, AccessDenied
│   ├── Dashboard/               ← Admin, Manager, User dashboards
│   └── Admin/                   ← ManageUsers panel
├── wwwroot/css/site.css         ← Premium dark theme
└── Program.cs                   ← DI, Identity config, Admin seed
```

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)

### Run Locally

```bash
# Clone the repository
git clone https://github.com/presidentsalim/asp-net-auth-system.git
cd asp-net-auth-system/AuthSystem

# Run (migrations + admin seed happen automatically)
dotnet run --urls "http://localhost:5050"
```

Open **http://localhost:5050** in your browser.

---

## 🔑 Default Admin Credentials

| Field | Value |
|---|---|
| Email | `admin@auth.com` |
| Password | `Admin@123` |

> The admin account is **automatically seeded** on first run.

---

## 📚 Concepts Demonstrated

| Concept | Implementation |
|---|---|
| Password Encryption | PBKDF2 via `UserManager.CreateAsync()` |
| Form Validation | Data Annotations + `ModelState.IsValid` |
| Role-Based Auth | `[Authorize(Roles="Admin")]` attribute |
| Session Management | Cookie auth with `ConfigureApplicationCookie()` |
| Anti-CSRF | `[ValidateAntiForgeryToken]` + `@Html.AntiForgeryToken()` |
| Account Lockout | `options.Lockout.MaxFailedAccessAttempts = 5` |

---

## 🖼️ Screenshots

| Login Page | Admin Dashboard | User Management |
|---|---|---|
| Dark glassmorphism form | Stats + role info | Full user table with role change |

---

## 📄 License

MIT License — free to use for learning purposes.

---

*Built with ❤️ using ASP.NET Core Identity*
