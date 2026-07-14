# Koala interview exercise

This is a deliberately small ASP.NET Core Razor Pages application for a 15–20 minute interview exercise.

## The scenario

We want to reduce the time it takes to turn a client’s message into a quote-ready enquiry.

This prototype uses AI to extract structured information from a client’s message. Use AI to investigate the implementation and make one improvement.

You are not expected to finish the feature. At the end, explain what you changed, what you rejected, and what risks remain.

## Start the application

If you already have the .NET 8 SDK:

```bash
dotnet run
```

If you don't have .NET installed, use the setup script. It downloads a local copy of the SDK into `./.dotnet` (no admin rights, nothing installed system-wide) and starts the app.

macOS / Linux:

```bash
./setup.sh
```

Windows (PowerShell):

```powershell
.\setup.ps1
```

Open the URL printed in the terminal. The relevant experience is the home page.

## Available context

- [Product rules](docs/product-rules.md)
- [Current AI prompt](docs/current-ai-prompt.md)

You may use your preferred AI tool or the one provided by the interviewer.
