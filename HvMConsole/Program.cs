Console.WriteLine("Hello, World!");
AfficherDamier(8);
PopulateBoard();



static void AfficherDamier(int taille)
{
    for (int ligne = 0; ligne < taille; ligne++)
    {
        for (int colonne = 0; colonne < taille; colonne++)
        {
            if ((ligne + colonne) % 2 == 0)
                Console.Write("# ");
            else
                Console.Write("  ");
        }

        Console.WriteLine();
    }
}

static void PopulateBoard()
{

}