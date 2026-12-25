using System.Text.Json;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Lecture de la réponse de <c>POST /audio/transcriptions</c> au format <c>json</c> (lot S1) : <c>{ "text": … }</c>.
/// Fonction PURE ; tout autre corps rend <c>null</c>, dont l'adaptateur fait une panne (jamais un texte deviné).
/// </summary>
public static class ReponseTranscription
{
    public static string? Lire(string corps)
    {
        try
        {
            using var document = JsonDocument.Parse(corps);
            var racine = document.RootElement;
            return racine.ValueKind == JsonValueKind.Object
                && racine.TryGetProperty("text", out var texte)
                && texte.ValueKind == JsonValueKind.String
                ? texte.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
