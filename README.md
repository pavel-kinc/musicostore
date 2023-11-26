# MusicoStore
## Description
MusicoStore an electronic commerce platform for a company of the same name, which sells music-related products (microphones, DVDs, and instruments, ...). It is a web application written in C# as part of the PV179 subject, the final version of which will feature user-friendly interface with easy navigation through the products, filtering based on categories and manufacturers. MusicoStore will also allow customers access to user accounts complete with order history and other features. In addition, administrators will be able to modify various aspects of the products, including their assigned categories and manufacturers.

## Getting started (using Visual Studio)
1. Clone the project ```git clone https://gitlab.fi.muni.cz/xkinc/musicostore.git```

2. Check that all NuGet packages are correctly installed. Install Mssql.
3. Run migrations:
   - Set WebAPI as a startup project.
   - Open Package Manager Console, Set Default Project in PMC to DataAccessLayer.
   - Run the ```Update-Database``` command.
4. Run the project:
   - Set WebAPI as a startup project.
   - Build & run the project.
5. Use the app:
   - Open https://localhost:7104/swagger (the port number might be different, check terminal).
   - Before accessing the API using Swagger, authorize yourself using ```123```
6. Application:
   - WebAPI contains middlewares (custom logging and authentication), models, controllers and application settings
   - DataAcessLayer contains seeding, models and data setup
   - Infrastructure is not used yet