# Haimen Hospital System

A Windows desktop app for running a small hospital. Patients book visits and read their medical records, doctors write those records, receptionists run the front desk, and admins look after the users and the system.

It is written in C# with Windows Forms (.NET 10) and keeps its data in SQL Server LocalDB.

## Setting it up

You need Windows, Visual Studio with the **.NET desktop development** workload, the **.NET 10 SDK**, and **SQL Server Express LocalDB** (a Visual Studio component).

**1. Create the database.** Run the two scripts in the `Database` folder, in this order, from the project folder:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -i Database\schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i Database\seed.sql
```

Or open each file in Visual Studio, press **Execute**, and connect to `(localdb)\MSSQLLocalDB`.

`schema.sql` creates the tables and `seed.sql` fills them with sample data. Running them again resets everything to the sample data.

**2. Run the app.** Open `Haimen Hospital System.slnx`, set **Haimen Hospital System** as the startup project and press **F5**.

## Signing in

Each account opens its own version of the app. The password for all of them is `Password123!`

| Role | Email |
|---|---|
| Patient | `sara@haimen.test` |
| Doctor | `amina@haimen.test` or `omar@haimen.test` |
| Receptionist | `reception@haimen.test` |
| Admin | `admin@haimen.test` |

## What each role can do

**Patient**
- **Home:** upcoming and recent visits, the latest records, and any notices from the hospital.
- **Book:** choose a doctor, a day and a free time, then give a reason. Visits can be moved or cancelled from Home. Cancelling asks for the appointment number on the card.
- **Medical Record:** read records and open attached files (double-click).
- **Review:** rate a doctor after a completed visit.

**Doctor**
- **Home:** upcoming visits and the latest records they wrote.
- **Patients:** find a patient by national ID, then add or update a record and attach files.

**Receptionist**
- **Home:** upcoming visits, with a **Complete** button once a visit has started.
- **Book** and **Search:** book, move or cancel a visit for a patient, and read (but not change) their records.
- **Register:** add a new patient from the National Registry.

**Admin**
- **Send Warning** and **Request Information Update:** both appear on the user's Home page if they are a patient.
- **Doctor Reviews:** average ratings and every review.
- **System Health:** live checks of the database, registry, password hashing and storage.

Patients, doctors and receptionists can also see **Doctor Timings**, and everyone can use **Report Bug**. The admin reads the reports on their Home page.

## A quick walkthrough

1. Sign in as **Sara** and book a visit with Dr Omar (he works Monday, Tuesday and Thursday). It appears on Home, where it can be moved or cancelled.
2. Sign in as **Dr Amina**, search for Sara's national ID `2001-0130-0005`, open her record and add a new one.
3. Sign in as the **receptionist**, open Register and enter `1995-0412-0007` with any new email address. Press **Send code**, type in the code (see below), and the patient is registered.
4. Sign in as the **admin**, send Sara a warning, then sign back in as Sara to see it on her Home page.

## Things to know

- **Emails are not really sent.** Verification codes are saved as text files in `%LOCALAPPDATA%\Haimen Hospital\Outbox`. Paste that path into File Explorer and open the newest file to read the code.
- **The National Registry is a sample file,** `NationalRegistry.json`. Only people listed in it can sign up or be registered.
- **A patient registered at the desk has no password yet.** They choose one with **Forgot your password?** on the sign-in screen.
- **"Can't reach the database"** means LocalDB isn't running or the scripts haven't been run. Start it with `sqllocaldb start MSSQLLocalDB`.

## How the code is organised

| Folder | What it holds |
|---|---|
| `Haimen Hospital System` | The windows and pages the user sees |
| `HaimenHospital.Core` | The rules (`Services`), the data classes (`Models`) and the database code (`Data`) |
| `HaimenHospital.Tests` | 104 unit tests for the rules |
| `Database` | The two SQL scripts |

Pages call a service, the service checks the rules, and a repository reads or writes the database. Passwords are stored as salted hashes, never as plain text.

Run the tests from Visual Studio's Test Explorer, or with `dotnet test`. GitHub Actions builds the project and runs them on every push.
