# MusicoStore

## Authors
- Pavel Kinc (493339)
- Ondřej Příhoda (540459)
- Timotej Hajduk (485341)

## Description
MusicoStore an electronic commerce platform for a company of the same name, which sells music-related products (microphones, DVDs, and instruments, ...). It is a web application written in C# as part of the PV179 subject, the final version of which will feature user-friendly interface with easy navigation through the products, filtering based on categories and manufacturers. MusicoStore will also allow customers access to user accounts complete with order history and other features. In addition, administrators will be able to modify various aspects of the products, including their assigned categories and manufacturers.

## Getting started

### Running the app (using Visual Studio)
1. Clone the project ```git clone https://gitlab.fi.muni.cz/xkinc/musicostore.git```

2. Check that all NuGet packages are correctly installed.

3. You can change the database in appsettings.json -> ```SQLite``` or ```MSSQL```. See [Project database configuration](#project-database-configuration) for more information.

4. Run migrations:
   - (```dotnet tool install --global dotnet-ef --version 7.*```)
   - ```dotnet ef database update -p DAL.MSSQL.Migrations -s WebAPI```
   - ```dotnet ef database update -p DAL.SQLite.Migrations -s WebAPI```
   - or do it through NPM console (set ```Default project``` to  ```DataAccessLayer``` and run the ```Update-Database``` command.

5. Run the project:
   - ```dotnet build```
   - ```dotnet run --project WebAPI``` or ```dotnet run --project WebMVC```
   - you can also run it through VS - click on the given project, select ```Select as Startup Project``` and then run the project with https

6. Use the app:
   - For WebAPI, open https://localhost:7104/swagger (the port number might be different). Before accessing the API using Swagger, authorize yourself using ```123```
   - For WebMVC, open https://localhost:7242/ (the port number might be different). To register as an Admin user, please refer to [WebMVC Admin account creation](#webmvc-admin-account-creation)

### Project database configuration
It is possible to run projects with SQlite database or MSSQL database. Using the project with MSSQL database requires its installation - [MSSQL](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Download the free specialized edition as 'DEVELOPER')

- To run the WebApi project with SQlite database open ```WebAPI/appsettings.json``` and set ```"DatabaseType": "SQLite"```. For MSSQL use ```"DatabaseType": "MSSQL"```.
- To run the WebMVC project with MSSQL database open the ```WebMVC/appsettings.json``` file and set ```"DatabaseType": "MSSQL"```. For SQlite use ```"DatabaseType": "SQLite"```.

### WebMVC Admin account creation
In the WebMVC part, users and administrators operate with different functionalities. Admins are capable of creating, modifying and deleting entities like categories, manufacturers, orders etc.

To create an admin account go to the register page, fill in your email and password and tick the ```IsAdmin``` checkbox. This checkbox is for demo purposes only and would not be present in a public version of the project.

## Project Structure
**DataAccessLayer:** DbContext for interaction with the database, models and data seeding

**BusinessLayer:** Services for both API & MVC, DTOs, Mappers

**DAL.MSSQL.Migrations:** Migrations for the MSSQL Database

**DAL.SQLite.Migrations:** Migrations for the SQLite Database

**TestUtilities:** Different helper methods and classes for BusinessLayer.Tests

**WebAPI:** Controllers for the API, Mappers + Login, Authentication & XML middleware

**WebMVC:** Models, Views and Controllers for the MVC application, Authentication

**BusinessLayer.Tests:** Mock tests for different BusinessLayer services 

## WebMVC brief feature overview
**User roles:** The app features two distinct user roles - User & Admin. Both of them can interact with the system in different ways.

**Admin section:** Administrators can edit, delete and create different entities using a special interface. They can also reset user passwords for other users.

**Search feature:** Users can search for products, categories and manufacturers using a unified search box and then directly access the given item.

**Product filtering & pagination:** Users can easily access all the products of the e-commerce platform neatly paginated. We also offer users the ability for filter products based on many different criteria.

**Caching:** Where applicable and logical, we tried to add caching to the different entities in our application in order to reduce the strain on the system.

**Cart & Order history:** Users can add products to a cart, where they can further edit or delete products in their order. When they are ready, the users can "pay" for the order after which it will appear in their order history.

**Request logging:** The application features an extension of the API logging middleware, which labels each request as [MVC] and sends it to the console

## Technical section

### Use-case diagram
![use_case_diagram.jpg](use_case_diagram.jpg)

### Entity relationship diagram
![data_model_diagram.png](data_model_diagram.png)