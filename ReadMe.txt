If you have problems opening the project from VS Insiders when you write in Package Manager Console "add-migration" and this error comes up :"project:GetProjectFromHierarchy must be called on the UI thread". Here are a few steps to follow:
-If you have this error the first thing you must do is to close this project
1.Clean Out
-Uninstall Packages: Remove Microsoft.EntityFrameworkCore.Tools via NuGet Manager(Tools->NuGet Package Manager->Manage NuGet Packages for Solution).
-Close Visual Studio: Shut down all instances completely.
***If needed delete the hidden .vs folder that is near the solution and all bin/obj folders from inside the project.****(Last option)

2.Fresh Start
-Re-open your solution.
-Ensure the Tools package is definitely gone.
-Re-install Microsoft.EntityFrameworkCore.Tools ensuring the version matches your other EF Core packages(For me worked 10.5)

3.Execution
-In the Package Manager Console, run : add-migration (whatever name you chose) then update-database.

OR

IF you would like the PowerShell version(it is easier):
-Open Terminal and make sure you are in the project, if not, write cd and the project's name
-dotnet ef migrations add Initial
-dotnet ef database update

I hope this helped, I tried to make it easier for you, only these worked with my project

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

Milestone 4 - Dark Souls Compendium Authentication & Authorization:

The database is automatically seeded upon execution with a full catalog of items, locations, community notes, and 3 test accounts (1 Admin, 2 Standard Users).

--- ADMIN ACCOUNT ---
(Role: Admin | Has access to Create/Edit/Delete entities and the 'Manage Reviews' Dashboard)
Username: Gwyn Lord of Cinder
Email: gwyn@lordran.com
Password: admin123

--- STANDARD USER ACCOUNTS ---
(Role: User | Can browse the wiki and leave Community Messages)
Username: Solaire of Astora
Email: solaire@lordran.com
Password: user123

Username: Siegmeyer of Catarina
Email: siegmeyer@lordran.com
Password: user123

--- TESTING NOTES ---
- Registration: You can register a brand new account using the "Join the Covenant" page. The custom Identity system supports Display Names with spaces.
- User Privileges: Log in as Solaire or Siegmeyer to leave a new review (message) on any Boss, Weapon, Armor, or Location page. Users can only delete their own messages.
- Admin Privileges: Log in as Gwyn (Admin) to access restricted Create/Edit/Delete pages for database items. A new "Manage Reviews" tab will also appear in the navigation bar, allowing the Admin to moderate and erase any user's message.

Praise the Sun!