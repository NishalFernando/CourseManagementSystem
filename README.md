# University Course Management System (UCMS)

A modern, responsive, and student-centric Course Management System built with ASP.NET Core MVC. This platform is designed for university-level academic administration, course delivery, and assignment management.

## 🚀 Features

### 🎓 For Students
- **Self-Enrollment**: Browse and join available courses in real-time.
- **Assignment Submission**: Upload academic work with ease.
- **Grade Tracking**: View marks and lecturer feedback directly on the assessment dashboard.
- **Reporting & Analytics**: Visualize academic trends and personal performance metrics.
- **Unified Profile**: Manage account settings and personalized settings.

### 👨‍🏫 For Lecturers
- **Course Management**: Full control over course materials and content.
- **Assignment CRUD**: Create, Update, and Manage scholarly assessments.
- **Grading Suite**: Review and mark student submissions with personalized feedback.
- **Engagement Tools**: Messaging system to communicate with students.

### ⚖️ For Administrators
- **User Governance**: Role-based access control (Admin, Lecturer, Student).
- **Course Catalog Management**: Oversee all university faculty offerings and capacity.
- **System Integrity**: Built-in protection for critical administrative accounts.

---

## 🛠️ Technology Stack
- **Framework**: ASP.NET Core 9.0 MVC
- **Data Persistence**: Entity Framework Core with SQL Server
- **Authentication**: Custom Session-based Role Security
- **Frontend Design**: Bootstrap 5, Font Awesome 6, SweetAlert2
- **Aesthetics**: Premium Dark Navy & Teal modern design

---

## 🏁 Getting Started

### Prerequisites
1. **.NET SDK 9.0** (or 8.0)
2. **SQL Server LocalDB** (included in Visual Studio)
3. **Visual Studio 2022** (recommended) or VS Code

### Installation Steps

1. **Clone the Repository**:
   ```bash
   git clone <your-repo-url>
   cd UCMS
   ```

2. **Restore Packages**:
   ```bash
   dotnet restore
   ```

3. **Initialize Database**:
   Open a terminal in the project directory and run:
   ```bash
   dotnet ef database update
   ```
   *This will apply all migrations and seed the initial System Admin account.*

4. **Run Application**:
   ```bash
   dotnet run
   ```
   *Or press **F5** in Visual Studio.*

---

## 🔑 Initial Access

Log in with the primary administrator account to begin setup:
- **Email**: `admin@ucms.com`
- **Password**: `admin123`

---

## 🛡️ Security & Integrity
- **Password Hashing**: SHA256 secure encryption for all user credentials.
- **Account Protection**: The initial System Admin cannot be deactivated or deleted.
- **Data Safety**: Irreversible self-deletion feature for users to manage their data footprint.

---

## 👥 Contributors
Developed for University Course Management handover.

*Modernized with ❤️ using UCMS Premium Design System.*
