# Kundli Website: Project Instructions

## Rules for Copilot (save credits)
- Do only the phase I ask for. Then stop.
- Change only the files needed. Do not rewrite working files.
- No explanations, no unit tests, no extra features, no new packages beyond this file.
- After each phase run `dotnet build`, fix errors, and list changed files in 3 lines.

## Stack
- ASP.NET Core **MVC** with Razor views, .NET 9 (`net9.0`, keep all Microsoft packages on 9.x; do not upgrade to 10)
- EF Core + SQL Server (MSSQL), ASP.NET Core Identity (default UI), roles `Admin` and `User`
- Bootstrap 5 (already in the template)
- NuGet: `Razorpay`, `MailKit`, `WebPush`
- Admin code goes in `Areas/Admin`, protected with `[Authorize(Roles="Admin")]`

## Data
- **Package**: Id, Name, Description, Price (decimal), IsActive
- **Order**: Id, UserId, PackageId, PackageName, Amount, Name, Gender, DateOfBirth, TimeOfBirth, City, State, Country, Phone, Email, Status (Pending, Paid, Completed), RazorpayOrderId, RazorpayPaymentId, CreatedAt, PaidAt, PdfFileName
- **PushSubscription**: Id, AdminUserId, Endpoint, P256dh, Auth

## User side
- Home: kundli form (name, gender, DOB, birth time, city, state, country, phone, email, package). Show each package's description and price.
- Login or register is required before payment. Keep the filled form data through login.
- My Orders: the user sees only their own orders and downloads their PDF.
- Pages: Other Services, About Us, Contact Us (form sends email to admin), Privacy Policy, Terms, Refund Policy.

## Payment (Razorpay)
- Read the price from the database, never from the browser. Amount goes to Razorpay in paise.
- Create the Razorpay order on the server, open Razorpay Checkout, then verify the signature (HMAC SHA256 of `order_id|payment_id` with the key secret).
- Add a webhook endpoint for `order.paid`. Verify `X-Razorpay-Signature` with the webhook secret. No antiforgery token on this endpoint.
- Both paths call one `MarkPaidAsync` method. It must be safe to call twice: one update, one set of notifications.

## After payment
- Email the admin all order details. Email the customer a confirmation.
- Send a Web Push notification (VAPID, service worker) to all admin subscriptions.
- If email or push fails, log it. The order stays Paid.

## Admin side
- Dashboard: total paid orders, today's orders, total income (Paid + Completed), pending PDF count.
- Orders: list with search, date and status filters, pages; detail view.
- Upload PDF (PDF only, max 5 MB). Save in `App_Data/pdfs` with a random file name, **never in wwwroot**. Set status Completed and email the customer.
- PDF download goes through a controller that checks: owner of the order, or Admin.
- Packages: add, edit, delete. Delete means `IsActive = false`, so old orders stay correct.
- "Enable notifications" button on the dashboard.

## Security and settings
- Antiforgery on all forms, server-side validation, HTTPS.
- Config keys: `ConnectionStrings:DefaultConnection`, `Razorpay:KeyId/KeySecret/WebhookSecret`, `Smtp:Host/Port/User/Password/AdminEmail`, `Vapid:Subject/PublicKey/PrivateKey`, `Admin:Email/Password`
- Never hard-code secrets. Local: user secrets. Server: `appsettings.Production.json` (in `.gitignore`).
- Seed both roles, the admin user and 3 sample packages at startup.

## Hosting: MonsterASP.NET
- Web Deploy publish, MSSQL database, run `Database.Migrate()` at startup.
- Email: Gmail SMTP, `smtp.gmail.com`, port 587, STARTTLS, app password.
- Persist Data Protection keys to `App_Data/keys`.
- Publishing must not delete `App_Data`.

## Phases
1. Models, DbContext, migration, roles and seed data
2. Home form, packages, save Pending order, My Orders
3. Razorpay checkout, verification, webhook
4. Email and Web Push
5. Admin dashboard, orders, PDF upload and download, packages
6. Other pages, design polish, publish settings
