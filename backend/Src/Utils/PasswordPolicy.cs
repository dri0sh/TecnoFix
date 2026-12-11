using System.Security.Cryptography;

namespace TecnoFix.Src.Utils;

/// <summary>
/// Centraliza las reglas y operaciones para el manejo de contraseñas.
/// </summary>
public static class PasswordPolicy
{
    public const int MinimumLength = 8;

    private const string LETTERS =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private const string DIGITS = "0123456789";

    private const string VALID_CHARACTERS = LETTERS + DIGITS;

    /// <summary>
    /// Comprueba que una contraseña tenga al menos 8 caracteres,
    /// una letra y un número.
    /// </summary>
    public static bool IsValid(string? password)
    {
        return !string.IsNullOrEmpty(password) &&
            password.Length >= MinimumLength &&
            password.Any(char.IsLetter) &&
            password.Any(char.IsDigit);
    }

    /// <summary>
    /// Genera una contraseña aleatoria de 8 caracteres que cumple con la política establecida.
    /// </summary>
    public static string GenerateRandomPassword()
    {
        var characters = new char[MinimumLength];

        characters[0] =
            LETTERS[RandomNumberGenerator.GetInt32(LETTERS.Length)];

        characters[1] =
            DIGITS[RandomNumberGenerator.GetInt32(DIGITS.Length)];

        for (int i = 2; i < characters.Length; i++)
        {
            characters[i] =
                VALID_CHARACTERS[RandomNumberGenerator.GetInt32(VALID_CHARACTERS.Length)];
        }

        for (int i = characters.Length - 1; i > 0; i--)
        {
            int randomIndex = RandomNumberGenerator.GetInt32(i + 1);

            (characters[i], characters[randomIndex]) =
                (characters[randomIndex], characters[i]);
        }

        return new string(characters);
    }
}
