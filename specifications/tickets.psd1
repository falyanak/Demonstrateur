# Plan des tickets de Demonstrateur (lot HY7, DEB-Q441 ; spécification du harnais central §6.13). Fournisseur GitHub : le
# dépôt est PUBLIC, tout ce qui est écrit ici et dans le ticket créé l'est aussi (ni nom de serveur, ni login, ni secret).
# Le suivi fait foi ; le harnais ne ferme ni ne modifie jamais un ticket distant. Identifiants DEB-T..., jamais réutilisés.
# Les chantiers de la V6 restent suivis par specifications/plan-v6.md. Lu par Lister-Tickets, Inventorier-Tickets, Creer-Tickets.
@{
    Schema  = 1
    Tickets = @(
        @{ Id = 'DEB-T001'; Chantier = 'HY'; Priorite = 'P3'; Lot = 'HY8'; Titre = 'Tests Web : ne plus écrire au journal Application de Windows'
           Description = 'DEB-HY3. Sous Windows, l''hôte de test (UsineWeb) garde le fournisseur de journalisation EventLog : les erreurs voulues des tests Web arrivent dans le journal Application du poste (5 entrées relevées pour un passage) et peuvent passer pour des pannes du site. Correction envisagée : retirer ce fournisseur dans UsineWeb seulement ; la journalisation de l''application ne change pas.'
           Criteres = @('un passage des tests Web n''ajoute aucune entrée au journal Application du poste (témoin : le même passage avant le lot en ajoute)',
               'journalisation de l''application inchangée : aucun fichier de src modifié',
               'tests verts, couverture conforme')
           Estimation = @{ Lots = 1; Sessions = 1 } }
    )
}
