# Tassaruf AI — Architecture

Technical overview of the solution: how it is split into projects, how data and control flow at runtime, and how the AI assistant answers a question. For a quick introduction and screenshots, see the README.

**Stack:** VB.NET · WinForms (ERP) · WPF (AI assistant) · SQL Server · local [Ollama](https://ollama.com) for generation and embeddings · DPAPI for stored credentials.

---

## 1. Solution layout

```
TASSARUF_AI/
├── TassarufAI.slnx                  # solution (all 6 projects)
├── ARCHITECTURE.md
│
├── MiniTassaruf/                    # [WinForms, .NET Fx 4.8] the ERP desktop app
├── MiniTassaruf.Core/               # [Library,  .NET Fx 4.8] domain models, services, AI data types
├── MiniTassaruf.Data/               # [Library,  .NET Fx 4.8] SQL Server connection layer
│
├── TassarufAI/                      # [WPF, net10] AI assistant — development build, launched by the ERP
├── TassarufAI.Production/           # [WPF, net10] AI assistant — standalone deployment build
└── TassarufAI.ConfigTool/           # [WinForms, net10] writes the Production build's config file
```

| Project | Type | Target | Depends on | Role |
|---|---|---|---|---|
| `MiniTassaruf.Data` | Library | .NET Framework 4.8 | — | `ConnectionInfo`, `DatabaseService` |
| `MiniTassaruf.Core` | Library | .NET Framework 4.8 | Data | Models, ERP services, authentication, settings persistence, AI knowledge types |
| `MiniTassaruf` | WinForms exe | .NET Framework 4.8 | Core, Data | The ERP: login, customers, suppliers, products, invoices |
| `TassarufAI` | WPF exe | net10.0-windows | Core, Data | AI assistant, receives its session from the ERP |
| `TassarufAI.Production` | WPF exe | net10.0-windows | *(none)* | AI assistant for deployment: reads an encrypted config file |
| `TassarufAI.ConfigTool` | WinForms exe | net10.0-windows | *(none)* | Creates and tests that config file |

```mermaid
graph LR
    subgraph "Shared (.NET Framework 4.8)"
        Data[MiniTassaruf.Data]
        Core[MiniTassaruf.Core]
    end
    ERP[MiniTassaruf<br/>WinForms ERP]
    AI[TassarufAI<br/>WPF assistant, dev]
    PROD[TassarufAI.Production<br/>WPF assistant, deployed]
    CFG[TassarufAI.ConfigTool]

    Core --> Data
    ERP --> Core
    ERP --> Data
    AI --> Core
    AI --> Data
    ERP -. "launches + session file" .-> AI
    CFG -. "writes config.json" .-> PROD
```

---

## 2. Runtime flows

### 2.1 ERP startup (`MiniTassaruf/Program.vb`)

1. `ConnectionSettingsService` looks for saved settings in `%AppData%\MiniTassaruf\connection.config`. If found, the connection is tested.
2. If there are no valid saved settings, `ConnectionConfigForm` asks for the SQL Server, ERP database, AI knowledge-base database and SQL credentials, with a "Test Connection" button and an optional "Remember" setting.
3. `LoginForm` authenticates through `AuthenticationService` against the ERP `Users` table and builds a `SessionContext` (connection info and current user).
4. `MainDashboard` opens, with CRUD forms for customers, suppliers, products and invoices.

### 2.2 Launching the AI assistant from the ERP

The ERP and the assistant are separate processes on different runtimes (.NET Framework 4.8 and .NET 10), so the session is handed over through a short-lived file:

1. `MainDashboard.AIAssistant_Click` serializes the connection info and user name to `%TEMP%\tassaruf_ai_session.json`.
2. It locates `TassarufAI.exe` (`FindAiExePath`): the `TASSARUF_AI_EXE` environment variable, then the ERP's own folder, then the sibling project's build output.
3. It starts the assistant with the file path as the first argument.
4. `App.OnStartup` in `TassarufAI` reads the file, rebuilds `SessionContext.Instance`, and deletes the file.

### 2.3 How the assistant answers a question

The assistant is a small retrieval-augmented generation (RAG) pipeline over a curated FAQ-style knowledge base. The model is only allowed to rephrase approved answers.

```mermaid
sequenceDiagram
    participant U as User
    participant P as AssistantPanel
    participant E as EmbeddingService
    participant R as KnowledgeRetrieval
    participant B as PromptBuilder
    participant A as AIService
    participant O as Ollama

    Note over P: On load: KnowledgeBase reads Intents, Questions<br/>(+ stored embeddings), Keywords, RelatedTerms<br/>from the AI database into an in-memory KnowledgeCache
    U->>P: question (FR or AR)
    P->>E: EmbedAsync(question)
    E->>O: POST /api/embed
    O-->>E: vector
    P->>R: FindBestIntents(vector, 1)
    Note over R: cosine similarity vs. every stored<br/>question embedding, best score per intent
    R-->>P: best intent + score
    P->>B: Build(question, matches, user context)
    B-->>P: grounded prompt
    P->>A: AskAsync(prompt)
    A->>O: POST /api/generate (streaming)
    O-->>A: token stream
    A-->>P: tokens (repetition guard, retry)
    P-->>U: typed-out answer
    P->>P: LoggerService writes a JSON-lines entry with timings
```

Key design points:

- **Knowledge base:** four tables in a separate AI database: `Intents` (title, canonical answer, navigation path, common mistakes), `Questions` (example phrasings with a precomputed embedding stored as a JSON float array), `Keywords` and `RelatedTerms`. Everything is loaded into memory at startup, and retrieval is a brute-force cosine-similarity scan.
- **Confidence handling:** `IntentMatchResult` marks a score ≥ 0.60 as confident and 0.35–0.60 as uncertain. Below 0.60, `PromptBuilder` adds a low-confidence section that tells the model to say so and suggest rephrasing, listing nearby known questions.
- **Grounded prompt:** the system rules force the model to use only the knowledge-base section, never invent menus or procedures, and answer in a single language (French or Arabic, chosen in the UI). The approved answer is injected in its original language and the model only rephrases it.
- **Repetition guard:** `AIService` watches the token stream for a repeating 5-token pattern. It cuts the stream and retries up to twice, then asks the user to rephrase.
- **Observability:** each interaction is logged as one JSON line (question, retrieved intent, score, answer, and embed/retrieve/first-token/total timings in ms).

---

## 3. Project details

### 3.1 `MiniTassaruf.Data`
- `Models/ConnectionInfo.vb`: server, ERP DB name, AI DB name, SQL user/password. Builds both connection strings.
- `DatabaseService.vb`: opens ERP and AI connections (`GetErpConnection`, `GetAiConnection`) and tests them.

### 3.2 `MiniTassaruf.Core`
- **Models:** `Customer`, `Supplier`, `Product`, `Category`, `Invoice`, `InvoiceLine`, `UserInfo`, `SessionContext` (per-session state, with a shared static `Instance` used by the assistant).
- **Services:** `CustomerService`, `SupplierService`, `ProductService`, `InvoiceService` (parameterized ADO.NET; invoice header and lines are written in a transaction), `AuthenticationService` (checks username and hashed password against `Users`, rejects inactive accounts), `ConnectionSettingsService` (saves connection settings with the password protected by DPAPI, current-user scope).
- **AI types:** `KBIntent`, `KBQuestion`, `KnowledgeCache` (used by the dev assistant). `IntentData` and `QuestionData` are older DTOs that nothing references any more.

### 3.3 `MiniTassaruf` (ERP)
`Program`, `ConnectionConfigForm`, `LoginForm`, `MainDashboard`, `CustomersForm`, `SuppliersForm`, `ProductsForm`, `InvoicesForm`, `InvoiceLineForm`. Forms call the Core services directly and build their UI in code.

### 3.4 `TassarufAI` (assistant, development build)
- `Application.xaml(.vb)`: startup, session-file import, Light/Dark theme switching.
- `AssistantPanel.xaml(.vb)`: the chat UI. It orchestrates the whole pipeline in §2.3, plus a typing animation, "thinking" messages, suggestion cards, an animated Lottie mascot, FR/AR language switch and theme toggle.
- `Services/`: `EmbeddingService`, `KnowledgeBase`, `KnowledgeRetrieval`, `PromptBuilder`, `AIService`, `LoggerService` (logs to `%AppData%\TassarufAI\logs`).
- `Models/`: `OllamaClient`, `OllamaRequest`, `OllamaResponse`, `EmbedResponse`.
- `Integration/`: `ERPConnector` and `ERPContext` wrap the session so the assistant can know the current user and database.
- `Localization.vb`: French/Arabic strings (including RTL handling) · `Themes/`: `Light.xaml`, `Dark.xaml`.

### 3.5 `TassarufAI.Production` (assistant, deployment build)
The same assistant, made independent of the ERP so it can be shipped on its own:

| | `TassarufAI` (dev) | `TassarufAI.Production` |
|---|---|---|
| How it gets credentials | Session file from the ERP | `TassarufAI.Production.config.json` next to the exe |
| Depends on Core/Data | Yes | No: has its own `KBIntent`, `KBQuestion`, `KnowledgeCache`, `DatabaseService` |
| Current user | From the ERP login | Fixed generic user |
| Log location | `%AppData%\TassarufAI\logs` | `logs\` next to the exe |
| Extra | — | `ConfigService`, `AppConfig`, `AppSettings` |

If the config file is missing, the app tells the user to run the ConfigTool first.

### 3.6 `TassarufAI.ConfigTool`
A small WinForms utility for whoever deploys the Production build. It collects SQL server, database, credentials, Ollama URL and the assistant's executable path. It has **Test SQL** and **Test Ollama** buttons, and writes `TassarufAI.Production.config.json` into the chosen install folder with the SQL password encrypted by DPAPI (machine scope, so any account on that PC can run the app).

---

## 4. Data

| Database | Tables | Used by |
|---|---|---|
| ERP | `Users`, `Customers`, `Suppliers`, `Categories`, `Products`, `Invoices`, `InvoiceLines` | ERP |
| AI knowledge base | `Intents`, `Questions`, `Keywords`, `RelatedTerms` (read at startup) | Assistant |

The knowledge-base database is richer than what the assistant reads today. Besides the four tables above it models modules, screens and fields, step-by-step procedures, knowledge entries and relations, entities and aliases, synonyms, and a generic `Embeddings` table. The full schema:

![Knowledge base schema](docs/images/knowledge-base-schema.jpg)

The database creation and seed scripts are not part of this repository.

---

## 5. Configuration and secrets

- Nothing sensitive is stored in source. SQL credentials are entered at runtime and persisted only in DPAPI-encrypted form (`connection.config` for the ERP, `*.config.json` for Production). Both files, plus logs, are excluded in `.gitignore`.
- The Ollama endpoint and model names are defined in code (see below).
- Required local services: SQL Server (Express is fine) and Ollama with the generation and embedding models pulled.

---

## 6. Building and running

1. Open `TassarufAI.slnx` in a recent Visual Studio with the .NET 10 SDK and the .NET Framework 4.8 targeting pack.
2. Restore NuGet packages. The three .NET Framework projects use `packages.config` and restore into `<repo root>\packages\`.
3. Provide the databases (§4) and run Ollama with the models used by `AIService` and `EmbeddingService`.
4. Set `MiniTassaruf` as the startup project. Build `TassarufAI` once so that the ERP's **AI Assistant** menu can find it.

---

## 7. Known limitations

These are deliberate simplifications of the current version, listed here for clarity:

- Ollama URL (`http://localhost:11434`) and model names are hard-coded in `OllamaClient`, `EmbeddingService` and `AIService`. The Production config has an `OllamaUrl` field and a connectivity test, but the clients do not read it yet.
- The ERP and assistant share the SQL password through a temporary file during launch. It is deleted on startup, but a pipe or DPAPI-protected hand-off would be safer.
- Passwords in the ERP are compared as unsalted SHA-256 hashes; a salted KDF (PBKDF2 / Argon2) would be the production choice.
- Retrieval is an in-memory linear scan, which is fine for hundreds or a few thousand questions but would need an index beyond that.
- `TassarufAI` and `TassarufAI.Production` share a lot of code by copy rather than through a common library. Extracting a shared assistant library is the natural next refactor.
- No automated tests yet. `KnowledgeRetrieval.CosineSimilarity` and `PromptBuilder` are good first candidates because they are pure functions.
