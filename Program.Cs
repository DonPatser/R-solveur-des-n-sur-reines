using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Pour que les accents s'affichent correctement dans le terminal.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("==========================");
        Console.WriteLine("Résolveur du problème des n reines");
        Console.WriteLine("==========================");

        Console.Write("\nEntrez le nombre de reines (N) : ");

        // On demande à l'utilisateur de choisir le nombre de reines.
        // On vérifie également que la valeur entrée est bien un nombre positif.
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1)
        {
            Console.WriteLine("Veuillez entrer un nombre supérieur ou égal à 1.");
            return;
        }

        Console.WriteLine($"\nVous avez choisi un échiquier de {n} x {n}.");

        // ==========================================
        // VARIABLES PROPOSITIONNELLES
        // ==========================================

        // Chaque case de l'échiquier possède sa propre variable.
        // Par exemple, x1,2 représente la case située sur la ligne 1 et la colonne 2.
        // Une variable peut prendre deux valeurs : VRAI (une reine est présente)
        // ou FAUX (la case ne contient pas de reine).

        Console.WriteLine("\nVariables propositionnelles :\n");

        for (int i = 1; i <= n; i++)
        {
            // On parcourt toutes les colonnes de la ligne actuelle.
            for (int j = 1; j <= n; j++)
            {
                Console.Write($"x{i},{j}\t");
            }

            // On passe à la ligne suivante de l'échiquier.
            Console.WriteLine();
        }

        // ==========================================
        // GENERATION DES CONTRAINTES
        // ==========================================

        // On crée une liste qui va contenir toutes les règles
        // que notre échiquier doit respecter.
        // Chaque règle est une clause, c'est-à-dire un tableau de littéraux reliés par des OU.
        // Un littéral positif k veut dire "la variable k est vraie",
        // un littéral négatif -k veut dire "la variable k est fausse".
        // La formule complète est le ET de toutes les clauses : elle est donc déjà en CNF.

        List<int[]> contraintes = new List<int[]>();

        // On récupère les contraintes de chaque partie de l'échiquier.
        List<int[]> contraintesLignes = GenererContraintesLignes(n);
        List<int[]> contraintesColonnes = GenererContraintesColonnes(n);
        List<int[]> contraintesDiagonales = GenererContraintesDiagonales(n);
        List<int[]> contraintesExistence = GenererContraintesExistence(n);

        // On rassemble toutes les contraintes dans une seule liste.
        contraintes.AddRange(contraintesLignes);
        contraintes.AddRange(contraintesColonnes);
        contraintes.AddRange(contraintesDiagonales);
        contraintes.AddRange(contraintesExistence);

        // On affiche le nombre de règles créées pour chaque partie.
        Console.WriteLine("\n==================================");
        Console.WriteLine("RÉCAPITULATIF DES CONTRAINTES");
        Console.WriteLine("==================================");

        Console.WriteLine($"Contraintes de lignes : {contraintesLignes.Count}");
        Console.WriteLine($"Contraintes de colonnes : {contraintesColonnes.Count}");
        Console.WriteLine($"Contraintes de diagonales : {contraintesDiagonales.Count}");
        Console.WriteLine($"Contraintes d'existence : {contraintesExistence.Count}");

        Console.WriteLine($"\nNombre total de contraintes : {contraintes.Count}");

        // ==========================================
        // RECHERCHE D'UNE SOLUTION
        // ==========================================

        Console.WriteLine("\n==================================");
        Console.WriteLine("RECHERCHE D'UNE SOLUTION");

        Console.WriteLine("==================================");

        // On prépare un tableau pour enregistrer l'état de chaque case.
        // La première position n'est pas utilisée, car nos variables commencent à 1.
        int[] affectations = new int[n * n + 1];

        // Au départ, aucune case n'a encore été choisie.
        // -1 signifie que la case n'a pas encore été définie.
        // 0 signifie que la case ne contient pas de reine.
        // 1 signifie que la case contient une reine.

        for (int i = 0; i < affectations.Length; i++)
        {
            affectations[i] = -1;
        }

        // On lance la recherche d'une solution en tenant compte
        // de toutes les contraintes créées précédemment.
        // C'est le solveur SAT qui décide s'il existe une solution ou non,
        // y compris pour N = 2 et N = 3 où il n'y en a aucune.
        bool solution = ResoudreSAT(contraintes, affectations);

        if (solution)
        {
            Console.WriteLine("\nUne solution a été trouvée !");

            // Si une solution existe, on affiche l'échiquier.
            AfficherEchiquier(n, affectations);
        }
        else
        {
            // Le solveur a testé toutes les possibilités et aucune ne respecte les règles.
            // C'est ce qui se passe pour N = 2 et N = 3.
            Console.WriteLine($"\nAucune solution n'existe pour N = {n} (la formule est insatisfaisable).");
        }
    }

    // ==========================================
    // METHODE : NUMERO DE VARIABLE
    // ==========================================

    static int NumeroVariable(int i, int j, int n)
    {
        // Chaque case reçoit un numéro unique.
        // Cela permet de retrouver facilement une case dans notre tableau.
        //
        // Exemple avec un échiquier de 4x4 :
        // x1,1 = 1
        // x1,2 = 2
        // x2,1 = 5
        // x2,2 = 6

        return (i - 1) * n + j;
    }

    // ==========================================
    // METHODE : CONTRAINTES DES LIGNES
    // ==========================================

    static List<int[]> GenererContraintesLignes(int n)
    {
        // Contrainte de ligne : au plus une reine par ligne.
        //
        // Formule en logique propositionnelle :
        // pour chaque ligne i et chaque paire de colonnes j < k :
        //     x(i,j) → ¬x(i,k)
        //
        // Conversion en CNF : on élimine l'implication (a → b ≡ ¬a ∨ b), ce qui donne :
        //     ¬x(i,j) ∨ ¬x(i,k)
        // C'est une clause : { -variable1, -variable2 }

        // Cette liste va contenir toutes les règles concernant les lignes.
        List<int[]> contraintes = new List<int[]>();

        // On parcourt chaque ligne de l'échiquier.
        for (int i = 1; i <= n; i++)
        {
            // On choisit une première colonne.
            for (int j = 1; j <= n; j++)
            {
                // On choisit une deuxième colonne sur la même ligne.
                // On commence à j + 1 pour ne pas comparer deux fois les mêmes cases.
                for (int k = j + 1; k <= n; k++)
                {
                    int variable1 = NumeroVariable(i, j, n);
                    int variable2 = NumeroVariable(i, k, n);

                    // On met les deux variables en négatif.
                    // Cela signifie que les deux cases ne peuvent pas
                    // contenir une reine en même temps.
                    int[] clause = { -variable1, -variable2 };

                    // On ajoute cette règle à notre liste.
                    contraintes.Add(clause);
                }
            }
        }

        return contraintes;
    }

    // ==========================================
    // METHODE : CONTRAINTES DES COLONNES
    // ==========================================

    static List<int[]> GenererContraintesColonnes(int n)
    {
        // Contrainte de colonne : au plus une reine par colonne.
        //
        // Formule en logique propositionnelle :
        // pour chaque colonne j et chaque paire de lignes i < k :
        //     x(i,j) → ¬x(k,j)
        //
        // Conversion en CNF (élimination de l'implication) :
        //     ¬x(i,j) ∨ ¬x(k,j)

        // Cette liste va contenir toutes les règles concernant les colonnes.
        List<int[]> contraintes = new List<int[]>();

        // On parcourt chaque colonne de l'échiquier.
        for (int j = 1; j <= n; j++)
        {
            // On choisit une première ligne.
            for (int i = 1; i <= n; i++)
            {
                // On choisit une deuxième ligne dans la même colonne.
                // On commence à i + 1 pour éviter les doublons.
                for (int k = i + 1; k <= n; k++)
                {
                    int variable1 = NumeroVariable(i, j, n);
                    int variable2 = NumeroVariable(k, j, n);

                    // On interdit de placer deux reines dans la même colonne.
                    int[] clause = { -variable1, -variable2 };

                    contraintes.Add(clause);
                }
            }
        }

        return contraintes;
    }

    // ==========================================
    // METHODE : CONTRAINTES DES DIAGONALES
    // ==========================================

    static List<int[]> GenererContraintesDiagonales(int n)
    {
        // Contrainte de diagonales : au plus une reine par diagonale
        // (ascendante et descendante).
        //
        // Deux cases (i,j) et (k,l) sont sur une même diagonale si |i-k| = |j-l|.
        //
        // Formule en logique propositionnelle :
        // pour chaque paire de cases distinctes sur une même diagonale :
        //     x(i,j) → ¬x(k,l)
        //
        // Conversion en CNF (élimination de l'implication), ce qui revient aussi
        // à la loi de De Morgan ¬(a ∧ b) ≡ ¬a ∨ ¬b :
        //     ¬x(i,j) ∨ ¬x(k,l)

        // Cette liste va contenir les règles qui empêchent
        // deux reines de se retrouver sur une même diagonale.
        List<int[]> contraintes = new List<int[]>();

        // On parcourt toutes les cases de l'échiquier.
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                // On compare la case actuelle avec les cases des lignes suivantes.
                for (int k = i + 1; k <= n; k++)
                {
                    for (int l = 1; l <= n; l++)
                    {
                        // Deux cases sont sur une même diagonale
                        // lorsque la différence entre leurs lignes
                        // est égale à la différence entre leurs colonnes.
                        if (Math.Abs(i - k) == Math.Abs(j - l))
                        {
                            int variable1 = NumeroVariable(i, j, n);
                            int variable2 = NumeroVariable(k, l, n);

                            // Si deux cases sont sur une même diagonale,
                            // elles ne peuvent pas contenir une reine en même temps.
                            int[] clause = { -variable1, -variable2 };

                            contraintes.Add(clause);
                        }
                    }
                }
            }
        }

        return contraintes;
    }

    // ==========================================
    // METHODE : CONTRAINTE D'EXISTENCE
    // ==========================================

    static List<int[]> GenererContraintesExistence(int n)
    {
        // Contrainte d'existence : au moins une reine par ligne.
        //
        // Formule en logique propositionnelle :
        // pour chaque ligne i :
        //     x(i,1) ∨ x(i,2) ∨ ... ∨ x(i,n)
        //
        // C'est déjà une clause (un OU de littéraux), il n'y a rien à convertir.
        // Avec "au plus une reine par ligne", on obtient exactement une reine
        // par ligne, donc exactement n reines sur l'échiquier.

        // Cette liste va contenir les règles qui obligent
        // le programme à placer au moins une reine sur chaque ligne.
        List<int[]> contraintes = new List<int[]>();

        for (int i = 1; i <= n; i++)
        {
            // On crée une clause qui va contenir toutes les cases de la ligne.
            int[] clause = new int[n];

            for (int j = 1; j <= n; j++)
            {
                // On ajoute le numéro de chaque case dans la clause.
                clause[j - 1] = NumeroVariable(i, j, n);
            }

            // La clause oblige à avoir au moins une reine sur cette ligne.
            // Comme une autre règle interdit d'en avoir deux sur la même ligne,
            // on aura finalement exactement une reine par ligne.
            contraintes.Add(clause);
        }

        return contraintes;
    }

    // ==========================================
    // METHODE : SOLVEUR SAT (DPLL)
    // ==========================================

    static bool ResoudreSAT(List<int[]> contraintes, int[] affectations)
    {
        // Avant de faire un nouveau choix, on regarde si certaines règles
        // nous permettent déjà de savoir quelle valeur donner à une case.
        // Cela évite de devoir tester toutes les possibilités inutilement.
        if (!PropagerUnites(contraintes, affectations))
        {
            return false;
        }

        int variable = -1;

        // On cherche une case qui n'a pas encore été définie.
        for (int i = 1; i < affectations.Length; i++)
        {
            if (affectations[i] == -1)
            {
                variable = i;
                break;
            }
        }

        // Si toutes les cases ont reçu une valeur sans contredire les règles,
        // cela signifie que nous avons trouvé une solution.
        if (variable == -1)
        {
            return true;
        }

        // Première possibilité : on décide de placer une reine dans cette case.
        // On fait une copie pour ne pas perdre les choix précédents.
        int[] copieVraie = (int[])affectations.Clone();

        copieVraie[variable] = 1;

        // On vérifie si ce choix permet de trouver une solution.
        if (ResoudreSAT(contraintes, copieVraie))
        {
            Array.Copy(copieVraie, affectations, affectations.Length);
            return true;
        }

        // Si la première possibilité ne fonctionne pas,
        // on essaie de laisser cette case vide.
        int[] copieFausse = (int[])affectations.Clone();

        copieFausse[variable] = 0;

        if (ResoudreSAT(contraintes, copieFausse))
        {
            Array.Copy(copieFausse, affectations, affectations.Length);
            return true;
        }

        // Si aucune des deux possibilités ne fonctionne,
        // on revient en arrière pour essayer un autre choix.
        return false;
    }

    // ==========================================
    // METHODE : PROPAGATION DES CONTRAINTES
    // ==========================================

    static bool PropagerUnites(List<int[]> contraintes, int[] affectations)
    {
        // On répète les vérifications tant qu'un nouveau choix est effectué.
        bool changement;

        do
        {
            changement = false;

            // On vérifie toutes les règles une par une.
            foreach (int[] clause in contraintes)
            {
                bool satisfaite = false;
                int nonAffectes = 0;
                int dernierLitteral = 0;

                foreach (int litteral in clause)
                {
                    int variable = Math.Abs(litteral);
                    int valeur = affectations[variable];

                    // On vérifie si la règle est déjà respectée.
                    if ((litteral > 0 && valeur == 1) ||
                        (litteral < 0 && valeur == 0))
                    {
                        satisfaite = true;
                        break;
                    }

                    // On compte les cases qui n'ont pas encore été choisies.
                    if (valeur == -1)
                    {
                        nonAffectes++;
                        dernierLitteral = litteral;
                    }
                }

                // Si la règle est déjà respectée, on passe à la suivante.
                if (satisfaite)
                {
                    continue;
                }

                // Si aucune case ne permet de respecter cette règle,
                // le choix effectué précédemment n'est pas correct.
                if (nonAffectes == 0)
                {
                    return false;
                }

                // S'il ne reste qu'une seule possibilité,
                // on est obligé de lui donner la valeur qui respecte la règle.
                if (nonAffectes == 1)
                {
                    int variable = Math.Abs(dernierLitteral);

                    affectations[variable] = dernierLitteral > 0 ? 1 : 0;

                    changement = true;
                }
            }

        } while (changement);

        return true;
    }

    // ==========================================
    // METHODE : AFFICHAGE DE L'ECHIQUIER
    // ==========================================

    static void AfficherEchiquier(int n, int[] affectations)
    {
        Console.WriteLine("\nÉchiquier :\n");

        // On parcourt chaque ligne et chaque colonne pour afficher le résultat.
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                int variable = NumeroVariable(i, j, n);

                // Si la valeur de la case est 1, on affiche une reine.
                if (affectations[variable] == 1)
                {
                    Console.Write(" Q ");
                }
                else
                {
                    // Sinon, on affiche une case vide.
                    Console.Write(" . ");
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine("\nQ = Reine");
        Console.WriteLine(". = Case vide");
    }
}