Setup Instructions

1. Install **Visual Studio 2019/2022** with .NET Desktop Development workload.

2. Ensure **SQL Server LocalDB** is installed on your system.

3. Open the project solution file (`.sln`) in Visual Studio.

4. Restore NuGet package:
   - Install **QRCoder** library via NuGet Package Manager.

5. Create the config folder automatically or manually:

6. Inside `config.txt`, place your connection string:

7. Build the project (Ctrl + Shift + B).

8. Run the application (F5). The system will:
- Auto-create the database if it does not exist
- Auto-create the `LostItems` table
- Generate initial item codes