# MusicoStore
## Description
MusicoStore an electronic commerce platform for a company of the same name, which sells music-related products (microphones, DVDs, and instruments, ...). It is a web application written in C# as part of the PV179 subject, the final version of which will feature user-friendly interface with easy navigation through the products, filtering based on categories and manufacturers. MusicoStore will also allow customers access to user accounts complete with order history and other features. In addition, administrators will be able to modify various aspects of the products, including their assigned categories and manufacturers.

## Getting started (using Visual Studio)
1. Clone the project ```git clone https://gitlab.fi.muni.cz/xkinc/musicostore.git```
2. Check that all NuGet packages are correctly installed.
3. You can change database in appsettings.json -> ```SQLite``` or ```MSSQL```. If you want to use MSSQL, install it.
4. Run migrations:
   - (```dotnet tool install --global dotnet-ef --version 7.*```)
   - ```dotnet ef database update -p DAL.MSSQL.Migrations -s WebAPI```
   - ```dotnet ef database update -p DAL.SQLite.Migrations -s WebAPI```
   - or do it through NPM console
5. Run the project:
   - ```dotnet build```
   - ```dotnet run --project WebAPI``` or ```dotnet run --project WebMVC```
   - you can also run it through VS - choose project and run with https
6. Use the app:
   - Open https://localhost:7104/swagger (the port number might be different, check terminal).
   - Before accessing the API using Swagger, authorize yourself using ```123```
7. Application:
   - WebAPI contains middlewares (custom logging and authentication), models, controllers and application settings
   - DataAcessLayer contains seeding, models and data setup
   - WebMVC contains authentization, web application

## Project Structure
    - DataAccessLayer
    - BusinessLayer
    - DAL.MSSQL.Migrations
    - DAL.SQLite.Migrations
    - TestUtilities
    - WebAPI
    - WebMVC
    - BusinessLayer.Tests
