using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ExpressionBesoin.Domain.Fiches;

namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Requête du classement de la demande (lot T3, DEB-Q207 ; nature, lot U3, DEB-Q280, DEB-Q288), fonctions pures : la
/// forme MESURÉE par la sonde de classement de U1 (<c>New-CorpsClassementU</c> de <c>Sonde-U.psm1</c>, hors dépôt).
/// Consignes en message système (texte embarqué <c>specifications/triage/consignes-U-classement.txt</c>, mot pour mot),
/// demande en message de l'agent ; réponse contrainte par un schéma strict : catégorie parmi les sept codes et « aucune »,
/// périmètre parmi « oui », « non », « incertain », nature parmi « incident », « demande », justification. Réponse relue
/// par <see cref="Triage.Lire"/>.
/// </summary>
public static class PromptTriage
{
    /// <summary>Nom du schéma (<c>response_format.json_schema.name</c>), celui de la sonde.</summary>
    public const string NomSchema = "triage_demande";

    /// <summary>Catégorie rendue pour une demande hors périmètre (consignes, « aucune : seulement si le périmètre est non »).</summary>
    public const string Aucune = "aucune";

    /// <summary>Issues du périmètre, dans l'ordre de la sonde.</summary>
    public static readonly string[] Perimetres = ["oui", "non", "incertain"];

    /// <summary>Natures de la demande (DEB-Q280), dans l'ordre des consignes de U1.</summary>
    public static readonly string[] Natures = ["incident", "demande"];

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
            ecrivain.WriteStringValue("nature");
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
            ecrivain.WriteStartObject("nature");
            ecrivain.WriteString("type", "string");
            ecrivain.WriteStartArray("enum");
            foreach (var nature in Natures)
            {
                ecrivain.WriteStringValue(nature);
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
