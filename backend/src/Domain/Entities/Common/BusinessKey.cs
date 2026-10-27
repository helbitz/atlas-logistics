using System.Security.Cryptography;

namespace Atlas.Domain.Entities.Common;

/// <summary>
/// Generates the human-facing business keys (tracking numbers, work-order numbers,
/// employee numbers) that end up on paperwork and must be unique.
///
/// The previous implementation used <c>new Random().Next(10000, 99999)</c>: only 90k
/// values per day, and because <see cref="Random"/>'s default seed is time-based, two
/// requests in the same clock tick produced the identical key — a guaranteed duplicate
/// under load. Keys here come from a CSPRNG (30^6 ≈ 7×10^8 per prefix/day) and the
/// per-organization unique indexes in the database are the final arbiter.
/// </summary>
public static class BusinessKey
{
    // Crockford-style alphabet: no I, L, O or U so keys survive phone transcription.
    private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

    public static string Create(string prefix, int length = 6)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("Business keys need a prefix.", nameof(prefix));
        if (length is < 4 or > 16)
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be between 4 and 16.");

        var bytes = RandomNumberGenerator.GetBytes(length);
        var suffix = new char[length];
        for (var i = 0; i < length; i++)
            suffix[i] = Alphabet[bytes[i] % Alphabet.Length];

        return $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{new string(suffix)}";
    }
}
