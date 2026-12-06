# Selenium End-to-End Tests

This project contains four browser-based end-to-end tests for the Meridian React application.

## Prerequisites

- .NET 8 SDK
- Google Chrome installed
- SQL Server and the `AcademicRecords_CodeFirst` database available
- Backend API running with IIS Express at `https://localhost:44382`
- React frontend running at `http://localhost:5173`
- Backend JWT User Secret configured as it is for the API project

## Tests

1. `Teacher_Can_Register_And_Login`
2. `Student_Can_Register_And_Login`
3. `Teacher_Can_Create_Update_And_Delete_Academic_Record`
4. `Student_Has_ReadOnly_Access_And_Can_Logout`

The CRUD test registers its own Student and reads the generated `userId` from the authenticated React application. It does not assume a pre-existing Student ID.

## Run

Open `StudentRecords.API.sln` in Visual Studio, restore NuGet packages, build the solution, start the API and React app, then run the Selenium tests from Test Explorer.

Selenium Manager (included with Selenium WebDriver) resolves a compatible ChromeDriver for the installed Chrome browser. An internet connection may be required the first time it downloads the driver.
