Automatic Timetable Generator (C# Desktop Application)

This project is a **C# Desktop Application** that uses Database Management Systems (DBMS) and Genetic Algorithms to automatically generate optimized, conflict-free timetables for educational institutions.

The system reduces manual scheduling effort by intelligently allocating classes, teachers, and rooms while respecting predefined constraints.

---

## 🎯 Project Objective

The main objective of this project is to automatically generate timetables using genetic algorithms that:

* Eliminate scheduling conflicts
* Optimize resource utilization
* Reduce human error and manual workload
* Adapt quickly to changes in schedules

This application is suitable for **schools, colleges, and universities** of various sizes.

---

## 🚀 Features

* Efficient management of **courses, instructors, and preferences**
* Automatic **room allocation** based on availability and suitability
* Genetic Algorithm–based **conflict-free timetable generation**
* Prevents class overlaps and teacher conflicts
* Supports institutions from **small schools to large universities**
* Generates **clear visual schedules and reports**
* Allows **real-time modifications** to schedules
* Easy sharing of generated timetables

---

## 🛠 Technologies Used

* **Language:** C#
* **Framework:** .NET (Windows Forms / WPF)
* **Database:** Microsoft SQL Server
* **DB Tool:** SQL Server Management Studio (SSMS)
* **Algorithm:** Genetic Algorithm
* **IDE:** Visual Studio

---

## 📋 System Requirements

* Windows OS
* Visual Studio 2022 or later
* .NET Framework / .NET SDK (as required by project)
* SQL Server (Express / LocalDB / Standard)
* SQL Server Management Studio (SSMS)

---

## 📥 Clone the Repository

```bash
[https://github.com/muskan4015/AutoTimeTableGenerator].git
```

Or download the ZIP file and extract it.

---

## 📂 Open the Project

1. Open **Visual Studio**
2. Click **Open a project or solution**
3. Select the `.sln` file
4. Restore NuGet packages if prompted

---

## 🗄 Database Setup

> ⚠️ The actual database is not included for security reasons.
> You must create the database using the provided SQL script.

### Step 1: Create Database

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Right-click **Databases → New Database**
4. Name the database:

```
TimetableDB
```

---

### Step 2: Import Database Schema

1. Select the newly created database
2. Click **New Query**
3. Open the file:

```
/Database/database.sql
```

4. Execute the script

✔️ Tables for courses, instructors, rooms, schedules, and constraints will be created.

---

## 🔌 Configure Database Connection

Open `App.config` or `appsettings.json` and update the connection string:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=.;Database=TimetableDB;Trusted_Connection=True;" />
</connectionStrings>
```

If using SQL authentication:

```xml
Server=.;Database=TimetableDB;User Id=your_user;Password=your_password;
```

---

## ▶️ Run the Application

1. Set the project as **Startup Project**
2. Press **F5** or click **Start ▶️**
3. Enter required inputs (courses, teachers, rooms)
4. Click **Generate Timetable**

✔️ A conflict-free timetable will be generated automatically.

---

## 🧠 How Genetic Algorithm Works (Overview)

1. Generate initial random population of timetables
2. Evaluate fitness based on constraints
3. Select best schedules
4. Apply crossover and mutation
5. Repeat until optimal timetable is achieved

---

## 📁 Project Structure

```
Automatic-Timetable-Generator/
│
├── Database/
│   └── database.sql
│
├── TimetableGenerator/
│   └── Source Code
│
├── README.md
├── .gitignore
```

---

## ❌ Common Issues

* **Database connection failed** → Check SQL Server service
* **Empty timetable** → Verify input data
* **Build errors** → Restore NuGet packages

---

## 🔒 Security Notes

* Database files (.mdf / .ldf) are ignored
* No credentials are stored in the repository
* Sample configuration files are provided

---

## 👩‍💻 Author

**Muskan Khan**

---

## ⭐ Support

If you find this project useful, please give it a ⭐ on GitHub 😊
