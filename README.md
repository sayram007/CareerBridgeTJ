# CareerBridge TJ

## About the Project

CareerBridge TJ is a web application designed to help people find job opportunities and allow employers to publish job vacancies in Tajikistan.

The project also provides a skill assessment feature to help users evaluate their professional skills.

## Main Features

- User registration and login
- View and search job vacancies
- Add new job vacancies
- View detailed job information
- Apply for job vacancies
- Skill assessment
- View skill assessment history
- View submitted job applications

## Technologies Used

- C#
- ASP.NET Core MVC
- HTML
- CSS
- JavaScript
- Entity Framework Core
- Microsoft SQL Server LocalDB

## Database

The project uses Microsoft SQL Server LocalDB.

Database name: `CareerBridgeDB`

Entity Framework Core is used to connect the application to the database.

## How to Run the Project

### Requirements

- .NET 10 SDK
- Microsoft SQL Server LocalDB
- Visual Studio or Visual Studio Code

### Installation Steps

1. Clone the repository:

```bash
git clone https://github.com/sayram007/CareerBridgeTJ.git
```

2. Open the project folder:

```bash
cd CareerBridgeTJ
```

3. Restore the project packages:

```bash
& "C:\Program Files\dotnet\dotnet.exe" restore
```

4. Apply database migrations:

```bash
& "C:\Program Files\dotnet\dotnet.exe" ef database update
```

5. Run the application:

```bash
& "C:\Program Files\dotnet\dotnet.exe" run
```

6. Open the local address shown in the terminal in your browser.

## Project Purpose

The purpose of CareerBridge TJ is to create a convenient platform that connects job seekers and employers and helps users discover new professional opportunities.

---

**Project:** CareerBridge TJ  
**Framework:** ASP.NET Core MVC  
**Database:** Microsoft SQL Server LocalDB  
**Language:** C#
