# EventEase

A small Blazor web app for browsing local events, registering for them and
keeping track of attendance. Built with .NET 8 as part of my coursework.

## What it does

- **Event cards** - every event shows its name, date, location and description.
  Each card has an Edit view wired up with two-way data binding, so changes to
  a field update the event straight away.
- **Routing** - pages for Home, Events, Sign in and My attendance, plus a
  details page per event (`/event/{id}`) and a friendly not-found page for
  unknown addresses.
- **Registration form** - validated with Data Annotations (name required,
  email must be a valid address). Registering twice for the same event is
  caught and explained instead of crashing.
- **Session state** - a scoped `UserService` remembers who is signed in for
  the whole session, so forms come prefilled.
- **Attendance tracker** - a scoped `AttendanceTracker` stores which events a
  user registered for and lets them mark events as attended.

## Run it

You need the .NET 8 SDK.

```bash
dotnet run
```

Then open the https URL shown in the terminal.
