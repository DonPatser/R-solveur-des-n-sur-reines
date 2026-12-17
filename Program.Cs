// Importe les outils de base de C#, notamment Console.
using System;
// Importe les collections génériques, comme List<T>.
using System.Collections.Generic;

// Déclare la classe qui contient le programme.
class Program
{
// Main est le point d'entrée : l'exécution commence ici.
    static void Main()
    {
// Configure l'affichage du terminal pour gérer correctement les accents.
        // Pour que les accents s'affichent correctement dans le terminal.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("==========================");
        Console.WriteLine("Résolveur du problème des n reines");
        Console.WriteLine("==========================");

// Affiche la question sans passer à la ligne suivante.
        Console.Write("\nEntrez le nombre de reines (N) : ");

// TryParse tente de convertir la saisie en entier sans planter si elle est invalide.
        // On demande à l'utilisateur de choisir le nombre de reines.
        // On vérifie également que la valeur entrée est bien un nombre positif.
// La condition est vraie si la conversion échoue OU si n est inférieur à 1.
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1)
// ! signifie NON : on entre ici si TryParse n'a pas réussi.
        {
// Affiche un message d'erreur.
            Console.WriteLine("Veuillez entrer un nombre supérieur ou égal à 1.");
// return arrête la méthode Main et donc le programme.
            return;
        }

// Le $ permet d'insérer la valeur de n dans le texte.
        Console.WriteLine($"\nVous avez choisi un échiquier de {n} x {n}.");

        // ==========================================
        // VARIABLES PROPOSITIONNELLES
        // ==========================================

// Chaque case est représentée par une variable logique : reine présente ou absente.
        // Chaque case de l'échiquier possède sa propre variable.
        // Par exemple, x1,2 représente la case située sur la ligne 1 et la colonne 2.
        // Une variable peut prendre deux valeurs : VRAI (une reine est présente)
        // ou FAUX (la case ne contient pas de reine).

// Affiche le titre de la liste des variables.
        Console.WriteLine("\nVariables propositionnelles :\n");

// i parcourt les lignes de 1 à n.
        for (int i = 1; i <= n; i++)
        {
// j parcourt les colonnes de la ligne actuelle.
            // On parcourt toutes les colonnes de la ligne actuelle.
            for (int j = 1; j <= n; j++)
            {
// Affiche le nom de la variable correspondant à la case (i,j).
                Console.Write($"x{i},{j}\t");
            }

// Passe à la ligne suivante de l'échiquier.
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

// Liste globale : chaque int[] est une clause logique.
        List<int[]> contraintes = new List<int[]>();

        // On récupère les contraintes de chaque partie de l'échiquier.
// Construit les règles qui empêchent deux reines sur la même ligne.
        List<int[]> contraintesLignes = GenererContraintesLignes(n);
// Construit les règles qui empêchent deux reines dans la même colonne.
        List<int[]> contraintesColonnes = GenererContraintesColonnes(n);
// Construit les règles qui empêchent deux reines sur une même diagonale.
        List<int[]> contraintesDiagonales = GenererContraintesDiagonales(n);
// Construit les règles qui imposent au moins une reine par ligne.
        List<int[]> contraintesExistence = GenererContraintesExistence(n);

        // On rassemble toutes les contraintes dans une seule liste.
// Ajoute toutes les clauses de lignes à la liste globale.
        contraintes.AddRange(contraintesLignes);
// Ajoute les clauses de colonnes.
        contraintes.AddRange(contraintesColonnes);
// Ajoute les clauses de diagonales.
        contraintes.AddRange(contraintesDiagonales);
// Ajoute les clauses d'existence.
        contraintes.AddRange(contraintesExistence);

        // On affiche le nombre de règles créées pour chaque partie.
        Console.WriteLine("\n==================================");
        Console.WriteLine("RÉCAPITULATIF DES CONTRAINTES");
        Console.WriteLine("==================================");

// Count donne le nombre de clauses créées pour les lignes.
        Console.WriteLine($"Contraintes de lignes : {contraintesLignes.Count}");
        Console.WriteLine($"Contraintes de colonnes : {contraintesColonnes.Count}");
        Console.WriteLine($"Contraintes de diagonales : {contraintesDiagonales.Count}");
        Console.WriteLine($"Contraintes d'existence : {contraintesExistence.Count}");

// Affiche le nombre total de clauses de toutes les catégories.
        Console.WriteLine($"\nNombre total de contraintes : {contraintes.Count}");

        // ==========================================
        // RECHERCHE D'UNE SOLUTION
        // ==========================================

        Console.WriteLine("\n==================================");
        Console.WriteLine("RECHERCHE D'UNE SOLUTION");

        Console.WriteLine("==================================");

        // On prépare un tableau pour enregistrer l'état de chaque case.
        // La première position n'est pas utilisée, car nos variables commencent à 1.
// Tableau des valeurs : -1 = inconnu, 0 = faux, 1 = vrai.
        int[] affectations = new int[n * n + 1];
// n*n variables, plus une case car les numéros commencent à 1.

        // Au départ, aucune case n'a encore été choisie.
        // -1 signifie que la case n'a pas encore été définie.
        // 0 signifie que la case ne contient pas de reine.
        // 1 signifie que la case contient une reine.

// Parcourt toutes les positions du tableau.
        for (int i = 0; i < affectations.Length; i++)
        {
// Au départ, chaque variable est inconnue.
            affectations[i] = -1;
        }

        // On lance la recherche d'une solution en tenant compte
        // de toutes les contraintes créées précédemment.
        // C'est le solveur SAT qui décide s'il existe une solution ou non,
        // y compris pour N = 2 et N = 3 où il n'y en a aucune.
// Lance le solveur SAT pour chercher une affectation qui respecte toutes les clauses.
        bool solution = ResoudreSAT(contraintes, affectations);

// Vérifie si le solveur a trouvé une solution.
        if (solution)
        {
            Console.WriteLine("\nUne solution a été trouvée !");

            // Si une solution existe, on affiche l'échiquier.
// Affiche la solution sous forme d'échiquier.
            AfficherEchiquier(n, affectations);
        }
        else
        {
// Si aucune solution n'est trouvée, la formule est insatisfaisable.
            // Le solveur a testé toutes les possibilités et aucune ne respecte les règles.
            // C'est ce qui se passe pour N = 2 et N = 3.
            Console.WriteLine($"\nAucune solution n'existe pour N = {n} (la formule est insatisfaisable).");
        }
    }

