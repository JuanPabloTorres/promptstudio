# PromptForge

A modern, production-grade WPF (.NET 8) desktop application for guided AI prompt engineering. Built with MVVM, DI, EF Core (SQLite), and a scalable architecture. 

## Features
- Structured prompt documents (sections, fields, options)
- 3-panel UI: Library, Form Editor, Live Preview
- Local-first storage (SQLite, EF Core)
- Optional local AI assistant (Ollama)
- Extensible, testable, and cloud-ready (future GraphQL sync)

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/)
- (Optional) [Ollama](https://ollama.com/) for local AI suggestions

### Setup
```sh
# Restore and build all projects
cd PromptForge
 dotnet restore
 dotnet build

# Run the desktop app
cd src/PromptForge.Desktop
 dotnet run
```

### Project Structure
- `src/PromptForge.Core` - Domain models, interfaces
- `src/PromptForge.Infrastructure` - EF Core, SQLite, Ollama client
- `src/PromptForge.Desktop` - WPF UI, ViewModels, DI
- `tests/PromptForge.Tests` - Unit tests
- `docs/` - Architecture notes

## Architecture
- MVVM (CommunityToolkit.Mvvm)
- DI (Microsoft.Extensions.DependencyInjection)
- Logging (Microsoft.Extensions.Logging)
- EF Core (SQLite)
- Layered, SOLID, testable

## Roadmap
- [ ] Cloud sync via GraphQL (future)
- [ ] Dark/light theme (future)

## License
MIT
