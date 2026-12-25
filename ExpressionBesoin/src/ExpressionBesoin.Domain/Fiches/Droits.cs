namespace ExpressionBesoin.Domain.Fiches;

/// <summary>
/// Personne qui agit, connue par son seul login Windows (lot AC2) ; type propre, pour qu'un login ne se confonde pas à
/// l'appel avec une autre chaîne. Sans rapport avec l'agent fictif choisi dans l'en-tête, qui n'autorise rien.
/// </summary>
public readonly record struct Personne(string? Login)
{
    /// <summary>Personne d'une identité authentifiée : son nom, lu comme celui du créateur (<see cref="Fiche.LoginCreateur"/>).</summary>
    public static Personne De(string? nom) => new(Fiche.LoginCreateur(nom));
}

/// <summary>
/// Droits sur une fiche (lot AC2, DEB-Q435, qui révise DEB-Q425), fonctions PURES : toute personne authentifiée la lit ;
/// seul son créateur la modifie, la dialogue, la soumet, en simule la décision et la reprend. Une fiche sans login
/// (antérieure au chantier Y) n'a pas de créateur connu : toute personne authentifiée la modifie, sans en devenir
/// propriétaire. L'identité elle-même est exigée en amont (lot AC1).
/// </summary>
public static class Droits
{
    public const string CodeAutreAuteur = "fiche.autreAuteur";

    /// <summary>Refus : 403, rien n'est écrit ni demandé à l'IA. Il ne nomme personne : la consultation donne le créateur.</summary>
    public static readonly Refus AutreAuteur = new(
        CodeAutreAuteur,
        "Cette fiche a été créée par une autre personne : elle est en lecture seule.");

    /// <summary>Casse ignorée : Windows tient <c>DOMAINE\Nom</c> et <c>domaine\nom</c> pour le même compte.</summary>
    public static bool PeutModifier(FicheBesoin fiche, Personne personne) =>
        fiche.EnTete.CreePar is not { } createur || string.Equals(createur, personne.Login, StringComparison.OrdinalIgnoreCase);

    /// <summary>La fiche, si <paramref name="personne"/> peut la modifier ; sinon <see cref="AutreAuteur"/>.</summary>
    public static Resultat<FicheBesoin> Exiger(FicheBesoin fiche, Personne personne) =>
        PeutModifier(fiche, personne) ? Resultat.Succes(fiche) : AutreAuteur;
}