    // ==========================================
    // METHODE : NUMERO DE VARIABLE
    // ==========================================

// Convertit une position (ligne i, colonne j) en numéro de variable.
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

// Calcule un numéro unique pour chaque case de l'échiquier.
        return (i - 1) * n + j;
    }

    // ==========================================
    // METHODE : CONTRAINTES DES LIGNES
    // ==========================================

// Méthode accessible sans créer d'objet Program.
    static List<int[]> GenererContraintesLignes(int n)
// La méthode renvoie une liste de clauses, chaque clause étant un tableau d'entiers.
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

// Liste qui recevra les clauses concernant les lignes.
        // Cette liste va contenir toutes les règles concernant les lignes.
        List<int[]> contraintes = new List<int[]>();

// Parcourt chaque ligne.
        // On parcourt chaque ligne de l'échiquier.
        for (int i = 1; i <= n; i++)
        {
// Choisit une première colonne.
            // On choisit une première colonne.
            for (int j = 1; j <= n; j++)
            {
// Choisit une deuxième colonne sur la même ligne.
                // On choisit une deuxième colonne sur la même ligne.
// j+1 évite de comparer une case avec elle-même ou de refaire la même paire.
                // On commence à j + 1 pour ne pas comparer deux fois les mêmes cases.
                for (int k = j + 1; k <= n; k++)
                {
// Transforme la première case en numéro de variable.
                    int variable1 = NumeroVariable(i, j, n);
// Transforme la deuxième case en numéro de variable.
                    int variable2 = NumeroVariable(i, k, n);

                    // On met les deux variables en négatif.
                    // Cela signifie que les deux cases ne peuvent pas
                    // contenir une reine en même temps.
// Les deux littéraux négatifs interdisent que les deux cases soient vraies ensemble.
                    int[] clause = { -variable1, -variable2 };

                    // On ajoute cette règle à notre liste.
// Ajoute cette clause à la liste.
                    contraintes.Add(clause);
                }
            }
        }

// Renvoie toutes les clauses de lignes.
        return contraintes;
    }

    // ==========================================
    // METHODE : CONTRAINTES DES COLONNES
    // ==========================================

