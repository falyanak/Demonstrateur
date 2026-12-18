namespace ExpressionBesoin.Infrastructure.IA;

/// <summary>
/// Panne TYPÉE d'un appel à Albert (DEB-Q327), levée par <see cref="GestionnaireLimiteDebit"/> pour l'assistant, le
/// classifieur et la dictée : son <see cref="Echec"/> choisit le code et le message rendus à l'agent
/// (<see cref="LimiteDebit.Classer(Exception)"/>). Le message, pour le journal, ne cite jamais la clé.
/// </summary>
public sealed class PanneAlbert(EchecAlbert echec, string message, Exception? cause = null) : Exception(message, cause)
{
    public EchecAlbert Echec { get; } = echec;
}
