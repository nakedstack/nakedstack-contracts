using NakedStack.Contracts.Ai;
using NakedStack.Contracts.Chat;
using NakedStack.Contracts.Pages;
using NakedStack.Contracts.Rag;
using NakedStack.Contracts.Rendering;

namespace NakedStack.Contracts.Agents;

/// <summary>Descrizione pubblica di una skill: un'azione concreta che un agente sa eseguire sui contenuti.</summary>
public sealed class SkillInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

/// <summary>Descrizione pubblica di un agente della biblioteca, con le proprie skill.</summary>
public sealed class AgentInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<SkillInfo> Skills { get; set; } = new();
}

/// <summary>Risposta di GET /api/agents: catalogo degli agenti e delle loro skill.</summary>
public sealed class AgentsResponse
{
    public List<AgentInfo> Agents { get; set; } = new();
}

/// <summary>Payload di POST /api/ai/ask: richiesta all'assistente con contesto di vista opzionale.</summary>
public sealed class AskRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ChatEntry> History { get; set; } = new();

    /// <summary>Pagina (o cartella) aperta nella vista corrente; assente fuori da una pagina esistente.</summary>
    public string? PageId { get; set; }

    public string Language { get; set; } = "it";
    public string DetailLevel { get; set; } = "base";

    /// <summary>True quando il messaggio risponde a una domanda di chiarimento dell'assistente.</summary>
    public bool AnsweringQuestion { get; set; }

    /// <summary>Id di un contenuto della memoria vettoriale da riprendere e continuare.</summary>
    public long? MemoryId { get; set; }
}

/// <summary>Opzione di risposta a una domanda di chiarimento dell'assistente.</summary>
public sealed class AgentQuestionOption
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Description { get; set; }
}

/// <summary>Domanda di chiarimento con opzioni di risposta.</summary>
public sealed class AgentQuestion
{
    public string Prompt { get; set; } = string.Empty;
    public List<AgentQuestionOption> Options { get; set; } = new();
    public bool AllowFreeText { get; set; } = true;
}

/// <summary>Fase del lavoro svolto per una richiesta: JEV, agente, sotto agente o skill.</summary>
public sealed class WorkStep
{
    /// <summary>jev, agent, subagent oppure skill.</summary>
    public string Kind { get; set; } = "jev";
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Detail { get; set; }

    /// <summary>done, proposed, skipped oppure error.</summary>
    public string Status { get; set; } = "done";
    public long DurationMs { get; set; }
}

/// <summary>Pagina esistente collegata alla risposta dell'assistente.</summary>
public sealed class RelatedPage
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}

/// <summary>Esito di una skill che ha modificato la biblioteca (pagina, cartella o grafico).</summary>
public sealed class SkillOutcome
{
    public string SkillId { get; set; } = string.Empty;
    public string SkillName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    /// <summary>Pagina o cartella creata o aggiornata.</summary>
    public string? PageId { get; set; }
    public string? PageTitle { get; set; }

    /// <summary>page oppure folder.</summary>
    public string? PageKind { get; set; }

    /// <summary>Grafico creato o aggiornato.</summary>
    public string? GraphTopicId { get; set; }
    public string? GraphTitle { get; set; }
    public long? ConceptMapId { get; set; }

    /// <summary>Albero e preferiti aggiornati, presenti quando la skill modifica le pagine.</summary>
    public List<PageTreeNode>? Tree { get; set; }
    public List<PageTreeNode>? Favorites { get; set; }

    /// <summary>Blocchi aggiornati della pagina, presenti per create_page e update_page.</summary>
    public List<Block> Blocks { get; set; } = new();
    public bool IsEmpty { get; set; }
}

/// <summary>Risposta di POST /api/ai/ask.</summary>
public sealed class AskResponse
{
    public string Reply { get; set; } = string.Empty;
    public List<RenderNode> ReplyBlocks { get; set; } = new();
    public List<RagChunk> Sources { get; set; } = new();

    /// <summary>Agente che ha gestito la richiesta.</summary>
    public string AgentId { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string AgentRole { get; set; } = string.Empty;

    /// <summary>True quando manca un argomento: l'agente chiede all'utente di cosa vuole parlare.</summary>
    public bool NeedsTopic { get; set; }

    /// <summary>Livello di dettaglio deciso da JEV per questa richiesta: base, intermedio o avanzato.</summary>
    public string DetailLevel { get; set; } = "base";

    /// <summary>Intento del messaggio deciso da JEV: greeting, request, question, answer, insult o other.</summary>
    public string Intent { get; set; } = MessageIntents.Other;

    /// <summary>True quando l'informazione dell'utente e stata archiviata senza risposta.</summary>
    public bool Stored { get; set; }

    /// <summary>Domanda di chiarimento con opzioni di risposta, quando l'agente ha bisogno di informazioni.</summary>
    public AgentQuestion? Question { get; set; }

    /// <summary>Traccia delle attivita svolte: JEV, agente, sotto agenti e skill.</summary>
    public List<WorkStep> Activity { get; set; } = new();

    /// <summary>Pagina esistente che parla dello stesso argomento, se trovata.</summary>
    public RelatedPage? RelatedPage { get; set; }

    /// <summary>Operazioni sui blocchi proposte dallo Scrittore (solo con pagina aperta).</summary>
    public List<AiBlockOp> BlockOps { get; set; } = new();
    public bool HasBlockChanges { get; set; }
    public AiPreview? Preview { get; set; }
    public AiDecision? Decision { get; set; }
    public string? PageTitle { get; set; }

    /// <summary>Esito di una skill eseguita direttamente (creazione cartella, grafico, ecc.).</summary>
    public SkillOutcome? Skill { get; set; }
}
