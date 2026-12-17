# nakedstack-contracts

Libreria .NET dei tipi condivisi tra backend (`nakedstack-api`) e client di nakedstack.

## Contenuto

- `Pages/` — `Page`, `PageKinds`, `PageTreeNode`, `PageWithBlocks`, `Block`, `BlockContent`, `RichTextSpan`, `BlockTypes` e i payload di richiesta.
- `Agents/` — `AgentInfo`, `SkillInfo`, `AgentsResponse`, `AskRequest`, `AskResponse`, `SkillOutcome`.
- `Ai/` — `AiActions`, `AiBlockOp`, `BlockDraft`, `AiPageResponse`, `PageAiRequest`.
- `Chat/` — `ChatEntry`, `ChatRequest`, `ChatResponse`, `PageChatRequest`, `PageChatResponse`.
- `ConceptMap/` — `RawGraphNode`, `RawGraphEdge`, `ConceptMapPayload`, `ConceptMapResponse`, `ConceptMapVersion`.
- `Legacy/` — `ParsedResponse`, `SearchRequest`, `ExpandRequest`, `SuggestionsRequest`, `TitleRequest`, `ErrorResponse`, costanti `Languages` e `DetailLevels`.
- `NakedStackJson` — opzioni `System.Text.Json` condivise (camelCase, campi null omessi).
- `Optional<T>` — wrapper per distinguere campo assente da null esplicito negli aggiornamenti parziali.

## Build

```powershell
dotnet build NakedStack.Contracts.sln
```

Target: `net10.0`. Nessuna dipendenza esterna.

## Uso

```powershell
dotnet add <progetto> reference ..\nakedstack-contracts\src\NakedStack.Contracts\NakedStack.Contracts.csproj
```

```csharp
using NakedStack.Contracts.Pages;
using NakedStack.Contracts.Ai;
```