// Méthode qui construit les règles d'exclusion dans les colonnes.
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

// Liste des clauses liées aux colonnes.
        // Cette liste va contenir toutes les règles concernant les colonnes.
        List<int[]> contraintes = new List<int[]>();

// Parcourt chaque colonne.
        // On parcourt chaque colonne de l'échiquier.
        for (int j = 1; j <= n; j++)
        {
// Choisit une première ligne.
            // On choisit une première ligne.
            for (int i = 1; i <= n; i++)
            {
// Choisit une deuxième ligne dans la même colonne.
                // On choisit une deuxième ligne dans la même colonne.
// i+1 évite les doublons.
                // On commence à i + 1 pour éviter les doublons.
                for (int k = i + 1; k <= n; k++)
                {
// Numéro de la première case comparée.
                    int variable1 = NumeroVariable(i, j, n);
// Numéro de la deuxième case comparée.
                    int variable2 = NumeroVariable(k, j, n);

                    // On interdit de placer deux reines dans la même colonne.
                    int[] clause = { -variable1, -variable2 };
// Interdit que les deux cases contiennent une reine en même temps.

                    contraintes.Add(clause);
                }
            }
        }

// Renvoie les contraintes de colonnes.
        return contraintes;
    }

    // ==========================================
    // METHODE : CONTRAINTES DES DIAGONALES
    // ==========================================

// Construit les contraintes qui empêchent deux reines de se menacer en diagonale.
    static List<int[]> GenererContraintesDiagonales(int n)
    {
        // Contrainte de diagonales : au plus une reine par diagonale
        // (ascendante et descendante).
        //
// Même diagonale si l'écart en lignes est égal à l'écart en colonnes.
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

// Parcourt les lignes.
        // On parcourt toutes les cases de l'échiquier.
        for (int i = 1; i <= n; i++)
        {
// Parcourt les colonnes.
            for (int j = 1; j <= n; j++)
            {
// Compare la case actuelle avec les lignes suivantes.
                // On compare la case actuelle avec les cases des lignes suivantes.
                for (int k = i + 1; k <= n; k++)
// Commence à i+1 pour éviter de comparer deux fois la même paire.
                {
                    for (int l = 1; l <= n; l++)
// Parcourt les colonnes de la deuxième ligne.
                    {
                        // Deux cases sont sur une même diagonale
                        // lorsque la différence entre leurs lignes
                        // est égale à la différence entre leurs colonnes.
                        if (Math.Abs(i - k) == Math.Abs(j - l))
// Abs calcule la valeur absolue, donc ignore le signe de la différence.
                        {
// Récupère le numéro logique de la première case.
                            int variable1 = NumeroVariable(i, j, n);
// Récupère le numéro logique de la deuxième case.
                            int variable2 = NumeroVariable(k, l, n);

                            // Si deux cases sont sur une même diagonale,
                            // elles ne peuvent pas contenir une reine en même temps.
// Deux reines sur cette diagonale se menaceraient : on interdit cette combinaison.
                            int[] clause = { -variable1, -variable2 };

                            contraintes.Add(clause);
                        }
// Ajoute la clause à la liste.
                    }
                }
            }
        }

// Renvoie les contraintes de diagonales.
        return contraintes;
    }

    // ==========================================
    // METHODE : CONTRAINTE D'EXISTENCE
    // ==========================================

// Construit une clause qui impose au moins une reine sur chaque ligne.
    static List<int[]> GenererContraintesExistence(int n)
    {
// La clause contient les cases possibles de la ligne, reliées par OU.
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
// Liste qui recevra une clause par ligne.

        for (int i = 1; i <= n; i++)
// Traite chaque ligne séparément.
        {
            // On crée une clause qui va contenir toutes les cases de la ligne.
// Crée un tableau de n variables pour représenter toute la ligne.
            int[] clause = new int[n];

// Parcourt les colonnes de cette ligne.
            for (int j = 1; j <= n; j++)
            {
// Enregistre le numéro de variable de chaque case.
                // On ajoute le numéro de chaque case dans la clause.
// Les tableaux C# commencent à l'indice 0, d'où j-1.
                clause[j - 1] = NumeroVariable(i, j, n);
            }

            // La clause oblige à avoir au moins une reine sur cette ligne.
            // Comme une autre règle interdit d'en avoir deux sur la même ligne,
// Avec la règle « au plus une reine », cette clause impose exactement une reine par ligne.
            // on aura finalement exactement une reine par ligne.
            contraintes.Add(clause);
        }
// Ajoute la clause de cette ligne à la liste.

        return contraintes;
    }
