using System.Text;
using ExpressionBesoin.Infrastructure.IA;

namespace ExpressionBesoin.Infrastructure.Tests.IA;

/// <summary>Corps décrit sans être cité (lot JL1, DEB-Q430) : tables de vérité ; tailles et empreintes d'une réplique Python.</summary>
public sealed class ResumeCorpsTests
{
    private static byte[] Octets(string texte) => Encoding.UTF8.GetBytes(texte);

    [Theory]
    [InlineData("", "corps de 0 caractère(s)")]
    [InlineData("Marie Dupont, bureau 12", "corps de 23 caractère(s)")]
    [InlineData("[1]", "corps de 3 caractère(s)")]
    [InlineData("{\"detail\":\"Marie\"}", "corps de 18 caractère(s)")]
    [InlineData("{\"error\":{\"message\":\"Marie\",\"type\":\"invalid_request_error\",\"code\":\"context.length-1\"}}", "corps de 86 caractère(s), type « invalid_request_error », code « context.length-1 »")]
    [InlineData("{\"type\":\"BadRequestError\",\"code\":400}", "corps de 37 caractère(s), type « BadRequestError », code « 400 »")]
    [InlineData("{\"error\":\"Marie\",\"code\":12}", "corps de 27 caractère(s), code « 12 »")]
    [InlineData("{\"type\":\"Marie Dupont\",\"code\":null}", "corps de 35 caractère(s)")]
    [InlineData("{\"type\":{\"a\":\"Marie\"},\"code\":[\"Marie\"]}", "corps de 39 caractère(s)")]
    [InlineData("{\"type\":\"\\ud800\"}", "corps de 17 caractère(s)")]
    public void Erreur_taille_type_et_code_seulement(string corps, string attendu) => Assert.Equal(attendu, ResumeCorps.Erreur(corps));

    [Theory]
    [InlineData("a", 1, true)]
    [InlineData("a", 64, true)]
    [InlineData("a", 65, false)]
    [InlineData("a", 0, false)]
    [InlineData("Z9_.-", 1, true)]
    [InlineData("a b", 1, false)]
    [InlineData("é", 1, false)]
    [InlineData("a@b", 1, false)]
    public void Identifiant_court_et_ascii(string motif, int fois, bool attendu) =>
        Assert.Equal(attendu, ResumeCorps.EstIdentifiant(string.Concat(Enumerable.Repeat(motif, fois))));

    [Theory]
    [InlineData("{\"messages\":[{\"content\":\"Marie\"},{}]}", "37 octet(s), 2 message(s), empreinte 7E951F3E68A7")]
    [InlineData("{\"messages\":[]}", "15 octet(s), 0 message(s), empreinte 5E4CE7B36BA3")]
    [InlineData("{\"messages\":\"Marie\"}", "20 octet(s), empreinte 28E2D5D8CF6C")]
    [InlineData("{}", "2 octet(s), empreinte 44136FA355B3")]
    [InlineData("Marie", "5 octet(s), empreinte BA64EB8B058B")]
    public void Requete_taille_messages_empreinte(string corps, string attendu) => Assert.Equal(attendu, ResumeCorps.Requete(Octets(corps)));

    [Theory]
    [InlineData("{\"choices\":[{\"finish_reason\":\"length\"}]}", "40 octet(s), finish_reason « length »")]
    [InlineData("{\"choices\":[{\"finish_reason\":null}]}", "36 octet(s)")]
    [InlineData("{\"choices\":[{}]}", "16 octet(s)")]
    [InlineData("{\"choices\":[]}", "14 octet(s)")]
    [InlineData("{}", "2 octet(s)")]
    [InlineData("Marie", "5 octet(s)")]
    public void Reponse_taille_et_fin(string corps, string attendu) => Assert.Equal(attendu, ResumeCorps.Reponse(Octets(corps)));
}
