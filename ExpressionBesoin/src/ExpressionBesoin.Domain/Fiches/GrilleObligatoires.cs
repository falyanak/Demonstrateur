using System.Text.Json;

namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Grille catégorie × rubriques obligatoires (DEB-Q194), en DONNÉES : lue et contrôlée par <see cref="Lire"/> depuis le
/// fichier versionné <c>specifications/triage/grille-T1.json</c> (embarqué au lot T3), passée en paramètre aux
/// fonctions du Domaine. Elle ne fait que RETIRER des rubriques obligatoires (DEB-Q206) : chaque liste ne compte que des
/// rubriques obligatoires du catalogue et contient le résumé. Mode dégradé (DEB-Q199) : sans classement net, ou avec
/// <see cref="Aucune"/>, les dix rubriques obligatoires du catalogue. Immuable.
/// </summary>
public sealed class GrilleObligatoires
{
    /// <summary>Par catégorie (ordinal), un booléen par rubrique (ordinal) ; tableau vide : catégorie hors grille.</summary>
    private readonly bool[][] _obligatoires;

    private GrilleObligatoires(bool[][] obligatoires) => _obligatoires = obligatoires;

    /// <summary>Grille sans aucune catégorie : toujours le mode dégradé (comportement d'avant T, DEB-Q201).</summary>
    public static GrilleObligatoires Aucune { get; } =
        new(Enumerable.Repeat(Array.Empty<bool>(), Categories.Toutes.Length).ToArray());

    /// <summary>
    /// Rubrique obligatoire pour une fiche de ce <paramref name="classement"/> : selon la grille pour un classement net
    /// d'une catégorie de la grille, sinon selon le catalogue (DEB-Q199, DEB-Q202).
    /// </summary>
    public bool EstObligatoire(Classement? classement, Rubrique rubrique)
    {
        var table = classement is { Nette: true } ? _obligatoires[(int)classement.Categorie] : Array.Empty<bool>();
        return table.Length == 0 ? Catalogue.Definition(rubrique).Obligatoire : table[(int)rubrique];
    }

    /// <summary>
    /// Lecture et contrôle (DEB-Q194, DEB-Q206) de <c>{ "categories": { code: [codes de rubrique] } }</c> (les autres clés,
    /// dont « description », sont ignorées) : exactement les sept catégories, une fois chacune ; dans chaque liste, des
    /// codes de rubrique connus, sans doublon, tous obligatoires au catalogue, résumé compris ; codes à la casse ignorée.
    /// Tout écart → refus au message explicite (arrêt au démarrage, lot T3).
    /// </summary>
    public static Resultat<GrilleObligatoires> Lire(string json)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            return new Refus("grille.jsonInvalide", "La grille des rubriques obligatoires n'est pas un JSON valide : " + exception.Message);
        }

        try
        {
            return Interpreter(document.RootElement);
        }
        finally
        {
            document.Dispose();
        }
    }

    private static Resultat<GrilleObligatoires> Interpreter(JsonElement racine)
    {
        if (racine.ValueKind != JsonValueKind.Object
            || !racine.TryGetProperty("categories", out var categories)
            || categories.ValueKind != JsonValueKind.Object)
        {
            return Invalide("la racine doit être un objet dont « categories » est un objet");
        }

        // Éléments nuls tant que la catégorie n'est pas lue ; une grille rendue les a tous (catégories absentes refusées).
        var tables = new bool[Categories.Toutes.Length][];
        foreach (var propriete in categories.EnumerateObject())
        {
            if (!Categories.EssayerTrouver(propriete.Name, out var categorie))
            {
                return Invalide($"catégorie inconnue « {propriete.Name} »");
            }

            if (tables[(int)categorie] is not null)
            {
                return Invalide($"catégorie « {propriete.Name} » en double");
            }

            var (table, erreur) = LireRubriques(propriete.Value);
            if (table is null)
            {
                return Invalide($"catégorie « {propriete.Name} » : {erreur}");
            }

            tables[(int)categorie] = table;
        }

        var absentes = Categories.Toutes.Where(definition => tables[(int)definition.Categorie] is null).Select(definition => definition.Code).ToArray();
        if (absentes.Length > 0)
        {
            return Invalide("catégories absentes : " + string.Join(", ", absentes));
        }

        return Resultat.Succes(new GrilleObligatoires(tables));
    }

    private static (bool[]? Table, string? Erreur) LireRubriques(JsonElement liste)
    {
        if (liste.ValueKind != JsonValueKind.Array)
        {
            return (null, "les rubriques doivent former un tableau");
        }

        var table = new bool[Catalogue.Toutes.Length];
        foreach (var element in liste.EnumerateArray())
        {
            var code = element.ValueKind == JsonValueKind.String ? element.GetString()! : element.GetRawText();
            if (!Catalogue.EssayerTrouver(code, out var rubrique))
            {
                return (null, $"rubrique inconnue « {code} »");
            }

            if (table[(int)rubrique])
            {
                return (null, $"rubrique « {code} » en double");
            }

            if (!Catalogue.Definition(rubrique).Obligatoire)
            {
                return (null, $"rubrique « {code} » facultative au catalogue (la grille ne fait que retirer des rubriques obligatoires)");
            }

            table[(int)rubrique] = true;
        }

        if (!table[(int)Rubrique.Resume])
        {
            return (null, "le résumé (« resume ») manque");
        }

        return (table, null);
    }

    private static Refus Invalide(string detail) =>
        new("grille.invalide", "Grille des rubriques obligatoires invalide : " + detail + ".");
}
