\# ValidationTrack



\*\*Developer:\*\* Adam Lundquist  

\*\*Course:\*\* CSCI499 Capstone Project



\## Project Overview



ValidationTrack is a web application I developed to help organize validation projects, testing results and issues found during testing. The idea came from the type of work I do involving pump performance, firmware releases and checking whether products meet their requirements and documentation.



The application allows someone to create a validation project, add tests to that project and record issues when something does not meet expectations. My goal is to make validation information easier to track and review instead of having it spread across different records.



\## Software Used



\- Visual Studio 2022

\- ASP.NET Core MVC with .NET 8

\- C#

\- SQL Server 2025 Express

\- Entity Framework Core 8.0.34

\- HTML and Razor views



\## Current Features



\- Create validation projects with names, descriptions and statuses.

\- View saved validation projects.

\- Add tests to individual projects.

\- Record expected and actual test results.

\- Mark tests as Not Tested, Pass or Fail.

\- Record issues associated with individual tests.

\- Track issue descriptions and statuses.

\- Enter the names of people who performed and reviewed tests.

\- Save project, test and issue records in SQL Server.

\- Navigate between projects, tests and issues.



The Tested By and Reviewed By fields are manually entered names. They do not verify a user's identity or represent formal approvals.



\## Setup Instructions



1\. Install Visual Studio 2022 with ASP.NET and web development support.

2\. Install SQL Server Express.

3\. Open `ValidationTrack.sln` in Visual Studio.

4\. Confirm that the project targets .NET 8.

5\. Restore the NuGet packages if needed.

6\. Copy appsettings.Development.example.json and name the copy appsettings.Development.json. Check that the SQL Server instance name matches your installation. The example uses .\SQLEXPRESS and Windows Authentication.

7\. Update the server name if the SQL Server instance is different from `.\\SQLEXPRESS`.

8\. Open Tools → NuGet Package Manager → Package Manager Console.

9\. Make sure the default project is `ValidationTrack`.

10\. Run the following command to create or update the database:



```powershell

Update-Database

```



11\. Build the solution using Ctrl + Shift + B.

12\. Press F5 to run the application.



The database must be available for the application to save and retrieve records. Running the migrations on a new database creates the required tables but does not automatically include the sample records from my development database.



\## Basic Operation



1\. Open the Validation Projects page.

2\. Select Create Project to enter a new validation project.

3\. Save the project and confirm that it appears in the table.

4\. Select View Tests for the project.

5\. Add a test with its expected result, actual result, status and tester information.

6\. Select View Issues for a test to record a failure or documentation problem.

7\. Save the issue and confirm that it appears under the correct test.



\## Testing Performed



I manually tested the main features during development. This included creating projects, entering test results, reporting issues and checking that the information remained saved after restarting the application.



I also tested required fields by leaving the Project Name, Test Name and Issue Title blank. The application prevented these records from being saved and displayed validation messages.



Another test involved recording a failed pump pressure test, adding an issue to that test and restarting the application. Both records remained saved and associated with the correct project.



The pump values used for this test were sample data for demonstrating the application, not actual measurements.



\## Known Limitations



ValidationTrack is a working capstone application, but it is not ready for workplace deployment.



The current version does not include user login, role permissions, formal approval workflows, audit history or automated database backups. Tester and reviewer names are entered manually.



\## Future Improvements



I would like to continue developing ValidationTrack after the course and eventually explore using it at work. Future improvements would include verified user accounts, access for QA and production testers, review and approval functions, better reporting and regular backups.



Any future workplace version would need additional testing by QA before being released for use.

