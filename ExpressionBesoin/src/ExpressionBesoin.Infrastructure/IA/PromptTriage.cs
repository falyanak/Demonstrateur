using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Requête du classement de la demande (lot T3, DEB-Q207), fonctions pures : la forme MESURÉE par la sonde de classement
/// de T1 (<c>New-CorpsClassement</c> de <c>Sonde-T.psm1</c>, hors dépôt), reprise telle quelle. Consignes en message
/// système (texte embarqué <c>specifications/triage/consignes-T1.txt</c>, mot pour mot, DEB-Q195), demande en message de
/// l'agent ; réponse contrainte par un schéma strict : catégorie parmi les sept codes et « aucune », périmètre parmi
/// « oui », « non », « incertain », justification. Réponse relue par <see cref="Triage.Lire"/>.
/// </summary>
public static class PromptTriage
{
    /// <summary>Nom du schéma (<c>response_format.json_schema.name</c>), celui de la sonde.</summary>
    public const string NomSchema = "triage_demande";

    /// <summary>Catégorie rendue pour une demande hors périmètre (consignes, « aucune : seulement si le périmètre est non »).</summary>
    public const string Aucune = "aucune";

    /// <summary>Issues du périmètre, dans l'ordre de la sonde.</summary>
    public static readonly string[] Perimetres = ["oui", "non", "incertain"];

    /// <summary>Schéma de la réponse, texte compact, propriétés dans l'ordre de la sonde.</summary>
    public static readonly string SchemaJson = ConstruireSchema();

    /// <summary><see cref="SchemaJson"/> analysé une fois, pour <c>ChatResponseFormat.ForJsonSchema</c>.</summary>
    public static readonly JsonElement Schema = Analyser(SchemaJson);

    private static string ConstruireSchema()
    {
        var tampon = new ArrayBufferWriter<byte>(512);
        using (var ecrivain = new Utf8JsonWriter(tampon, new JsonWriterOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
        {
            ecrivain.WriteStartObject();
            ecrivain.WriteString("type", "object");
            ecrivain.WriteBoolean("additionalProperties", false);
            ecrivain.WriteStartArray("required");
            ecrivain.WriteStringValue("categorie");
            ecrivain.WriteStringValue("perimetre");
            ecrivain.WriteStringValue("justification");
            ecrivain.WriteEndArray();
            ecrivain.WriteStartObject("properties");
            ecrivain.WriteStartObject("categorie");
            ecrivain.WriteString("type", "string");
            ecrivain.WriteStartArray("enum");
            foreach (var definition in Categories.Toutes)
            {
                ecrivain.WriteStringValue(definition.Code);
            }

            ecrivain.WriteStringValue(Aucune);
            ecrivain.WriteEndArray();
            ecrivain.WriteEndObject();
            ecrivain.WriteStartObject("perimetre");
            ecrivain.WriteString("type", "string");
            ecrivain.WriteStartArray("enum");
            foreach (var perimetre in Perimetres)
            {
                ecrivain.WriteStringValue(perimetre);
            }

            ecrivain.WriteEndArray();
            ecrivain.WriteEndObject();
            ecrivain.WriteStartObject("justification");
            ecrivain.WriteString("type", "string");
            ecrivain.WriteEndObject();
            ecrivain.WriteEndObject();
            ecrivain.WriteEndObject();
        }

        return Encoding.UTF8.GetString(tampon.WrittenSpan);
    }

    private static JsonElement Analyser(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
