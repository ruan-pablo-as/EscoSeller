namespace EscoSeller.Domain;

/// <summary>A business rule was broken. The message is in pt-BR and can be shown to the user (docs/12).</summary>
public sealed class DomainRuleException(string message) : Exception(message);
