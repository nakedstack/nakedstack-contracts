# nakedstack-contracts

Libreria .NET dei tipi condivisi tra backend (`nakedstack-api`) e client di nakedstack.

## Contenuto

### `Pages/`

- `Page` — pagina o cartella (`Kind`: `page` o `folder`), `Profile` (`ContentProfile` per pagine e cartelle), `ParentId`, `Icon`, `Cover`, `IsFavorite`, date.
- `ContentProfile` — profilo di una pagina o cartella: `Summary`, `Tags`, `Themes`, `Topics`, `Keywords`, `Synonyms`, `Entities`, `ContentTypes`, `Tones`, `Reflections`, `Questions`, `OpenQuestions`, `Prerequisites`, `RelatedTopics`, `UseCases`, `Examples`, `Risks`, `NextSteps`, `Sources`, `PlacementHints`, `NotBelongsHere`, `Audience`, `Difficulty`, `Language`, `Maturity`, `KeyConcepts`, `Glossary`, `CommonMisconceptions`, `BestPractices`, `AntiPatterns`, `Comparisons`, `History`, `Standards`, `Tools`, `Technologies`, `Languages`, `Frameworks`, `Libraries`, `Commands`, `Formulas`, `CodeSnippets`, `DataStructures`, `Algorithms`, `Patterns`, `Architectures`, `Security`, `Performance`, `Testing`, `Deployment`, `Troubleshooting`, `Faq`, `Checklists`, `DecisionCriteria`, `Tradeoffs`, `Limitations`, `Alternatives`, `Dependencies`, `Compatibility`, `Versions`, `Licenses`, `Costs`, `Complexity`, `LearningPath`, `Exercises`, `Projects`, `References`, `Aliases`, `Abbreviations`, `Acronyms`, `Metrics`, `Benchmarks`, `CounterExamples`, `Analogies`, `Quotes`, `OpenProblems`, `ResearchDirections`, `Ethics`, `Regulations`, `Accessibility`, `Scalability`, `Reliability`, `Observability`, `Maintainability`, `Usability`, `Interoperability`, `Portability`, `Extensibility`, `Modularity`, `Reusability`, `Testability`, `Documentation`, `Community`, `Ecosystem`, `Stability`, `Popularity`, `Adoption`, `LearningCurve`, `Signature`.
- `PageKinds` — costanti `Page` e `Folder`.
- `PageTreeNode` — nodo dell'albero con figli.
- `PageWithBlocks` — pagina con blocchi e flag `IsEmpty`.
- `Block` — blocco della pagina (`Type`, `Content`, `Text`, `Position`).
- `BlockContent` — contenuto tipizzato: `RichText`, `Language`, `Url`, `Caption`, `Icon`, `PageId`, `Expanded`, `Table`.
- `RichTextSpan`, `RichTextAnnotations` — testo con annotazioni inline.
- `BlockTypes` — tipi supportati: `paragraph`, `heading_1/2/3`, `bulleted_list_item`, `numbered_list_item`, `toggle`, `code`, `divider`, `quote`, `subpage`, `callout`, `image`, `table`.
- Payload di richiesta: `CreatePageRequest` (con `Kind`), `UpdatePageRequest`, `CreateBlockRequest`, `UpdateBlockRequest`, `ReorderBlocksRequest`, `BulkBlocksRequest`, `ReplaceBlocksRequest`, `ApplyAiOpsRequest`, `InlineAiRequest`.
- Risposte: `PageTreeResponse`, `CreatePageResponse`, `UpdatePageResponse`, `ToggleFavoriteResponse`, `RestorePageResponse`, `DeletePageResponse`, `PermanentDeleteResponse`, `CreateBlockResponse`, `UpdateBlockResponse`, `DeleteBlockResponse`, `BlocksResponse`, `InlineAiResponse`.

### `Agents/`

