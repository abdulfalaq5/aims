## AIMS for HCML


## Edit cron schedule 
in https://www.freeformatter.com/cron-expression-generator-quartz.html
see appsettings.json in section Quartz


# to run locally
Make sure connection string are correct in appsettings.Development.json
Run  `dotnet ef database update -p .\HCML.Data\HCML.Data.csproj -s .\HCML.Web\HCML.Web.csproj` in terminal
Open HCML.sln in Visual Studio 2022
Debug on Visual Studio 2022

# how to run in local
1. open project in visual studio 2022 and restore package nuget
1. restore db or run migrations `dotnet ef database update -p .\HCML.Data\HCML.Data.csproj -s .\HCML.Web\HCML.Web.csproj`
1. run `npm install`
1. run `npm run gulp`