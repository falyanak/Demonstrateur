# Configuration du dépôt Demonstrateur (spécification du harnais central §4). Type Projet depuis le lot P0 (Documents
# au lot P0a) ; solution ExpressionBesoin (DEB-D1). Données seulement, lues par Import-PowerShellDataFile.
# Documents de session : prompt de reprise et plan de la V6 ; plans V1 à V5 figés, lus dans l'archive (DEB-Q260, DEB-Q325, DEB-Q369, DEB-Q420).
# Livraison (W2, DEB-Q264) : Livrer-Executable du harnais v1.10.0 vers l'IIS local (cible IisJonction, spécification
# §4.7, §6.11) ; IIS préparé une fois par l'administrateur local distinct (DEB-Q266), hors dépôt.
# Tickets (HY7, DEB-Q441) : plan specifications/tickets.psd1, suivi GitHub public ; clé connue du harnais depuis v1.14.0.
# securite-exceptions.txt (HY4, DEB-Q320) : exceptions de Verifier-Securite, racine de lot.
@{
    Schema         = 1
    Depot          = 'Demonstrateur'
    Type           = 'Projet'
    HarnaisMinimal = '1.14.0'

    Archive = @{
        Nom           = 'Demonstrateur.zip'
        Solution      = 'ExpressionBesoin/ExpressionBesoin.slnx'
        ProjetsExclus = @()
        Exclusions    = @('**/ClientApp/node_modules/**')
    }

    Masquage = @{
        Fichiers      = @('**/appsettings*.json')
        Masque        = '***'
        Chemins       = @()
        NomsSensibles = @('*password*', '*secret*', '*token*', '*apikey*', '*connectionstring*', '*credential*', '*privatekey*')
        ClesSecretes  = @('password', 'pwd', 'accountkey', 'sharedaccesskey')
    }

    Lot = @{
        Racines        = @('ExpressionBesoin', 'docs', 'specifications', 'harnais.config.psd1', '.gitignore', '.gitattributes', 'README.md', 'global.json', 'securite-exceptions.txt')
        ProjetsTests   = @('ExpressionBesoin/tests/ExpressionBesoin.Domain.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Application.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Infrastructure.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Web.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Architecture.Tests')
        TestsUnitaires = @('ExpressionBesoin/tests/ExpressionBesoin.Domain.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Application.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Infrastructure.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Web.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Architecture.Tests')
    }

    Couverture = @{
        Solution            = 'ExpressionBesoin/ExpressionBesoin.slnx'
        ProjetsTests        = @('ExpressionBesoin/tests/ExpressionBesoin.Domain.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Application.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Infrastructure.Tests', 'ExpressionBesoin/tests/ExpressionBesoin.Web.Tests')
        AssembliesAttendues = @('ExpressionBesoin.Domain', 'ExpressionBesoin.Application', 'ExpressionBesoin.Infrastructure', 'ExpressionBesoin.Web')
        Instrumentees       = '.*ExpressionBesoin\.(Domain|Application|Infrastructure|Web)\.dll$'
        Exclusions          = @('Program', 'AspNetCoreGeneratedDocument.*')
        Base                = 'ExpressionBesoin/coverage-baseline.json'
        Dette               = 'ExpressionBesoin/coverage-dette.txt'
        Rapport             = 'ExpressionBesoin/coverage-report'
    }

    Livraison = @{
        Projet     = 'ExpressionBesoin/src/ExpressionBesoin.Web/ExpressionBesoin.Web.csproj'
        Profil     = 'IIS-win-x64'
        Cible      = 'IisJonction'
        Racine     = 'C:\inetpub\Demonstrateur'
        UrlSante   = 'https://localhost/Demonstrateur/api/sante'
        DelaiSante = 60
        Conserver  = 3
    }

    Tickets = @{
        Plan        = 'specifications/tickets.psd1'
        Fournisseur = 'GitHub'
    }

    Session = @{
        Documents        = @('docs/prompt-reprise-Demonstrateur.md', 'specifications/plan-v6.md')
        DocumentsHarnais = @('regles/regles-de-travail.md', 'regles/harnais-modele-generique.md', 'regles/gabarit-frontend-vite-aspnet.md')
        AvecHarnais      = $false
        Verifications    = @('Etat-Depot', 'Compter-Tests')
        Sortie           = 'C:\Dev\Sessions'
    }
}
