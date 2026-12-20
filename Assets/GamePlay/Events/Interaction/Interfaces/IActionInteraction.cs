
/// <summary>
/// Attempts the contextuakl interaction associated with Action
/// </summary>
public interface IActionInteraction
{
     /// <summary>
    /// Returns true if an interaction claimed the press.
    /// </summary>
    bool TryInteract();
}
