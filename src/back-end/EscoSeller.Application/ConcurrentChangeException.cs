namespace EscoSeller.Application;

/// <summary>The record changed after the person opened it: saving now would silently undo that other change (docs/04).</summary>
public sealed class ConcurrentChangeException() : Exception("The record changed after it was read.");
