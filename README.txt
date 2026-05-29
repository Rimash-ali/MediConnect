MediConnect Solutions - COMP40053 Assignment 1 Code

How to open:
1. Open CSWn.sln in Visual Studio, or open this folder in Visual Studio Code.
2. The application project is in the MediConnect folder.
3. The NUnit test project is in the MediConnect.Tests folder.

How to run from terminal:
dotnet run --project MediConnect\MediConnect.csproj

How to run tests:
dotnet test CSWn.sln

Notes:
- The application starts by loading sample doctors, patients, wards, and appointments for demonstration.
- Ward is an abstract base class.
- SurgeryRoom and ICU inherit from Ward and override ToString().
- Appointment links a Patient, a Ward, and the ward's assigned Doctor.
- The NUnit test project contains 5 focused tests matching the submitted test plan.
