# Real Estate Management System

A comprehensive Windows Forms application for managing real estate properties (buy/sell/rent) built with C# .NET 8.0.

##  Project Structure

### Core Classes

1. **Property.cs** - Property model with all property attributes
   - Enums: PropertyType (Apartment, House, Villa, Office, Land, Commercial)
   - Enums: TransactionType (Sale, Rent)
   - Properties: Id, Title, Type, Transaction, Price, Location, Area, Rooms, Bathrooms, Description, DateAdded, OwnerName, OwnerPhone

2. **PropertyManager.cs** - Singleton data manager
   - Manages List<Property> storage (no database)
   - CRUD operations: Add, Update, Delete, Get
   - Advanced search with multiple filters
   - Pre-loaded with 5 sample properties

### Forms

#### 1. MainForm (Dashboard)
- **Features:**
  - Modern UI with blue header and dark sidebar
  - Statistics panel showing total properties, for sale, and for rent counts
  - DataGridView displaying all properties
  - Right-click context menu for View/Edit/Delete
  - Double-click to view property details
  
- **Navigation Buttons:**
  -  Dashboard - Refresh property list
  -  Add Property - Opens Add/Edit form
  -  Search - Opens search form
  - Exit - Close application

#### 2. AddEditPropertyForm
- **Features:**
  - Dual-purpose form for adding new properties and editing existing ones
  - Comprehensive input validation
  - All property fields with appropriate controls:
    - Text boxes for Title, Location, Owner info
    - ComboBoxes for Type and Transaction
    - Numeric UpDowns for Price, Area, Rooms, Bathrooms
    - Multi-line TextBox for Description
  
- **Validation:**
  - Required fields: Title, Price, Location, Area, Owner Name, Owner Phone
  - Automatic date stamping
  - Input sanitization

#### 3. SearchForm
- **Features:**
  - Advanced filtering capabilities
  - Search by: Keyword, Property Type, Transaction Type, Price Range
  - Real-time results display
  - Results counter
  - Double-click to view property details
  
- **Search Filters:**
  - Search Term: Searches in Title, Location, Description, Owner Name
  - Property Type: Filter by specific type or "All"
  - Transaction: Filter by Sale/Rent or "All"
  - Min/Max Price: Price range filtering

#### 4. PropertyDetailsForm
- **Features:**
  - Comprehensive property information display
  - Read-only detailed view with sections:
    - Property Information (all basic details)
    - Description (scrollable text area)
    - Owner Information
  - Color-coded pricing (Green for Sale, Orange for Rent)
  
- **Actions:**
  -  Edit - Opens edit form
  -  Delete - Removes property with confirmation
  -  Close - Closes the form

##  Visual Design

### Color Scheme
- **Header**: Blue (#2980b9)
- **Sidebar**: Dark Blue-Gray (#34495e)
- **Success/Add**: Green (#2ecc71)
- **Search**: Purple (#9b59b6)
- **Edit**: Light Blue (#3498db)
- **Warning**: Orange (#e67e22)
- **Danger/Delete**: Red (#e74c3c)
- **Background**: Light Gray (#ecf0f1)

### UI Features
- Emoji icons for better visual appeal
- Alternating row colors in DataGridView
- Custom selection colors
- Responsive button hover states
- Professional form layouts with GroupBoxes
- Consistent spacing and alignment

##  How to Run

1. **Build the project:**
   ```bash
   dotnet build
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

##  Features

###  Core Functionality
-  **Add Property**: Add new properties with full details
-  **Edit Property**: Update existing property information
-  **Delete Property**: Remove properties with confirmation
-  **Search**: Advanced search with multiple filters
-  **Dashboard**: Overview with statistics and property list
-  **View Details**: Comprehensive property information display

###  Data Management
- In-memory storage using List<Property>
- Singleton PropertyManager pattern
- Automatic ID generation
- Sample data pre-loaded (5 properties)
- Data persistence during runtime

###  User Experience
- Right-click context menus
- Double-click for details
- Input validation with error messages
- Confirmation dialogs for destructive actions
- Success notifications
- Intuitive navigation

##  Sample Data Included

The application comes pre-loaded with 5 diverse properties:
1. Luxury Apartment in City Center (Sale - $350,000)
2. Spacious Villa with Garden (Sale - $850,000)
3. Office Space for Rent (Rent - $5,000/month)
4. Cozy House Near Metro (Rent - $3,500/month)
5. Investment Land Plot (Sale - $500,000)

##  Technology Stack

- **Framework**: .NET 8.0 (Windows Forms)
- **Language**: C# 12
- **UI**: Windows Forms
- **Data Storage**: In-Memory List<Property>
- **Pattern**: Singleton (PropertyManager)

##  Notes

- No external database required - all data is stored in memory
- Data will reset when application closes (as per requirements)
- Fully functional CRUD operations
- Professional UI design with modern colors
- Comprehensive validation and error handling

##  Key Highlights

1. **Clean Architecture**: Separation of concerns with model, manager, and UI layers
2. **Modern UI**: Professional design with color-coded elements and emoji icons
3. **User-Friendly**: Intuitive navigation with multiple ways to access features
4. **Robust**: Input validation, error handling, and confirmation dialogs
5. **Feature-Rich**: Advanced search, statistics, multiple view options

---

Developed with using C# and Windows Forms

