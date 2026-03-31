public class Projet
{
    private string libelle;
    private double note;

    // Initialisation
    public void Init(string p_libelle, double p_note)
    {
        libelle = p_libelle;
        note = p_note;
    }

    // 1. GetLibelle
    public string GetLibelle()
    {
        return libelle;
    }

    public double GetNote()
    {
        return note;
    }
}