# Cafe Four

Cafe Four is a C# Windows Forms café point-of-sale project with product and cashier management, billing, PDF receipts, and sales reports.

## Local setup

1. Open `projectc#LNBTI.sln` in Visual Studio on Windows with the .NET desktop development workload and the .NET Framework 4.7.2 targeting pack.
2. Restore NuGet packages for the solution, then build it.
3. Start MySQL and run `schema.sql` using MySQL Workbench or the MySQL client. The script creates the `lnbti123` database and four empty tables if they do not exist. It was inferred from the application queries and is intended for a fresh installation.
4. Set these environment variables for the Windows user running the app. Restart Visual Studio after changing them. Use a MySQL account scoped to this database and keep real credentials out of commits.

   | Variable | Value |
   | --- | --- |
   | `CAFE_FOUR_DB_CONNECTION` | MySQL connection string, for example `Server=localhost;Database=lnbti123;User ID=cafe_four;Password=your-local-password;` |
   | `CAFE_FOUR_ADMIN_PASSWORD` | Local password for the `admin` account |
   | `CAFE_FOUR_MANAGER_PASSWORD` | Local password for the `manager` account |

5. Run the app. Use the admin screen to add a sample product and create a demo cashier. Sign in as that cashier and generate a test bill. Sign in as `manager` to check the sales report for a date range that includes the sale.

## Demo limitations

This project is intended for local demonstrations with sample data. Cashier passwords are stored as plain text. Generating a bill records the sale but does not decrement inventory.
