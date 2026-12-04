# Library Management System

This is my Library Management System for my ASP.NET Core MVC course. I built it up over A1, A2 and the final project. It's the same app the whole way through, I just kept adding to it.

Live site: https://librarymanagementapp-od86.onrender.com

## What it does

Library staff can manage books and students, record when a student borrows or returns a book, and search and sort all the records. The home page shows some quick numbers like how many books there are and how many are borrowed right now.

## A1

I made the basic version with a Book model, controller and views. You could see the book list, add, edit, see details and delete. The books were stored in a list in the controller.

## A2

I added students and borrowing. Staff can add and edit students, record when a student borrows a book and record when it comes back. A book can't be borrowed again until it's returned and the borrow date can't be in the future. I added Bootstrap to make it look better and DataTables for searching and sorting.

## Final Project

For the final project I turned it into a full app:

- Moved everything from lists to a real database with Entity Framework Core and SQLite
- Used view models for the borrow form, the users page, the profile page and the home page dashboard
- Added client side validation so some errors show straight away, and kept the server side checks for everything
- Protected every form that changes data against CSRF
- Added BootBox pop ups to confirm before deleting a book or returning a book
- Added login and register with ASP.NET Core Identity
- Added Admin and Staff roles. Anyone logged in can see books and borrowing, Staff can add, edit, borrow and return, and only Admin can delete books and manage users
- Added Google login
- Added a profile page where users can change their full name and phone number
- Admin can make users Staff from the Users page
- Fixed a bug where deleting a book also deleted its borrowing records
- Deployed it to Render with Docker

## Built with

- ASP.NET Core MVC (.NET 10) and C#
- Entity Framework Core with SQLite
- ASP.NET Core Identity and Google login
- Bootstrap, Bootstrap Icons, jQuery DataTables and BootBox

## How to run it

1. Clone the repo
2. Open the folder in VS Code
3. Run `dotnet ef database update` to make the database
4. Run `dotnet watch`

The admin login details are in my submission.

Google login needs a Google Client ID and Client Secret. I keep mine in User Secrets so they're not in the code.

## Things to know

The live site is on Render's free plan, so it goes to sleep when nobody uses it and can take about a minute to wake up. The database also resets when the app restarts, so it might be empty when you open it.