// Renvoie les contraintes d'existence.

    // ==========================================
    // METHODE : SOLVEUR SAT (DPLL)
    // ==========================================

// Solveur DPLL : essaie des valeurs vrai/faux pour satisfaire toutes les clauses.
    static bool ResoudreSAT(List<int[]> contraintes, int[] affectations)
    {
// Avant de faire un choix, applique les déductions logiques déjà obligatoires.
        // Avant de faire un nouveau choix, on regarde si certaines règles
        // nous permettent déjà de savoir quelle valeur donner à une case.
        // Cela évite de devoir tester toutes les possibilités inutilement.
// La propagation renvoie false si elle détecte une contradiction.
        if (!PropagerUnites(contraintes, affectations))
// Dans ce cas, cette piste de recherche est impossible.
        {
            return false;
        }

// -1 signifie qu'aucune variable inconnue n'a encore été trouvée.
        int variable = -1;

// Cherche une variable qui n'a pas encore reçu de valeur.
        // On cherche une case qui n'a pas encore été définie.
        for (int i = 1; i < affectations.Length; i++)
// Commence à 1 car la variable 0 n'est pas utilisée.
        {
            if (affectations[i] == -1)
// Si la valeur est -1, la variable est encore inconnue.
            {
// Mémorise le numéro de la première variable inconnue.
                variable = i;
// Arrête la boucle dès qu'une variable est trouvée.
                break;
            }
        }

        // Si toutes les cases ont reçu une valeur sans contredire les règles,
        // cela signifie que nous avons trouvé une solution.
// Si aucune variable inconnue n'a été trouvée, toutes sont définies.
        if (variable == -1)
        {
// Toutes les contraintes sont satisfaites : une solution a été trouvée.
            return true;
        }

        // Première possibilité : on décide de placer une reine dans cette case.
// Clone crée une copie indépendante pour tester une hypothèse sans modifier l'original.
        // On fait une copie pour ne pas perdre les choix précédents.
        int[] copieVraie = (int[])affectations.Clone();
// Première hypothèse : la case contient une reine.

        copieVraie[variable] = 1;

// Relance le solveur avec cette hypothèse.
        // On vérifie si ce choix permet de trouver une solution.
        if (ResoudreSAT(contraintes, copieVraie))
// Si cette piste fonctionne, on garde la solution.
        {
// Recopie la solution trouvée dans le tableau de départ.
            Array.Copy(copieVraie, affectations, affectations.Length);
// true signifie qu'une solution existe.
            return true;
        }

        // Si la première possibilité ne fonctionne pas,
// Si mettre une reine ne marche pas, on essaie de laisser la case vide.
        // on essaie de laisser cette case vide.
// Crée une autre copie des affectations.
        int[] copieFausse = (int[])affectations.Clone();

// Deuxième hypothèse : la case ne contient pas de reine.
        copieFausse[variable] = 0;

// Relance le solveur avec cette deuxième hypothèse.
        if (ResoudreSAT(contraintes, copieFausse))
        {
// Recopie les valeurs de la solution trouvée.
            Array.Copy(copieFausse, affectations, affectations.Length);
// Signale que la solution existe.
            return true;
        }

        // Si aucune des deux possibilités ne fonctionne,
// Les deux hypothèses échouent : il faut revenir à un choix précédent.
        // on revient en arrière pour essayer un autre choix.
// false signifie que cette branche ne mène pas à une solution.
        return false;
    }

    // ==========================================
    // METHODE : PROPAGATION DES CONTRAINTES
    // ==========================================

