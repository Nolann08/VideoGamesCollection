namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameTitles = { "World of Warcraft", "Skyrim", "The Witcher 3 Wild hunt", "Escape the backrooms", "Medieval Dynasty" };
        int[] minutesPlayed = { 5400, 3200, 1800, 450, 920 };

        for (int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine(gameTitles[i] + " : " + minutesPlayed[i] + " minutes");
        }
    }
}