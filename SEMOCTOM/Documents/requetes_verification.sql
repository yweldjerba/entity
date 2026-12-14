-- Mission 4 : à exécuter dans phpMyAdmin après la migration et l'import C#.
USE semoctom;

-- Effectifs : neuf tables métier, sans __EFMigrationsHistory.
SELECT 'Communaute' AS Entite, 4 AS Attendu, COUNT(*) AS Reel FROM Communaute
UNION ALL SELECT 'Commune', 13, COUNT(*) FROM Commune
UNION ALL SELECT 'TypePAV', 4, COUNT(*) FROM TypePAV
UNION ALL SELECT 'TypeDechet', 11, COUNT(*) FROM TypeDechet
UNION ALL SELECT 'Dechetterie', 2, COUNT(*) FROM Dechetterie
UNION ALL SELECT 'LeveeDechetterie', 10, COUNT(*) FROM LeveeDechetterie
UNION ALL SELECT 'Socle', 15, COUNT(*) FROM Socle
UNION ALL SELECT 'Emplacement', 20, COUNT(*) FROM Emplacement
UNION ALL SELECT 'LeveePAV', 21, COUNT(*) FROM LeveePAV;

-- Q1. Habitants par communauté de communes.
SELECT cc.Code, cc.Nom, COALESCE(SUM(c.Population), 0) AS Habitants
FROM Communaute cc
LEFT JOIN Commune c ON c.CodeCommunaute = cc.Code
GROUP BY cc.Code, cc.Nom
ORDER BY cc.Code;

-- Q2. Quantité totale enlevée dans chaque déchetterie (kg).
SELECT d.Code, d.Adresse, COALESCE(SUM(l.Quantite), 0) AS QuantiteTotaleKg
FROM Dechetterie d
LEFT JOIN LeveeDechetterie l ON l.CodeDechetterie = d.Code
GROUP BY d.Code, d.Adresse
ORDER BY d.Code;

-- Q3. Fiche de parcours du 17 septembre 2014.
SELECT c.Nom AS Commune, s.Code AS Socle, s.Localisation,
       e.Numero AS Emplacement, t.Code AS CodePAV, t.Libelle, t.Couleur
FROM Emplacement e
JOIN Socle s ON s.Code = e.CodeSocle
JOIN Commune c ON c.Code = s.CodeCommune
JOIN TypePAV t ON t.Code = e.CodeTypePAV
WHERE e.DateProchaineLevee = '2014-09-17'
ORDER BY c.Nom, s.Code, e.Numero;

-- Q4. Poids net moyen des levées par type de PAV (kg).
SELECT t.Code, t.Libelle, ROUND(AVG(l.PoidsNet), 2) AS PoidsMoyenKg
FROM TypePAV t
LEFT JOIN Emplacement e ON e.CodeTypePAV = t.Code
LEFT JOIN LeveePAV l ON l.CodeSocle = e.CodeSocle AND l.NumeroEmplacement = e.Numero
GROUP BY t.Code, t.Libelle
ORDER BY t.Code;

-- Q5. Communes sans PAV de verre, y compris sans aucun socle.
SELECT c.Code, c.Nom
FROM Commune c
WHERE NOT EXISTS (
    SELECT 1 FROM Socle s
    JOIN Emplacement e ON e.CodeSocle = s.Code
    WHERE s.CodeCommune = c.Code AND e.CodeTypePAV = 'VR'
)
ORDER BY c.Nom;