// Propagation unitaire : déduit une valeur quand une clause l'impose.
    static bool PropagerUnites(List<int[]> contraintes, int[] affectations)
    {
// Recommence tant qu'une nouvelle valeur a été déduite.
        // On répète les vérifications tant qu'un nouveau choix est effectué.
// Indique si une valeur a changé pendant le passage.
        bool changement;

        do
// do exécute le bloc au moins une fois.
        {
// Au début du passage, aucun changement n'a encore été fait.
            changement = false;

// Parcourt chaque clause de la formule.
            // On vérifie toutes les règles une par une.
            foreach (int[] clause in contraintes)
// Au départ, on considère que la clause n'est pas satisfaite.
            {
// Deviendra true si un littéral rend la clause vraie.
                bool satisfaite = false;
// Compte les littéraux dont la variable est encore inconnue.
                int nonAffectes = 0;
// Mémorise le dernier littéral inconnu.
                int dernierLitteral = 0;

// Examine chaque littéral de la clause.
                foreach (int litteral in clause)
                {
// Abs enlève le signe négatif pour retrouver le numéro de variable.
                    int variable = Math.Abs(litteral);
// Lit la valeur actuelle de cette variable : -1, 0 ou 1.
                    int valeur = affectations[variable];

// Un littéral est vrai si sa variable correspond à son signe.
                    // On vérifie si la règle est déjà respectée.
                    if ((litteral > 0 && valeur == 1) ||
                        (litteral < 0 && valeur == 0))
                    {
// Un littéral vrai suffit à rendre toute la clause vraie.
                        satisfaite = true;
// Arrête l'examen de cette clause.
                        break;
                    }

// Une variable à -1 n'a pas encore été décidée.
                    // On compte les cases qui n'ont pas encore été choisies.
                    if (valeur == -1)
// Compte cette variable inconnue.
                    {
// Garde le littéral au cas où il serait le seul restant.
                        nonAffectes++;
                        dernierLitteral = litteral;
                    }
                }

// Si la clause est déjà vraie, on passe à la suivante.
                // Si la règle est déjà respectée, on passe à la suivante.
                if (satisfaite)
// continue passe à l'itération suivante de la boucle.
                {
                    continue;
                }

// Aucun littéral vrai et aucun inconnu : la clause est fausse.
                // Si aucune case ne permet de respecter cette règle,
                // le choix effectué précédemment n'est pas correct.
// C'est une contradiction : cette branche doit échouer.
                if (nonAffectes == 0)
                {
                    return false;
                }

// S'il ne reste qu'un littéral inconnu, il doit rendre la clause vraie.
                // S'il ne reste qu'une seule possibilité,
                // on est obligé de lui donner la valeur qui respecte la règle.
                if (nonAffectes == 1)
// Récupère le numéro de variable sans le signe.
                {
                    int variable = Math.Abs(dernierLitteral);
// Littéral positif => variable vraie ; littéral négatif => variable fausse.

// ? : est une condition courte : si le test est vrai, on met 1, sinon 0.
                    affectations[variable] = dernierLitteral > 0 ? 1 : 0;
// Une valeur vient d'être déduite : on devra refaire un tour.

                    changement = true;
                }
            }

// Recommence tant qu'un passage a entraîné un changement.
        } while (changement);

// Aucune contradiction : la propagation s'est terminée correctement.
        return true;
    }

    // ==========================================
    // METHODE : AFFICHAGE DE L'ECHIQUIER
    // ==========================================

// Affiche l'échiquier à partir des valeurs calculées.
    static void AfficherEchiquier(int n, int[] affectations)
    {
        Console.WriteLine("\nÉchiquier :\n");

// Parcourt chaque ligne à afficher.
        // On parcourt chaque ligne et chaque colonne pour afficher le résultat.
        for (int i = 1; i <= n; i++)
        {
// Parcourt chaque colonne de la ligne.
            for (int j = 1; j <= n; j++)
            {
// Retrouve le numéro de variable correspondant à cette case.
                int variable = NumeroVariable(i, j, n);

// La valeur 1 signifie qu'une reine est placée dans cette case.
                // Si la valeur de la case est 1, on affiche une reine.
                if (affectations[variable] == 1)
// Affiche Q pour représenter la reine.
                {
                    Console.Write(" Q ");
                }
                else
// Sinon, la case est vide.
                {
                    // Sinon, on affiche une case vide.
// Affiche un point pour une case vide.
                    Console.Write(" . ");
                }
            }

// Passe à la ligne suivante après avoir affiché toute la ligne.
            Console.WriteLine();
        }

// Explique les symboles utilisés dans l'échiquier.
        Console.WriteLine("\nQ = Reine");
        Console.WriteLine(". = Case vide");
    }
}
