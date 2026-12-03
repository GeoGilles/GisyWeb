using System.Security.Cryptography;
using System.Text;

namespace GisyWeb.Services;

/// <summary>
/// Condensat du mot de passe d'administration du portail, au format
/// <c>pbkdf2$itérations$sel$empreinte</c> — le même format que le cadre.
/// Le mot de passe lui-même n'existe nulle part en clair : seul le condensat
/// est en configuration (<c>Admin:MotDePasseHache</c>).
/// </summary>
public static class MotDePasseAdmin
{
    private const int Iterations = 120_000;

    /// <summary>Vrai si la valeur correspond au condensat, en temps constant.</summary>
    public static bool Verifier(string? valeur, string? condensat)
    {
        if (string.IsNullOrWhiteSpace(valeur) || string.IsNullOrWhiteSpace(condensat))
        {
            return false;
        }

        var parties = condensat.Split('$');

        if (parties.Length != 4 || !string.Equals(parties[0], "pbkdf2", StringComparison.Ordinal))
        {
            return false;
        }

        if (!int.TryParse(parties[1], out var iterations) || iterations < 1000)
        {
            return false;
        }

        try
        {
            var sel = Convert.FromBase64String(parties[2]);
            var attendu = Convert.FromBase64String(parties[3]);
            var obtenu = Rfc2898DeriveBytes.Pbkdf2(valeur, sel, iterations, HashAlgorithmName.SHA256, attendu.Length);

            return CryptographicOperations.FixedTimeEquals(obtenu, attendu);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>Produit un condensat (outil de mise en service : ne sert pas au site).</summary>
    public static string Hacher(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);

        var sel = RandomNumberGenerator.GetBytes(16);
        var empreinte = Rfc2898DeriveBytes.Pbkdf2(valeur, sel, Iterations, HashAlgorithmName.SHA256, 32);

        return $"pbkdf2${Iterations}${Convert.ToBase64String(sel)}${Convert.ToBase64String(empreinte)}";
    }
}
