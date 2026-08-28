# CGPA Calculator for AIUBians

![Version](https://img.shields.io/badge/version-1.0.0-blue.svg)
![License](https://img.shields.io/badge/license-MIT-green.svg)
![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.7.2-239120.svg)

## Overview

**CGPA Calculator for AIUBians** is a lightweight desktop utility built with C# WinForms that helps American International University-Bangladesh (AIUB) students quickly calculate their **current semester CGPA** or their **overall CGPA across multiple semesters**, following AIUB's theory/lab credit structure — without needing a spreadsheet or manual calculation.

## 🎯 Key Features

- **Current Semester CGPA**: Enter up to 10 courses per semester, mark each as Theory and/or Lab, input the grade point for each, and instantly calculate the semester CGPA based on standard AIUB credit weights (3 credits for theory, 1–2 for lab depending on course).
- **Overall CGPA**: Enter results across up to 12 semesters along with total completed credits to calculate cumulative CGPA.
- **Dynamic Form**: Input fields appear/disappear dynamically based on the number of courses or semesters entered, keeping the interface clean and uncluttered.
- **Input Validation**: Warns the user if an invalid number of courses/semesters is entered (must be within supported ranges).
- **Simple Navigation**: Clean home screen to choose between Current Semester and Overall CGPA calculators.

## 🛠️ Technology Stack

| Layer | Technologies |
|-------|---------------|
| **Language** | C# |
| **UI Framework** | Windows Forms (WinForms) |
| **Framework** | .NET Framework 4.7.2 |
| **IDE** | Visual Studio |

## 📋 System Requirements

- **OS**: Windows (WinForms application)
- **.NET Framework**: 4.7.2 or higher
- **IDE**: Visual Studio 2019 or later (for building from source)

## 🚀 Quick Start Guide

### Prerequisites
- Visual Studio installed with .NET Framework 4.7.2 development tools
- Git installed on your system

### Installation Steps

1. **Clone the Repository**
   ```bash
   git clone https://github.com/Faisal-BD/CGPA-Calculator-for-AIUBians.git
   cd CGPA-Calculator-for-AIUBians
   ```

2. **Open in Visual Studio**
   - Open `CGPA_Calculator.sln`
   - Restore NuGet packages if prompted
   - Build the solution

3. **Run the Application**
   - Run the project from Visual Studio, or
   - Launch the built `.exe` from `bin/Debug` or `bin/Release` directly

## 📁 Project Structure

```
CGPA Calculator for Aiubians/
├── Program.cs                    # Application entry point
├── CGPA_Calculator.sln           # Visual Studio solution
├── CGPA_Calculator.csproj        # Project file
│
├── Home.cs                       # Home screen / navigation
├── CurrentCgpa.cs                # Current semester CGPA calculator
├── OverallCgpa.cs                # Overall/cumulative CGPA calculator
│
├── Icons/
│   ├── aiub_logo.png             # AIUB branding
│   └── home.ico                  # Application icon
│
└── Properties/                   # Assembly info & settings
```

## 🔧 Usage Guide

### Current Semester CGPA
1. From the Home screen, select **Current Semester CGPA**
2. Enter the number of courses (1–10) for the semester
3. For each course, check whether it's a Theory and/or Lab component and enter the grade point achieved
4. Click **Calculate** to instantly see your semester CGPA

### Overall CGPA
1. From the Home screen, select **Overall CGPA**
2. Enter the number of completed semesters (1–12)
3. Enter each semester's CGPA and your total completed credit hours
4. Click **Calculate** to see your cumulative CGPA

## 🤝 Contributing

Contributions are welcome:

1. **Fork the Repository**
2. **Create a Feature Branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```
3. **Make Your Changes** — write clear, commented code and follow existing style
4. **Commit Your Work**
   ```bash
   git commit -am "Add your descriptive commit message"
   ```
5. **Push and Open a Pull Request**

## 🐛 Issue Reporting

Found a bug? Please open an issue with:
1. A clear description and steps to reproduce
2. Relevant error messages or screenshots
3. Your environment (OS, .NET version)

## 📄 License

This project is licensed under the **MIT License** - see the LICENSE file for details.

## 🗺️ Future Roadmap

- [ ] Input validation for grade point ranges (prevent invalid/out-of-range values)
- [ ] Save/export CGPA history
- [ ] Support for AIUB's official grading scale reference within the app
- [ ] Cross-platform version (e.g., web or mobile)

---

## 👨‍💻 Developer

<p align="center">
  <b>CGPA Calculator for AIUBians</b> was developed by <a href="https://github.com/Faisal-BD">Aminur Refat Faisal</a>
</p>

---

**Status**: Completed (Personal/Academic Utility Project)
