# EventEase

A small Blazor web app for browsing local events, registering for them and
keeping track of attendance. Built with .NET 8 as part of my coursework.

## What it does

- **Event cards** - every event shows its name, date, location and description.
  Each card has an Edit view wired up with two-way data binding. Edits are
  validated before they are kept (no empty names, no past or broken dates),
  and Cancel puts the original values back.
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
- **Performance** - the events list is paginated (6 cards per page) with the
  sort done once and `@key` on each card, so it stays fast with large lists.

## Run it

You need the .NET 8 SDK.

```bash
dotnet run
```

Then open the https URL shown in the terminal.
