# PromptStudio

> **"Microsoft Word for AI Prompts"** — A professional desktop application for structured, guided AI prompt engineering.

A modern, production-grade WPF (.NET 8) application that transforms prompt creation from chaotic improvisation into a systematic, professional process. Built with MVVM, Dependency Injection, EF Core (SQLite), and local AI integration via Ollama.

## 🎯 Key Features

- **8-Section Guided Editor**: Objective, Context, Role, Inputs, Task, Output Format, Rules, Iteration
- **Live Preview Panel**: Real-time formatting with emoji headers and beautifully formatted tables
- **Field-Specific AI Suggestions**: Context-aware recommendations powered by Ollama (llama3.1:8b)
- **Prompt Library**: Save, load, and reuse prompts locally with SQLite persistence
- **Smart Formatting Tools**:
  - Bold, Italic, Bullets, Numbering (with duplicate detection)
  - Alignment controls (Left, Center, Right)
  - Dynamic table creation with custom rows/columns
- **Professional UI**: Studio-themed design with purple accent color palette (#7C3AED, #6D28D9)
- **Local-First**: All data stored locally; optional Ollama integration for AI features

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- (Optional) [Ollama](https://ollama.com/) for local AI suggestions (runs on `localhost:11434`)

### Installation & Run
```powershell
# Clone the repository
git clone https://github.com/JuanPabloTorres/promptstudio.git
cd promptstudio

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the desktop application
cd src/PromptForge.Desktop
dotnet run
```

## 📁 Project Structure

```
PromptStudio/
├── src/
│   ├── PromptForge.Core/           # Domain models, interfaces, business logic
│   ├── PromptForge.Infrastructure/ # EF Core, SQLite, Ollama client
│   └── PromptForge.Desktop/        # WPF UI, ViewModels, XAML
├── tests/
│   └── PromptForge.Tests/          # Unit tests
├── docs/
│   └── DATABASE_STRATEGY.md        # EF Core initialization strategy
└── README.md
```

## 🏗️ Architecture

**Tech Stack:**
- **Framework**: WPF (.NET 8)
- **Architecture Pattern**: MVVM (CommunityToolkit.Mvvm)
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection
- **Database**: SQLite + EF Core (local-first, no cloud sync required)
- **AI Integration**: Ollama HTTP client (localhost:11434)
- **Logging**: Microsoft.Extensions.Logging
- **Principles**: Layered, SOLID, testable, extensible

**Core Components:**
- `PromptRepository`: CRUD operations for prompts
- `OllamaClient`: AI suggestion generation with field-specific context awareness
- `LivePreviewViewModel`: Real-time Markdown parsing and formatting
- `MainWindowViewModel`: Command orchestration, formatting logic, AI integration
- `DbInitializer`: SQLite setup, schema creation, data seeding

## 💻 Usage

1. **Create a New Prompt**: Click "✨ New" to start with blank fields
2. **Fill the Structured Form**: Complete 8 sections with context for your AI task
3. **Get AI Suggestions**: 
   - Set your Objective first (required gate)
   - Click the field you want suggestions for
   - Click "🤖 AI Studio" to get field-specific ideas
4. **Format Content**: Use toolbar buttons for Bold, Lists, Alignment, Tables
5. **Preview in Real-Time**: Right panel shows formatted output with your custom title
6. **Save & Reuse**: Save to library for future reference and iteration

## 🤖 AI Features

**Field-Specific Prompting**: The AI system understands context:
- **Objective**: "Define WHAT to achieve, not HOW"
- **Context**: "Background details, industry, situational facts"
- **Role**: "AI persona/expertise definition"
- **Inputs**: "Data types and format specifications"
- **Task**: "Atomic, measurable actions"
- **Output Format**: "Structure, data types, required elements"
- **Rules**: "Explicit constraints and boundaries"
- **Iteration**: "Refinement strategies"

Requires Ollama running locally with `llama3.1:8b` model.

## 📋 Database

Uses **EF Core with EnsureCreated()** approach:
- SQLite database created automatically on first run
- Schema defined in `PromptForgeDbContext`
- Idempotent seeding with default PromptOptions
- Local storage ensures privacy and offline functionality

See [docs/DATABASE_STRATEGY.md](docs/DATABASE_STRATEGY.md) for technical details.

## 🛣️ Roadmap

- [ ] Cloud sync via GraphQL (future)
- [ ] Dark/Light theme toggle (future)
- [ ] Plugin system for custom formatters (future)
- [ ] Multi-language support (future)
- [ ] Export to Markdown, PDF, Word (future)

## 🤝 Contributing

Contributions are welcome! Please ensure all tests pass and follow the existing code style:

```powershell
# Run tests
dotnet test

# Build without running
dotnet build
```

## 📄 License

MIT License — See LICENSE file for details

## 👨‍💻 Author

**Juan Pablo Torres** — [GitHub](https://github.com/JuanPabloTorres)

---

**Built with ❤️ for prompt engineers who value structure and quality.**
