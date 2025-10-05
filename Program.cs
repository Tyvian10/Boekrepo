using System;

// ===== ENUM (en premier) =====
public enum Verschijningsperiode
{
    Dagelijks,
    Wekelijks,
    Maandelijks
}

// ===== CLASSE BOEK =====
public class Boek
{
    private string isbn;
    private string naam;
    private string uitgever;
    private decimal prijs;

    public Boek()
    {
        isbn = "";
        naam = "";
        uitgever = "";
        prijs = 0;
    }

    public string Isbn
    {
        get { return isbn; }
        set { isbn = value; }
    }

    public decimal Prijs
    {
        get { return prijs; }
        set
        {
            if (value < 5)
                prijs = 5;
            else if (value > 50)
                prijs = 50;
            else
                prijs = value;
        }
    }

    public string Naam
    {
        get { return naam; }
        set { naam = value; }
    }

    public string Uitgever
    {
        get { return uitgever; }
        set { uitgever = value; }
    }

    public override string ToString()
    {
        return "ISBN: " + isbn + ", Naam: " + naam + ", Uitgever: " + uitgever + ", Prijs: €" + prijs;
    }

    public virtual void Lees()
    {
        Console.Write("Geef ISBN: ");
        isbn = Console.ReadLine();
        Console.Write("Geef naam: ");
        naam = Console.ReadLine();
        Console.Write("Geef uitgever: ");
        uitgever = Console.ReadLine();
        Console.Write("Geef prijs: ");
        prijs = decimal.Parse(Console.ReadLine());
    }
}  // FIN de la classe Boek

// ===== CLASSE TIJDSCHRIFT =====
public class Tijdschrift : Boek
{
    private Verschijningsperiode periode;

    public Verschijningsperiode Periode
    {
        get { return periode; }
        set { periode = value; }
    }

    public Tijdschrift() : base()
    {
        periode = Verschijningsperiode.Maandelijks;
    }

    public override string ToString()
    {
        return base.ToString() + ", Periode: " + periode;
    }

    public override void Lees()
    {
        base.Lees();
        Console.WriteLine("Kies periode: 1=Dagelijks, 2=Wekelijks, 3=Maandelijks");
        Console.Write("Uw keuze: ");
        int keuze = int.Parse(Console.ReadLine());
        periode = (Verschijningsperiode)(keuze - 1);
    }
}  // FIN de la classe Tijdschrift

// ===== CLASSE BESTELLING =====
public class Bestelling<T> where T : Boek
{
    private static int volgendeId = 1;
    private int id;
    private T item;
    private DateTime datum;
    private int aantal;

    public int Id
    {
        get { return id; }
    }

    public T Item
    {
        get { return item; }
        set { item = value; }
    }

    public DateTime Datum
    {
        get { return datum; }
        set { datum = value; }
    }

    public int Aantal
    {
        get { return aantal; }
        set { aantal = value; }
    }

    public event EventHandler BestellingGeplaatst;

    public Bestelling(T item, int aantal)
    {
        this.id = volgendeId;
        volgendeId++;
        this.item = item;
        this.aantal = aantal;
        this.datum = DateTime.Now;
    }

    public Tuple<string, int, decimal> Bestel()
    {
        decimal totaalPrijs = item.Prijs * aantal;

        if (BestellingGeplaatst != null)
        {
            BestellingGeplaatst(this, EventArgs.Empty);
        }

        return Tuple.Create(item.Isbn, aantal, totaalPrijs);
    }

    public override string ToString()
    {
        return "Bestelling #" + id + " - " + item.Naam + " x" + aantal + " - €" + (item.Prijs * aantal);
    }
}  // FIN de la classe Bestelling

// ===== PROGRAMME PRINCIPAL =====
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== BOEKWINKEL BESTELLINGSSYSTEEM ===\n");

        // Créer 2 livres
        Boek boek1 = new Boek();
        boek1.Isbn = "978-1234567890";
        boek1.Naam = "C# Programmeren";
        boek1.Uitgever = "TechBooks";
        boek1.Prijs = 35.50m;

        Boek boek2 = new Boek();
        boek2.Isbn = "978-9876543210";
        boek2.Naam = "Design Patterns";
        boek2.Uitgever = "CodePress";
        boek2.Prijs = 42.00m;

        // Créer 2 magazines
        Tijdschrift mag1 = new Tijdschrift();
        mag1.Isbn = "ISSN-1234";
        mag1.Naam = "Tech Magazine";
        mag1.Uitgever = "MediaGroup";
        mag1.Prijs = 8.95m;
        mag1.Periode = Verschijningsperiode.Maandelijks;

        Tijdschrift mag2 = new Tijdschrift();
        mag2.Isbn = "ISSN-5678";
        mag2.Naam = "Daily News";
        mag2.Uitgever = "NewsPress";
        mag2.Prijs = 3.50m;
        mag2.Periode = Verschijningsperiode.Dagelijks;

        // Afficher les produits
        Console.WriteLine("--- BOEKEN ---");
        Console.WriteLine(boek1);
        Console.WriteLine(boek2);
        Console.WriteLine("\n--- TIJDSCHRIFTEN ---");
        Console.WriteLine(mag1);
        Console.WriteLine(mag2);
        Console.WriteLine();

        // Créer des commandes
        Bestelling<Boek> bestelling1 = new Bestelling<Boek>(boek1, 3);
        Bestelling<Tijdschrift> bestelling2 = new Bestelling<Tijdschrift>(mag1, 12);

        // S'abonner aux événements
        bestelling1.BestellingGeplaatst += BestellingConfirmatie;
        bestelling2.BestellingGeplaatst += BestellingConfirmatie;

        // Passer les commandes
        Console.WriteLine("--- BESTELLINGEN ---\n");

        var result1 = bestelling1.Bestel();
        Console.WriteLine("Tuple: ISBN=" + result1.Item1 + ", Aantal=" + result1.Item2 + ", Totaal=€" + result1.Item3);
        Console.WriteLine();

        var result2 = bestelling2.Bestel();
        Console.WriteLine("Tuple: ISBN=" + result2.Item1 + ", Aantal=" + result2.Item2 + ", Totaal=€" + result2.Item3);
        Console.WriteLine();

        // Test validation prix
        Console.WriteLine("--- TEST PRIJS VALIDATIE ---");
        Boek testBoek = new Boek();
        testBoek.Prijs = 3;
        Console.WriteLine("Prijs 3€ → Resultaat: €" + testBoek.Prijs);
        testBoek.Prijs = 60;
        Console.WriteLine("Prijs 60€ → Resultaat: €" + testBoek.Prijs);

        Console.WriteLine("\nDruk op een toets...");
        Console.ReadKey();
        // Permettre à l'utilisateur d'ajouter un livre
        Console.WriteLine("\n--- NIEUW BOEK TOEVOEGEN ---");
        Boek nieuwBoek = new Boek();
        nieuwBoek.Lees();  // Demande à l'utilisateur de saisir les infos
        Console.WriteLine("\nBoek toegevoegd:");
        Console.WriteLine(nieuwBoek);
    }

    static void BestellingConfirmatie(object sender, EventArgs e)
    {
        Console.WriteLine("✓ BESTELLING BEVESTIGD!");
    }
}