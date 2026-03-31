public class Etudiant
{
    private string nom;
    private string prenom;
    private Projet[] tabProjets = new Projet[20];
    private int nbProjets;

    // 2. Init
    public void Init(string p_nom, string p_prenom)
    {
        nom = p_nom;
        prenom = p_prenom;
        nbProjets = 0;
    }

    public string GetNom()
    {
        return nom;
    }

    public string GetPrenom()
    {
        return prenom;
    }

    public int GetNbProjets()
    {
        return nbProjets;
    }

    // 4. AjouterProjet
    public void AjouterProjet(Projet p_leProjet)
    {
        if (nbProjets < 20)
        {
            tabProjets[nbProjets] = p_leProjet;
            nbProjets++;
        }
        else
        {
            Console.WriteLine("Nombre maximum de projets atteint !");
        }
    }

    // 5. GetMoyenne
    public double GetMoyenne()
    {
        double somme = 0;

        for (int i = 0; i < nbProjets; i++)
        {
            somme += tabProjets[i].GetNote();
        }

        return somme / nbProjets;
    }

    // 6. MeilleurProjet
    public Projet MeilleurProjet()
    {
        Projet meilleur = tabProjets[0];

        for (int i = 1; i < nbProjets; i++)
        {
            if (tabProjets[i].GetNote() > meilleur.GetNote())
            {
                meilleur = tabProjets[i];
            }
        }

        return meilleur;
    }
}