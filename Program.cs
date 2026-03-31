namespace Devoir_POO;

class Program
{
    static void Main(string[] args)
    {
        Etudiant etu = new Etudiant();
        etu.Init("Martinez", "Jean");

        // 3. Ajout du projet
        Projet p1 = new Projet();
        p1.Init("Gestion des étudiants", 17.5);

        etu.AjouterProjet(p1);

        // Test
        Console.WriteLine("Moyenne : " + etu.GetMoyenne());

        Projet meilleur = etu.MeilleurProjet();
        Console.WriteLine("Meilleur projet : " + meilleur.GetLibelle() +
                          " avec " + meilleur.GetNote());
    }
}