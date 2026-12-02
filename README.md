# FuturePath

**FuturePath** is a standalone Windows Forms desktop application that helps school learners understand their possible study pathways *before* they formally apply to university.

It runs entirely on the user's machine with a local relational database. It does not need a web server, cloud service, internet connection or external APIs.

---

## Features

- **Eligibility check:** compares a learner's school subjects and marks against the requirements of their chosen qualification.
- **Alternative degrees:** suggests other degrees that better suit the learner's current academic profile.
- **Interest matching:** matches learner interests (via a questionnaire) to faculties, degrees and career areas.
- **Gap identification:** highlights subjects or marks the learner may need to improve.
- **Funding information:** shows funding options related to the relevant faculty or degree.
- **Advisory report:** generates an exportable advisory report that can be shown to parents, teachers or career advisors.
- **Role-based access:** separate logins and screens for learners, career advisors and system administrators.
- **Admin tools:** learner search, exception reporting, summary reports and database maintenance.

---

## Architecture

FuturePath follows a **three-tier architecture**:

| Layer | Folder | Responsibility |
|-------|--------|----------------|
| Presentation | `Presentation/` | Windows Forms screens the user interacts with |
| Business logic | `Business/` | Eligibility rules, advisory logic, report generation, domain classes |
| Data | `Database/` | Data access classes that read and write the local database |

---

## Tech stack

- C# on **.NET Framework 4.7.2**
- **Windows Forms** (WinExe)
- **SQL Server LocalDB** (`FuturePathDB.mdf`), accessed with `System.Data.SqlClient`

---

## Requirements

- Windows
- **Visual Studio 2022** (version 17.13 or later, which supports `.slnx` solution files)
  - Workload: **.NET desktop development**
  - Component: **SQL Server Express LocalDB** (included in the *Data storage and processing* workload, or add it as an individual component)
- .NET Framework 4.7.2 targeting pack

---

## Getting started

1. **Clone or download** the repository.
2. Open **`FuturePath.slnx`** in Visual Studio.
3. Let Visual Studio restore the project, then set **FuturePath** as the startup project if it isn't already.
4. Press **F5** (or **Ctrl+F5**) to build and run.

The app opens on the **Home Screen**, where you choose how to sign in.

### Database

The database file `FuturePathDB.mdf` is included in the project folder and is attached automatically through LocalDB when the app starts. The connection string is in `App.config`:

```xml
<add name="FuturePathDB"
     connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\FuturePathDB.mdf;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

`Program.cs` points `|DataDirectory|` at the project folder, so the app uses the `.mdf` file in the source tree rather than a copy in `bin/`.

> **Troubleshooting:** if the app can't connect to the database, check that LocalDB is installed. You can verify this by running `sqllocaldb info` in a command prompt, which should list `MSSQLLocalDB`.

---

## Usage

From the Home Screen, choose one of three roles:

- **Learner:** enter personal and academic details, complete the interest questionnaire, then view the advisory outcome, alternative degrees, funding options and summary report.
- **Career advisor:** log in to search for learners and review their advisory sessions and reports.
- **System administrator:** log in to search learners, view summaries and exception reports, and maintain the database.

---

## Project structure

```
FuturePath/
  FuturePath.slnx              # Solution file (open this in Visual Studio)
  FuturePath/
        Program.cs             # Application entry point
        App.config             # Runtime and connection string settings
        FuturePathDB.mdf       # Local database
        Presentation/          # Windows Forms UI (login, details, questionnaire,
                               #   outcome, funding, reports, admin screens)
        Business/              # Domain classes and handlers
                               #   (AdvisoryHandler, InformationHandler, ReportHandler, ...)
        Database/              # Data access classes
                               #   (UserAccountDA, DegreeDA, FundingDA, LearnerResultDA, ...)
        Properties/
```

---

## Authors

- [Kurtley Randelhoff](https://github.com/c0dingwkurtley-r)
- [Khanyi Zondi](https://github.com/khanyeezy)
- [Amkelo Dlamini](https://github.com/amkeloDev)
- [Katrina Endjala](https://github.com/katrina-nne)

## NB:

_This project is for academic use._
_A capstone project under the course INF2011S at UCT._
