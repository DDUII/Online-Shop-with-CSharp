# Online Shop with C#

An online shop for game skins, with customer accounts, payments and admin pages.

## Features
- Product pages, search, best sellers, ratings and a shopping cart
- Card payments with Stripe
- Registration with email verification, and one-time codes by SMS
- Password reset and account lockout
- Admin pages for products, users, orders, charts and an audit log

## Tools used
C#, ASP.NET Web Forms (.NET Framework 4.8), SQL Server LocalDB, Stripe, Twilio, SendGrid

## How to run it
1. Open `Shopping_Cart_Solution.sln` in Visual Studio 2022 with the ASP.NET workload installed.
2. Right-click the solution and choose **Restore NuGet Packages**.
3. Add `AjaxControlToolkit.dll` to `Shopping_Cart_Solution/Bin`. It isn't restored automatically.
4. Create a LocalDB database called `SunnyCS.mdf` in `Shopping_Cart_Solution/App_Data`, then run `database/schema.sql` on it.
5. Replace the `YOUR_...` placeholders and the `+10000000000` phone numbers in `MasterPage.master.cs`, `spay.aspx`, `spay.aspx.cs`, `spay2.aspx` and `spay2.aspx.cs`.
6. Press **F5**.

The database starts empty, so products need to be added first.

## About
Made by Darrek Poh, finished in February 2023. Built on a shopping cart starter project provided by my school.
