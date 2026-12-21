namespace Cirreum.Components.Tests;

/// <summary>
/// A row with a nested field whose parent can be null.
/// </summary>
public sealed record Visit(int Id, string Name, Place? Place);
