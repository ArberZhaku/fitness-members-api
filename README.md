# Fitness Members API

This is my final project for Programming in .NET

It is a web API for managing fitness members and fitness classes

I built it using C# and ASP.NET Core 9 with PostgreSQL as the database

## Technologies used

C#  
ASP.NET Core 9  
Entity Framework Core  
PostgreSQL  
ASP.NET Core Identity  
JWT authentication  
Swagger

## What the API can do

Register and login users

Get a JWT token for authentication

Add new fitness members

View all members

Search members by last name

Get a member by ID

Update member information

Delete members (admin only)

Assign roles to users (admin only)

Connect members with fitness classes

## API endpoints

### Authentication

`POST /api/Auth/register` – Register a new user

`POST /api/Auth/login` – Login and get a token

`POST /api/Auth/assign-role` – Assign a role to a user

`GET /api/Auth/me` – Get information about the logged in user

### Members

`GET /api/Members` – Get all members

`GET /api/Members/{id}` – Get member by ID

`POST /api/Members` – Add a new member

`PUT /api/Members/{id}` – Update a member

`DELETE /api/Members/{id}` – Delete a member

You can also search members by last name using:

`/api/Members?lastName=Zhaku`

## How to run

1. Clone or download the project
2. Open the solution in Visual Studio
3. Create a PostgreSQL database called `fitness_members_db`
4. Change the database connection string in `appsettings.json` to match your PostgreSQL setup
5. Run the database migrations using:

```powershell
Update-Database
```

6. Start the project
7. Open Swagger to test the API:

`https://localhost:7217/swagger`

## Authentication

Some endpoints need a JWT token

First register or login then copy the token and click the Authorize button in Swagger

The API has two roles: admin and member

Admin can manage members and assign roles while member can view and manage member records but cannot delete them

## Database

The database includes members fitness classes and the tables used by ASP.NET Identity

I also added 3 fitness classes as sample data

---

Arber Zhaku - ID:132495