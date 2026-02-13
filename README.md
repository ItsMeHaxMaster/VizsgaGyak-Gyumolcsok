# Fruit Management Application

A full-stack web application for managing a collection of fruits with images. Built with React (TypeScript), Vite, Node.js, Express, and MySQL.

## Features

- Display a list of all fruits with images from the database
- Create new fruit entries with Hungarian and English names, descriptions, and images
- Edit existing fruit information inline
- Delete fruits from the database
- Responsive design with modern UI
- Fallback image (no-image.svg) for missing or broken image URLs

## Project Structure

```
VizsgaGyak-Gyumolcsok/
├── Api/                      # Backend API
│   ├── index.js              # Express server and database endpoints
│   └── package.json
├── Frontend/
│   └── fruits/               # React frontend
│       ├── src/
│       │   ├── App.tsx       # Main app component with CRUD operations
│       │   ├── App.css       # Styled components and dialog styles
│       │   ├── main.tsx      # React entry point
│       │   └── index.css     # Global styles
│       ├── public/           # Static files and images
│       ├── package.json
│       ├── vite.config.ts
│       └── tsconfig.json
├── Desktop/Fruits/           # Desktop applications
│   ├── Fruits.slnx           # Visual Studio solution file
│   ├── gyumolcs.csv          # Fruit data
│   ├── erkezes.csv           # Delivery/receipt data
│   ├── ConsoleApp/           # C# console application
│   ├── DataAccess/           # C# data access library (CSV reading)
│   └── GUIApp/               # C# Windows Forms GUI application
└── README.md
```

## Tech Stack

### Frontend

- React 18+ with TypeScript
- Vite (bundler)
- CSS3 (gradients, animations, flexbox)

### Backend

- Node.js
- Express.js
- MySQL (mysql2/promise)
- CORS enabled

### Desktop

- .NET 10.0
- C#
- Windows Forms (GUIApp)
- CSV data access

## Prerequisites

- Node.js (v14 or higher)
- npm or yarn
- MySQL database server
- .NET 10.0 SDK (for Desktop applications)
- Environment variables configured

## Setup Instructions

### 1. Database Setup

Create a MySQL database and configure the connection with environment variables:

```bash
DB_HOST=localhost
DB_USER=your_username
DB_PASSWORD=your_password
DB_DATABASE=your_database
PORT=3000
```

The database should have a table `gyumolcs` with these columns:

- `gyumolcsid` (INT, PRIMARY KEY, AUTO_INCREMENT)
- `nev` (VARCHAR, Hungarian name)
- `megjegyzes` (VARCHAR, Description)
- `nev_eng` (VARCHAR, English name)
- `alt_szoveg` (VARCHAR, Alt text for image)
- `src` (VARCHAR, Image URL or path)

### 2. Backend Setup

```bash
cd Api
npm install
```

Create a `.env` file in the Api folder with your database credentials:

```
DB_HOST=localhost
DB_USER=root
DB_PASSWORD=your_password
DB_DATABASE=fruits_db
PORT=3000
```

Start the API server:

```bash
npm start
# or watch mode
npm run dev
```

The API will run on `http://localhost:3000`

### 3. Frontend Setup

```bash
cd Frontend/fruits
npm install
npm run dev
```

The frontend will be available at `http://localhost:5173`

Update the API URL in `src/App.tsx` if your backend runs on a different port:

```typescript
const res = await fetch("http://localhost:3000/fruits");
```

## API Endpoints

All endpoints use JSON for request/response bodies.

### GET /fruits

Returns all fruits from the database.

**Response:**

```json
[
  {
    "gyumolcsid": 1,
    "nev": "Alma",
    "megjegyzes": "Piros és édes",
    "nev_eng": "Apple",
    "alt_szoveg": "A macska és az alma",
    "src": "/apple.png"
  }
]
```

### GET /fruits/:id

Returns a specific fruit by ID.

**Response:**

```json
{
  "gyumolcsid": 1,
  "nev": "Alma",
  "megjegyzes": "Piros és édes",
  "nev_eng": "Apple",
  "alt_szoveg": "A macska és az alma",
  "src": "/apple.png"
}
```

### POST /fruits

Creates a new fruit entry.

**Request Body:**

```json
{
  "nev": "Alma",
  "megjegyzes": "Piros és édes",
  "nev_eng": "Apple",
  "alt_szoveg": "A macska és az alma",
  "src": "/apple.png"
}
```

**Response:**

```json
{
  "message": "Fruit added successfully",
  "fruitId": 1
}
```

### PUT /fruits/:id

Updates an existing fruit.

**Request Body:** (same as POST)

**Response:**

```json
{
  "message": "Fruit updated successfully"
}
```

### DELETE /fruits/:id

Deletes a fruit by ID.

**Response:**

```json
{
  "message": "Fruit deleted successfully"
}
```

## Usage

1. Start the backend API server
2. Start the React development server
3. The application loads all fruits from the database on startup
4. Use the interface to:
   - View all fruits in a table
   - Click "Create New" to add a new fruit using a dialog form
   - Click "Edit" to modify a fruit inline
   - Click "Delete" to remove a fruit
   - Images missing or broken will show no-image.svg

## Image Management

Place image files in the `Frontend/fruits/public` folder and reference them in the `src` field:

```
/apple.png
/banana.png
/orange.png
/no-image.svg (fallback image)
```

## UI Features

- Modern gradient background (purple)
- Responsive table with hover effects
- Create dialog with form validation
- Inline editing with Save/Cancel buttons
- Styled action buttons with hover animations
- Mobile-friendly responsive design
- Error handling and display

## Future Enhancements

- User authentication
- Image upload functionality
- Search and filter features
- Sorting by columns
- Pagination for large datasets
- Categories for fruits
- Rating and review system