- `AgentInfo` — descrizione pubblica di un agente (`Id`, `Name`, `Role`, `Description`, `Skills`).
- `SkillInfo` — descrizione pubblica di una skill (`Id`, `Name`, `Description`).
- `AgentsResponse` — catalogo degli agenti.
- `MessageIntents` — intenti del messaggio: `greeting`, `request`, `question`, `answer`, `insult`, `other`.
- `AskRequest` — richiesta unificata: `Message`, `History`, `PageId`, `Language`, `DetailLevel`, `AnsweringQuestion`, `MemoryId`.
- `AskResponse` — risposta unificata: `Reply`, `ReplyBlocks`, `Sources`, `AgentId`, `AgentName`, `AgentRole`, `NeedsTopic`, `DetailLevel`, `Intent`, `Stored`, `Question`, `BlockOps`, `HasBlockChanges`, `Preview`, `Decision`, `PageTitle`, `RelatedPage`, `Skill`, `Activity`.
- `AgentQuestion` — domanda di chiarimento con `Prompt`, `Options`, `AllowFreeText`.
- `AgentQuestionOption` — opzione di risposta (`Id`, `Label`, `Description`).
- `WorkStep` — fase di lavoro (`Kind`: `jev`, `agent`, `subagent`, `skill`; `Id`, `Name`, `Detail`, `Status`, `DurationMs`).
- `RelatedPage` — pagina esistente collegata alla risposta (`Id`, `Title`).
- `SkillOutcome` — esito di una skill che modifica la biblioteca (`SkillId`, `SkillName`, `Message`, `PageId`, `PageTitle`, `PageKind`, `GraphTopicId`, `GraphTitle`, `ConceptMapId`, `Tree`, `Favorites`).

### `Ai/`

- `AiActions` — azioni AI: `chat`, `generate`, `append`, `rewrite`, `rewrite_selection`, `auto`.
- `AiDecision` — decisione JEV sull'azione e sulla collocazione (`Action`, `NewPageTitle`, `ParentPageId`, `ParentPageTitle`, `Reason`).
- `AiBlockOp`, `AiBlockOpTypes` — operazioni sui blocchi (`append`, `replace_all`, `insert_after`, `update_block`).
- `BlockDraft` — bozza di blocco proposta dall'AI.
- `AiPreview`, `AiPreviewBlock`, `AiPreviewChanges` — anteprima delle modifiche.
- `AiPageResponse`, `PageAiRequest` — risposta e richiesta del pannello AI di pagina.
- `ApplyAiResponse` — risposta di applicazione delle operazioni AI.

### `Chat/`

- `ChatEntry` — messaggio della cronologia (`Role`, `Content`).
- `ChatRequest`, `ChatResponse` — chat libera.
- `PageChatRequest`, `PageChatResponse` — chat sulla pagina.

### `ConceptMap/`

- `RawGraphNode`, `RawGraphEdge` — nodi e archi grezzi.
- `ConceptMapPayload` — payload persistito (`Topic`, `Nodes`, `Edges`, `Positions`).
- `ConceptMapVersion`, `ConceptMapSummary` (con `ParentPageId`), `ConceptMapListResponse`, `ConceptMapView`.
- `GenerateConceptMapRequest`, `UpdateConceptMapTopicRequest`, `SavePositionsRequest`, `NodePositionEntry`.
- `NodeDescriptionRequest`, `NodeDescriptionResponse`, `NodeChatRequest`, `NodeChatResponse`.

### `Rag/`

- `RagChunk` — passaggio recuperato (`SourceType`, `SourceId`, `PageId`, `Title`, `Content`, `Score`, `RerankScore`).
- `RagSearchRequest`, `RagSearchResponse`, `RagStatsResponse`, `ReindexResponse`.
- `RagMemoryItem` — voce della memoria vettoriale (`Id`, `SourceType`, `SourceId`, `PageId`, `PageTitle`, `PageDeleted`, `Title`, `Content`, `ContentBlocks`, date).
- `RagMemoryListResponse`, `RagCleanupResponse`.

### `Rendering/`

- `RenderNode` — nodo di rendering (`Type`, `Text`, `Language`, `Children`) per paragrafi, grassetto, codice, liste, tabelle e keyword.

### `Legacy/`

- `ParsedResponse`, `SearchRequest`, `ExpandRequest`, `SuggestionsRequest`, `TitleRequest`, `ErrorResponse`.
- `Languages` (`it`, `en`, `es`, `fr`) e `DetailLevels` (`base`, `intermedio`, `avanzato`).

### Altro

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
using NakedStack.Contracts.Agents;
using NakedStack.Contracts.Ai;
```
