namespace NakedStack.Contracts.Agents;

/// <summary>Tipi di messaggio che l'utente puo inviare all'assistente.</summary>
public static class MessageIntents
{
    /// <summary>Saluti, presentazioni, ringraziamenti, congedi e cortesie.</summary>
    public const string Greeting = "greeting";

    /// <summary>Richieste di azione: creare, aggiungere, riscrivere, organizzare, cercare, generare.</summary>
    public const string Request = "request";

    /// <summary>Domande, richieste di spiegazione, chiarimento o informazione.</summary>
    public const string Question = "question";

    /// <summary>Risposte dell'utente, informazioni fornite, conferme, negazioni o correzioni.</summary>
    public const string Answer = "answer";

    /// <summary>Insulti, offese, provocazioni o linguaggio ostile.</summary>
    public const string Insult = "insult";

    /// <summary>Messaggi non classificabili: rumore, testo casuale, vuoto o incomprensibile.</summary>
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        Greeting, Request, Question, Answer, Insult, Other,
    };
}
