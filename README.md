# TaskManagement

This is a demo project for a WebAPI endpoints that manages users and tasks. 

## Project Description
This is a .NET 8 WebAPI project that uses in-memory database, JWT authentication and .NET identity to manage authentication and authorization

The project will allow consumers to perform the following: 
- Users CRUD operations:
-   ListAll, GetById, Update, Delete
-   Register a user with or without roles
-   Login (includes generating a JWT token and returning it to the caller). Token will include the roles and user ID in the claims

-  Task CRUD operations:
-    ListAll, GetById, Create, Update, Delete
-    role based authorization is applied to individual action methods.
-    certain request will behave differently based on the user role (ADMIN vs USER).  

- Swagger/OpenAPI is integrated with the authentication so it will allow you to login via swagger to be able to use the endpoints.


## Project Setup
- clone the project `git clone https://github.com/abdzubaidi/TaskManagementV1.git`
- restore and build the project (**dotnet restore dotnet build**) or via visual studio 
- run the project (**dotnet run**) or via visual studio
- run the tests (**dotnet test**) or via test explorer in visual studio

## Technical details
Once project is initializing, 3 tasks and 2 users will be seeded into the in-memory database. 
Users are: 
- admin@tasks.com / pass@123  (ADMIN role)
- user@tasks.com / pass@123   (USER role)

You can use those two users to login in swagger and perform different operations. 

In order to test the functionality of a user with USER role can only update/retrieve his own task. You need to perform the following: 
- Login as admin
- Create a task and populate the 'AssignedTo' field with a user ID that has a (USER role)
- Login as the user with (USER role)
- try to retrieve the recently created task (you should be able to retrieve it and update it is status)
- try to retrieve another task that is not assigned to you, you should get not found 404 error. 
