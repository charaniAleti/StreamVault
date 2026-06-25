# StreamVault - Unified content manager application

StreamVault is an ASP.NET Core MVC web application designed to manage a diverse, cross-domain media catalog. 
By leveraging modern Object-Relational Mapping (ORM) design patterns, the system offers a streamlined interface to manage distinct media 
variants—including Movies, TV Series, Audiobooks, and Music Albums—within a single database configuration.

---

## 🚀 Getting Started & How to Run

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or later
* An IDE (Visual Studio 2022, JetBrains Rider, or Visual Studio Code)

### Step-by-Step Execution
1. **Clone the Repository:**
   ```bash
   git clone [https://github.com/yourusername/StreamVault.git](https://github.com/yourusername/StreamVault.git)
   cd StreamVault
 Restore Dependencies:
 
	dotnet restore
Run the Application:

	dotnet run --project StreamContentManager
	
Open your browser and navigate to the local HTTPS address printed in the terminal (typically https://localhost:7281 or http://localhost:5001).
https://localhost:7281/StreamContent

# Database Configuration & Seeding :

The application uses an isolated SQLite instance, removing the need for external database infrastructure setup.

## Automated Initial Migration & Seed
###  Database lifecycle initialization is entirely automated:

On application startup (Program.cs), the configuration engine runs context.Database.MigrateAsync(). This creates the local database file (StreamVault.db) and applies structural tables if they do not exist.

Following the migration check, an automated Data Seeder routine inspects the tables. If empty, it populates the catalog with high-quality sample rows representing each distinct subclass (e.g., sample Movies, Series, Audiobooks, and Albums).

## Manual Database Updates
If you would like to change the structure of the database models, run the following commands in the Package Manager Console or your terminal:

		```Bash
    dotnet ef migrations add UpdateProperties
    dotnet ef database update

		
# Key Design Decisions

### 1. The Persistence Approach: Table-Per-Hierarchy (TPH) Inheritance
To store our polymorphic media(data that can have  multiple forms while sharing the common base idenntity) domain objects, I chose the Table-Per-Hierarchy (TPH) pattern implemented via Entity Framework Core.

How it works: All subclasses (Movie, Series, AudioBook, MusicAlbum) inherit from the base ContentItem abstract entity. They are altogether persisted inside a single database table named ContentItems.

The Discriminator: EF Core manages an internal column named Discriminator. It uses this value to determine which runtime sub-class type to instantiate when querying rows.

#### Why TPH? 
TPH avoids the complex table joins required by Table-Per-Type (TPT). This optimizes search performance and speeds up lookups when querying across the entire catalog.

### 2. The Presentation Approach: Flattened ViewModels

Direct binding of polymorphic entity tracking structures to HTML forms can complicate validation and pose security risks (overposting). To decouple our database entities from our views, I built a single unified container: ContentItemViewModel.

Unified UI State: This view model flattens the properties of all four subclass types into a single object, accompanied by a SelectedType property.

Dynamic Rendering: On the client side, simple JavaScript listens to the type selector and shows or hides form fields relevant to the selected media type.

Server-Side Sanitization: The controller implements an intentional sanitization method (SanitizeValidationErrors). This strips out validation noise from inactive media fields (e.g., ignores missing track counts and author name when updating a Movie), enabling a single form to handle multiple entity types smoothly.

# Next Steps & Future Roadmap

### Given more time, the following enhancements would be prioritised to move the platform toward an enterprise-ready release:

Advanced Multi-Field Structural Filtering: Expand the unified search architecture into a complete side-panel filter widget. This would support combined criteria lookups, such as filtering by specific genres, age ratings, or release date ranges.

Optimized Pagination & Client-Side Interactivity: Implement server-side pagination (.Skip(), .Take()) to maintain fast page load speeds as the database grows, and transition form elements to asynchronous AJAX submissions to avoid full-page reloads.

Enhanced Data Constraints: Introduce cross-field validation rules directly into the view model structure using FluentValidation, ensuring complex rules are validated before data hits the database.
