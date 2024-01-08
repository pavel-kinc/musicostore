# MusicoStore

## Authors
- Pavel Kinc (493339)
- Ondřej Příhoda (540459)
- Timotej Hajduk (485341)

## Description
MusicoStore an electronic commerce platform for a company of the same name, which sells music-related products (microphones, DVDs, and instruments, ...). It is a web application written in C# as part of the PV179 subject, the final version of which will feature user-friendly interface with easy navigation through the products, filtering based on categories and manufacturers. MusicoStore will also allow customers access to user accounts complete with order history and other features. In addition, administrators will be able to modify various aspects of the products, including their assigned categories and manufacturers.

## Prerequisites
Using the project with MSSQL database requires you to have it installed - [MSSQL](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Downloadd the free specialized edition as 'DEVELOPER')

## Project Structure
    - DataAccessLayer
    - BusinessLayer
    - DAL.MSSQL.Migrations
    - DAL.SQLite.Migrations
    - TestUtilities
    - WebAPI
    - WebMVC
    - BusinessLayer.Tests

## Project database configuration
It is possible to run projects with SQlite database or MSSQL database.
- To run the WebApi project with SQlite database open WebAPI/appsettings.json and set "DatabaseType": "SQLite". For MSSQL use "DatabaseType": "MSSQL".
- To run the WebMVC project with MSSQL database open the WebMVC/appsettings.json file and set "DatabaseType": "MSSQL". For SQlite use "DatabaseType": "SQLite".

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


## WebMVC Admin account creation
In the WebMVC part, users and administrators operate with different functionalities. Admins are capable of creating, modifying and deleting entities like categories, manufacturers, orders etc.

To create an admin account go to register page, fill in your email and enter a password with prefix ML3* (e.g. ML3*automoto). Lastly click the IsAdmin checkbox and register button afterwards.

## Technical section

### Use-case diagram
![use_case_diagram.jpg](use_case_diagram.jpg)

### Entity relationship diagram
![data_model_diagram.png](data_model_diagram.png)