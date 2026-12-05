# Microsoft Foundry with ASP.NET Core Web API (Clean Architecture)

Companion demo for the learning guide by **Kamlesh Shamnani**.

> This is the **Clean Architecture** version of [foundry-aspnetcore-webapi](https://github.com/kamlesh-shamnani/foundry-aspnetcore-webapi).
> Same features, same endpoints, same web page; the code is split into 4 projects.
> New to AI? Start with the simple version, which the PDF guide follows.

One ASP.NET Core Web API that talks to an AI model through **one interface** (`IChatClient` from Microsoft.Extensions.AI).

- Start **free** on your own machine with **Foundry Local**. No Azure account needed.
- Later, switch to **Azure Foundry** by changing **one setting**. No code changes.

```json
"AI": { "Provider": "Local" }     // free, on your machine
"AI": { "Provider": "Foundry" }   // Azure Foundry, needs an Azure subscription
```

## How it works

```
Controller  -->  IChatClient  -->  ChatClientFactory  -->  Foundry Local   (Provider = Local)
                                                      -->  Azure Foundry   (Provider = Foundry)
```

The Application layer only knows `IChatClient`. Only the Infrastructure layer (`AI/ChatClientFactory.cs`) knows which provider is used.
When `Provider` is `Local`, `Infrastructure/AI/FoundryLocalStarter.cs` starts Foundry Local inside the app at startup.
Both Foundry Local and Azure Foundry accept the OpenAI-style API, so one factory serves both.

---

## Part A: Run it locally (free)

### 1. Prerequisites

- Windows 10 or 11, 64-bit (also works on macOS)
- At least 8 GB RAM (16 GB recommended) and a few GB of free disk space for the model
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Internet access the first time (to download the model)
- No GPU needed. Foundry Local uses your CPU if there is no GPU or NPU.

### 2. Run the API

```bash
cd src/FoundryChat.Api
dotnet run
```

That is all. No separate install is needed: Foundry Local comes as a NuGet package and starts **inside** the Web API.

On the **first run** the app:

1. downloads hardware acceleration packages for your PC (if any),
2. downloads the `qwen2.5-0.5b` model (a few hundred MB, so it can take some minutes),
3. loads the model and starts a local OpenAI-style service on `http://127.0.0.1:52495`.

Later runs skip the downloads and start much faster. Wait for the line `Foundry Local is ready` before you send requests.

> To use a different model, change `AI:Local:ModelAlias` in `appsettings.json`.
> If port 52495 is already in use on your PC, change `AI:Local:WebUrl`.

### 3. Try it

**Easiest: open the web page** at **http://localhost:5214**. It has a chat window (with streaming) and a tab for each example.


Open `src/FoundryChat.Api/FoundryChat.Api.http` in Visual Studio or VS Code (REST Client extension) and send the requests, or use PowerShell:

```powershell
Invoke-RestMethod http://localhost:5214/api/ai-info

Invoke-RestMethod -Method Post -Uri http://localhost:5214/api/chat `
  -ContentType "application/json" `
  -Body '{"message":"What is an API?"}'
```

> In Windows PowerShell, `curl` is a short name for `Invoke-WebRequest`, so curl-style options like `-H` and `-d` do not work. Use `Invoke-RestMethod` as shown above, or `curl.exe`.

| Endpoint | What it shows |
|---|---|
| `GET /api/ai-info` | Which provider and model are in use |
| `POST /api/chat` | One question, one answer |
| `POST /api/chat/stream` | The answer arrives word by word |
| `POST /api/conversations/{id}` | Chat with history (the model remembers earlier messages) |
| `GET /api/conversations/{id}` | See the history that is sent to the model |

For step-by-step tests with expected results, see **[TESTING.md](TESTING.md)**.

> A small local model gives simpler answers than a cloud model. That is expected, not a bug.

---

## More examples: a customer support story

Three small examples that show how businesses use AI models today. Each one has its own tab on the web page.

| # | Example | Technique | Real-world use |
|---|---|---|---|
| 1 | Ticket helper | Prompt templates | Summarise tickets, draft replies for an agent to check |
| 2 | Ticket triage | Structured output | Sort tickets by category and urgency into a C# object |
| 3 | Order assistant | Tool calling | A chatbot that calls your C# methods to look up real orders |

> Examples 2 and 3 work best with a bigger model such as `phi-4-mini` (16 GB RAM recommended).

Full explanation and code walkthrough: **[docs/examples.md](docs/examples.md)**

---

## Part B: Switch to Azure Foundry (coming in the guide)

1. Create a Foundry resource and project, and deploy a model (covered in the guide).
2. Put the endpoint and deployment name in the `Foundry` section of `appsettings.json`.
3. Save the key as a user secret (never in `appsettings.json`):

   ```bash
   dotnet user-secrets set "AI:Foundry:ApiKey" "<your key>"
   ```

4. Change one line: `"Provider": "Foundry"`
5. Run again and call `GET /api/ai-info`. Same API, different model.

> Azure Foundry costs money per use. Delete the resources when you finish.

---

## Project structure (Clean Architecture)

Dependencies point **inwards**: the inner layers do not know the outer ones.

```
FoundryChat.Api  ──►  FoundryChat.Application  ──►  FoundryChat.Domain
      │                       ▲
      └──►  FoundryChat.Infrastructure
```

| Project | Role | Contains |
|---|---|---|
| **FoundryChat.Domain** | Business ideas. No packages | `Order`, `TicketTriage` |
| **FoundryChat.Application** | **What** the app does. Talks to AI only through `IChatClient` | `IChatService` / `ChatService`, `ISupportService` / `SupportService`, prompts, order tools, the interfaces `IConversationStore` and `IOrderRepository` |
| **FoundryChat.Infrastructure** | **How** things are done. The only project that knows the AI provider | Settings, `ChatClientFactory`, Foundry Local start-up, in-memory conversation store and fake orders |
| **FoundryChat.Api** | The web app. **The only project you run** | Thin controllers, `Program.cs`, the web page, `appsettings.json` |

```
src/
├── FoundryChat.Domain/
│   ├── Order.cs
│   └── TicketTriage.cs
├── FoundryChat.Application/
│   ├── Chat/IChatService.cs                 chat, streaming, conversations   (front door)
│   ├── Chat/ChatService.cs                  ◄ start reading here
│   ├── Support/ISupportService.cs           the 3 support examples           (front door)
│   ├── Support/SupportService.cs            prompt templates, structured output, tool calling
│   ├── Support/SupportPrompts.cs
│   ├── Support/OrderTools.cs                C# methods the model may call
│   ├── Abstractions/IConversationStore.cs   "keep chat history"   (implemented in Infrastructure)
│   ├── Abstractions/IOrderRepository.cs     "find orders"         (implemented in Infrastructure)
│   ├── Contracts/Results.cs                 ConversationMessage, TriageResult, ProviderInfo
│   └── DependencyInjection.cs               AddApplication()
├── FoundryChat.Infrastructure/
│   ├── AI/AiSettings.cs                     Provider: Local | Foundry
│   ├── AI/ChatClientFactory.cs              the ONLY place that knows the provider
│   ├── AI/FoundryLocalStarter.cs            starts Foundry Local (plumbing)
│   ├── AI/FoundryLocalLifetime.cs           stops it cleanly (plumbing)
│   ├── Persistence/InMemoryConversationStore.cs
│   ├── Persistence/InMemoryOrderRepository.cs
│   └── DependencyInjection.cs               AddInfrastructureAsync()
└── FoundryChat.Api/
    ├── Controllers/                         AiInfo, Chat, Conversation, Support (thin)
    ├── Models/Requests.cs                   request and response shapes
    ├── wwwroot/index.html                   the web page
    ├── Program.cs
    └── appsettings.json
```

### Public or internal?

Each project makes **public** only what other projects need: the service interfaces (`IChatService`, `ISupportService`), the abstractions, the contracts and the `AddApplication()` / `AddInfrastructureAsync()` methods. Services and helpers are **internal**. Each class starts with a comment that says `PUBLIC` or `INTERNAL`.

### Why this split helps

- **Switching to Azure Foundry** changes only the `AI` settings; Infrastructure creates a different `IChatClient`, and the Application layer does not change.
- **Real storage later:** implement `IConversationStore` with a database or cache, or `IOrderRepository` with your real order system, and register it in `AddInfrastructureAsync`. The chat and support logic does not change.
