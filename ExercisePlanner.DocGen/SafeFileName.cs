namespace ExercisePlanner.DocGen;

/// <summary>
/// Turns a name typed by the user (an exercise name, a capability) into a file name that is safe on
/// EVERY system, not just the one the program runs on. <see cref="Path.GetInvalidFileNameChars"/> is
/// per system: on Linux and macOS it allows ':' '?' '*' '"' '&lt;' '&gt;' '|' and '\', so a document
/// saved there kept them and could not be copied to Windows or a FAT/exFAT USB stick (found 2026-12-12:
/// "Tabletop: Winter Storm - SitMan.docx" on Linux).
/// </summary>
public static class SafeFileName
{
    // Windows' set (the strictest of the three systems): the nine reserved punctuation characters plus
    // the control characters 0–31.
    private static readonly char[] Invalid =
        ['<', '>', ':', '"', '/', '\\', '|', '?', '*', .. Enumerable.Range(0, 32).Select(i => (char)i)];

    /// <summary>Replaces every character Windows forbids with '_' and trims spaces from both ends.</summary>
    public static string Clean(string name)
        => string.Concat(name.Select(c => Array.IndexOf(Invalid, c) >= 0 ? '_' : c)).Trim();
}
