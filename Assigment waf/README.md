ShopApp/                                  (rename project from Test2)
├── Connected Services/                   (leave as is)
├── Dependencies/                         (leave as is)
├── Properties/
│   └── launchSettings.json               (ports for local testing)
│
├── wwwroot/
│   ├── css/
│   │   └── site.css                      (custom styles, responsive tweaks)
│   ├── img/
│   │   ├── products/                     (product images, e.g. keyboard-01.jpg)
│   │   └── logo.png                      (store logo)
│   └── js/
│       └── site.js                       (optional: quantity buttons, small UI helpers)
│
├── Controllers/
│   ├── HomeController.cs                 (home page with featured products)
│   ├── ProductController.cs              (catalogue with search/filter/sort, product details)
│   ├── CartController.cs                 (view, add, update, remove cart items; session)
│   ├── CheckoutController.cs             (checkout form, simulated payment, redirect to confirmation)
│   ├── OrderController.cs                (order confirmation, customer order history)
│   ├── AccountController.cs              (register, login, logout) [renamed from WorkshopRegistrationController]
│   ├── AdminProductController.cs         ([Authorize(Roles = "Admin")] create, edit, delete products)
│   └── AdminOrderController.cs           ([Authorize(Roles = "Admin")] all orders, low-stock view)
│
├── Models/                               (database entities, mapped to tables)
│   ├── Category.cs                       (CategoryId, Name)
│   ├── Product.cs                        (ProductId, CategoryId, Name, Description, Price, StockQuantity, ImagePath)
│   ├── Order.cs                          (OrderId, UserId, OrderDate, TotalAmount, Status)
│   ├── OrderItem.cs                      (OrderItemId, OrderId, ProductId, Quantity, UnitPrice)
│   └── AppUser.cs                        (UserId, FullName, Email, PasswordHash, Role) [renamed from WorkshopRegistrationModel]
│
├── ViewModels/                           (data shaped for each form and page, with validation attributes)
│   ├── RegisterViewModel.cs              (Full name, email, password, confirm password; [Required], [EmailAddress])
│   ├── LoginViewModel.cs                 (email, password, RememberMe)
│   ├── ProductListViewModel.cs           (products, search text, category, sort, price range)
│   ├── ProductDetailsViewModel.cs        (product, quantity, related products)
│   ├── CartViewModel.cs                  (cart lines, subtotal, total)
│   ├── CheckoutViewModel.cs              (delivery name, address, phone, card mock fields; [Required], [Phone], validation)
│   ├── ProductFormViewModel.cs           (create/edit product fields; [Range] for price and stock)
│   └── OrderHistoryViewModel.cs          (order list, items per order)
│
├── Data/
│   └── ShopDbContext.cs                  (EF Core DbContext) OR ShopRepository.cs (ADO.NET)
│
├── Services/
│   ├── CartService.cs                    (reads and writes the cart in session, JSON format)
│   ├── OrderService.cs                   (calls usp_PlaceOrder and usp_GetLowStockProducts)
│   └── PasswordService.cs                (hashes and verifies passwords)
│
├── Helpers/
│   └── SessionExtensions.cs              (SetObject / GetObject extension methods for session)
│
├── Views/
│   ├── _ViewImports.cshtml               (namespaces, tag helpers, shared model usings)
│   ├── _ViewStart.cshtml                 (sets Layout to _Layout for all views)
│   ├── Shared/
│   │   ├── _Layout.cshtml                (navbar with cart count, login/logout, admin link; footer)
│   │   ├── _ProductCard.cshtml           (PARTIAL VIEW: reusable product card, used on home and catalogue)
│   │   ├── _CartSummary.cshtml           (PARTIAL VIEW: cart totals box, used on cart and checkout)
│   │   ├── _ValidationScriptsPartial.cshtml (client-side validation scripts, server validation still applies)
│   │   └── Error.cshtml                  (friendly error page)
│   ├── Home/
│   │   └── Index.cshtml                  (hero banner, featured products, category links)
│   ├── Product/
│   │   ├── Index.cshtml                  (catalogue: search, filter, sort, product grid)
│   │   └── Details.cshtml                (image, description, stock, add to cart)
│   ├── Cart/
│   │   └── Index.cshtml                  (cart lines, quantity update, remove, proceed to checkout)
│   ├── Checkout/
│   │   ├── Index.cshtml                  (delivery and simulated payment form)
│   │   └── Confirmation.cshtml           (order number and summary after successful order)
│   ├── Order/
│   │   └── History.cshtml                (customer's past orders and item details)
│   ├── Account/
│   │   ├── Register.cshtml               (moved from WorkshopRegistration/Register.cshtml)
│   │   └── Login.cshtml                  (login form)
│   ├── AdminProduct/
│   │   ├── Index.cshtml                  (product list with edit and delete buttons)
│   │   ├── Create.cshtml                 (add product form)
│   │   └── Edit.cshtml                   (edit product form, uses shared form partial)
│   └── AdminOrder/
│       ├── Index.cshtml                  (all orders list)
│       └── LowStock.cshtml               (products below stock threshold)
│
├── Database/                             (SQL scripts for the report, run in this order)
│   ├── 01_create_tables.sql              (Category, Product, Order, OrderItem, AppUser with keys and constraints)
│   ├── 02_seed_categories_users.sql      (categories, admin account, sample customer)
│   ├── 03_seed_products.sql              (30+ products with price, stock, description, image path)
│   ├── 04_stored_procedures.sql          (usp_PlaceOrder, usp_GetLowStockProducts)
│   └── 05_sample_queries.sql             (queries used in the demo to show records)
│
├── Docs/
│   ├── TestCases.docx                    (Test ID, input, expected, actual, pass/fail)
│   └── ReportNotes.md                    (drafts for report sections, ERD image, screenshots list)
│
├── appsettings.json                      (connection string for local testing)
├── appsettings.Production.json           (connection string for hosted database)
└── Program.cs                            (services: MVC, session, authentication, authorization, DbContext or repository; middleware order)