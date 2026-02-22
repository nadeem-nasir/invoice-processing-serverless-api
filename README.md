# Title
How to Build a Serviceless API with Azure Function Isolated, .NET 8.0,EF 8.0, SQL input and output bindings and SQL Database
# Introduction 
In this case study, you will learn how to use .NET 8.0 and Entity Framework (EF) 8.0 to build a serviceless API with Azure Function Isolated. You will also explore some advanced topics such as:
- How to use EF 8.0 in Azure Function Isolated to perform data access and migrations
- How to convert Razor View to HTML string without using a controller in a non-web context and render partial view to string outside controller context
- How to use SQL input and output bindings to interact with SQL Database
- How to use design time DB context in Azure Function Isolated to scaffold models and migrations
- How to integrate ASP.NET features such as model binding in Azure Function Isolated
- How to map entities to DTOs using custom mapper and switch expression 
- How to use Use .http files in Visual Studio to send HTTP requests and test azure function 
# Preqrequisites
- Azure subscription
- Visual Studio 2022 or later 
- .NET 8.0
- Azure Functions Core Tools v4.x
- Azure development workload in Visual Studio
- SQL database 
- html to pdf converter is in anoter function app and it is not included in this case study.
- Azure storage account
- Visual studio user need to have access to the key vault. see bicep template for more details.
- In visual studio under tools-> options->Azure Service Authentication, select the account that has access to the key vault.
- Function app in azure portal need to have access to the key vault. see bicep template for more details.
- Bicep template sets the function app identity to system assigned, role assignment to the key vault and add SqlConnectionString Configuration in Function Apps with KeyVault references.
# Azure resources used in the project
- Azure Function App in .NET 8.0, isolated worker process  Linux OS, 
- Azure hosting plan
- Azure Confugurations in Bicep template
- Azure Storage
- Azure blob storage
- Azure Storage account role assignment in Bicep template
- Azure key vault
- Azure key vault references in Bicep template
- Azure SQL Database
- Azure SQL User and password from key vault in Bicep template
- Azure key vault role assignment in Bicep template
# To run the application locally
- Clone the repository
- Open the solution in Visual Studio 2022 or later
- Rename template.local.settings.json to local.settings.json
- Update the connection string in local.settings.json or in appsettings.json
- Build the solutio and wait to restore packages
- Bicep template deploy all the required resources and also set the required configurations. so it is easy to deploy the infrastructure and test the application
# Database migration using Package Manager Console in Visual Studio
- In the Package Manager Console, run the following command to create the migration:
``` 
Add-Migration initial -OutputDir "Database/Migrations" 
```
- In the Visual studio Package Manager Console, run the following command to create the database:
```
Update-Database
```
- Ignore the warning about the missing connection string in package manager console such as:
```
An error occurred while accessing the Microsoft.Extensions.Hosting services. Continuing without the application service provider. Error: Value cannot be null. (Parameter 'sqlConnectionString')
```

# Database migration using .NET CLI,  EF tool 
- Install the dontnet-ef tool using windows command prompt:: 
```
dotnet tool install --global dotnet-ef --version 8.0.0
```
- Set the connection string for migration in environment variable. run the following command in the windows command prompt:	
```
set SqlConnectionString=Data Source=.;database=Invoicedb;Trusted_Connection=yes;TrustServerCertificate=true
```
- Create the initial migration using the following command:
```
dotnet ef migrations add initial --output-dir "Database/Migrations"
```
- Apply the migration using the following command:
```
dotnet ef database update
```
- It is possible to apply the migration and create the database using ApplyMigrations() method in StartupExtensions.cs
- To populate the database with some initial data by using the SeedData() method in StartupExtensions.cs. To do this, you need to uncomment the following line in program.cs. This will run the migration and insert the seed data:
```
 .Build()
 .ApplyMigrations()
 .SeedData();
```
- .http files are included in Requests folder to test the API. 
# Deploying Azure Function Apps using Azure DevOps
- Azure subscription
- Deploy infrastructure using Azure Bicep temnplate from infra folder
- Create a new project in Azure DevOps or GitHub
- Create a new service connection in Azure DevOps or GitHub
- Create variables group in Azure DevOps or GitHub
- Create a new pipeline in Azure DevOps or GitHub using the pipelines.yaml file from deploy folder
- Push the code to the repository
# Learning Outcomes of the Case Study 
- How to use EF 8.0 in Azure Function Isolated to perform data access and migrations, and how to use design time DB context to scaffold models and migrations.
- How to convert Razor View to HTML string without using a controller in a non-web context, and how to render partial view to string outside controller context without using anyother package.
- How to use SQL input and output bindings to interact with Azure SQL Database, and how to configure the connection string and the binding attributes.
- How to integrate ASP.NET features such as model binding in Azure Function Isolated.
- How to map entities to DTOs using custom mapper and switch expression.
- How to use .http files in Visual Studio to send HTTP requests and test azure function.
- How to deploy Azure Function Apps using Azure DevOps, and how to use Azure Pipelines to create a continuous integration and continuous delivery (CI/CD) pipeline.
- How to use Azure Bicep to deploy Azure resources.
- How to use Azure Function Apps to create and run serverless functions in the cloud.
- How to use Azure Functions Core Tools to develop and test azure functions locally, and how to use Visual Studio and Visual Studio Code to create and debug azure functions projects.
- How to use .NET 8.0 to write modern and performant code, and how to use C# 10 features such as global using, primary constructor, record, init-only property, pattern matching, and nullable reference type.
- How to use Entity Framework 8.0 to access and manipulate data using LINQ, async, extension methods, and repository pattern, and how to use EF configuration to configure the database provider, connection string.
- How to use Pagination in EF 8.0 to return a subset of data from the database.
- How to write extension method to parse HttpRequestData to a model.
- How to use fluent validation to validate models.
- How to use Bogus to generate fake data.
- Example of razor view to html to generate pdf file for invoice.
- How to use ContextFactory to create a new instance of DbContext with read-only access or write access to the database in EF.
- How to apply multiple output bindings in Azure Function Isolated.
- How to configure sql connection string in azure function appsettings using azure bicep.
- How to write Extension methods on IHost to apply migrations and seed data.
- How to use blob input binding to read a file from Azure Blob Storage.
- how to merge appsettings in bicep template and ratain previous deployment.
# Extend the Case Study: Todo For Learning 
- Deploy the infrastructure using Azure Bicep template
- Update AzureWebJobsStorage ,SqlConnectionString,APPINSIGHTS_INSTRUMENTATIONKEY and run the application locally
- Apply the migration and create the database using ApplyMigrations() method 
- Seed the database with some initial data by using the SeedData() method 
- Send request to the function app using .http files in Requests folder
- Add a new function in UserFunctions.cs to get user invoice. The function should take the user id as a parameter and return the user invoice.
