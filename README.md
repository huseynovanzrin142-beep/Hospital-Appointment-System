# 🏥 Hospital Appointment System

## 📌 Overview
Hospital Appointment System is a **comprehensive C# console application** designed to streamline hospital operations by managing patient registrations, doctor schedules, and appointment bookings.  
It integrates **holiday calendars (2026 support)**, shift-based availability tracking, and robust input validation to ensure reliability in real-world healthcare environments.  

---

## ✨ Key Features
- **Patient Registration** — Securely add and manage patient records  
- **Doctor Management** — Track doctors, departments, and availability  
- **Appointment Scheduling** — Book, cancel, and update appointments  
- **Shift & Duty Calendar** — Manage doctor shifts and on-duty schedules  
- **Holiday Integration** — Automatically exclude public holidays from scheduling  
- **Validation & Error Handling** — Strong input validation with custom exceptions  
- **Console Menu System** — Intuitive text-based navigation for users  

---

## 🛠️ Tech Stack
| Component        | Technology |
|------------------|------------|
| Language         | C# (.NET) |
| Project Type     | Console Application |
| IDE              | Visual Studio / Rider |
| Database         | In-memory collections (extendable to SQL) |
| Version Control  | Git & GitHub |

---

## 📂 Project Structure
```
Hospital-Appointment-System/
│── Program.cs              # Entry point
│── Hospital.cs             # Core hospital entity
│── Doctor.cs               # Doctor model
│── Department.cs           # Department model
│── Patient.cs              # Patient model (extendable)
│── WorkSchedule.cs         # Doctor work schedule
│── OnDutyCalendar.cs       # Duty calendar with shifts
│── ReceptionHour.cs        # Reception hours
│── ReservationStatus.cs    # Appointment status enum
│── InputService.cs         # Input handling & validation
│── ValidationService.cs    # Business rules validation
│── Menu.cs / MenuHandler.cs# Console menu navigation
│── AppException.cs         # Custom exception handling
│── Collection Task.csproj  # Project file
│── Collection Task.slnx    # Solution file
```

---

## 🚀 Getting Started

### Prerequisites
- Install **.NET 6.0 SDK** or higher  
- IDE: **Visual Studio 2022** or **JetBrains Rider**  

### Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/huseynovanzrin142-beep/Hospital-Appointment-System.git
   ```
2. Open the solution file in Visual Studio:
   ```bash
   Collection Task.slnx
   ```
3. Build the project:
   ```bash
   dotnet build
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

---

## 👥 User Roles
- **Patient** → Register and book appointments  
- **Doctor** → Manage schedules and availability  
- **Admin** → Oversee hospital departments and staff  

---

## 📌 Example Usage
```
Welcome to Hospital Appointment System
--------------------------------------
1. Register Patient
2. Add Doctor
3. Book Appointment
4. View Doctor Schedule
5. Exit
```

---

## 🔮 Future Enhancements
- Database integration (SQL Server / PostgreSQL)  
- Web-based UI with ASP.NET Core  
- Notification system (Email/SMS)  
- Role-based authentication  

---

## 🤝 Contributing
Contributions are welcome! Please fork the repository and submit a pull request.  

---

## 📜 License
This project is licensed under the **MIT License**.  

