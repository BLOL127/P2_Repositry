## Aufgaben Verteilung für das Projekt "Rate My Recipe"
### Datenklasse 
- B1: Furkan 

	Status: Abgeschlossen
		
  Implementierte Klassen:

          Entity: Abstrakte Basisklasse mit einer eindeutigen GUID und einem UTC-Zeitstempel für die letzte Änderung.

          SchoolGrade: Readonly-Struct zur Darstellung von Schulnoten von 1 bis 5. Enthält eine Eingabevalidierung und die passende textuelle Beschreibung der Noten.

          Recipe: Repräsentiert ein Rezept mit Rezept-ID, Titel, Zubereitungszeit und Portionsgröße.

          Rating: Repräsentiert eine Rezeptbewertung mit Qualitätsnote, Schwierigkeitsnote, Rezension und optionaler Zubereitungszeit. Enthält eine Eingabevalidierung sowie eine Clone()-Methode zum Erstellen einer Kopie.

	 Unit Tests:

	     Alle vier Datenklassen werden in der Testklasse UnitTestB1 getestet.
				
	     Folgende Bereiche werden überprüft:

         Gültige und ungültige Schulnoten.

	     Textuelle Beschreibung und String-Konvertierung der Schulnoten.

 	     Korrekte Initialisierung und Beschreibung von Rezepten.

	     Initialisierung der Entity-ID und des Zeitstempels.

	     Korrekte Initialisierung von Bewertungen.

         Validierung leerer Rezensionen.

         Gültige und ungültige Zubereitungszeiten.

         Erstellen einer Kopie einer Bewertung mit Clone().

         Testergebnis: 15 Unit Tests erfolgreich bestanden.-
### Speichern und Laden 
- B2: Oliver 

    Status: Abgeschlossen

    Implementierte Klassen:
    ```
    RecipeFile: Statische Klasse, liest Rezepte aus recipe.txt ein, prüft ob alle Werte stimmen, erstellt & fügt die Rezepte in eine Liste
    RatingsFile: Statische Klasse, liest Bewertungen aus ratings.txt ein, prüft ob alle Werte stimmen, erstellt & fügt die Bewertungen in eine Liste und schreibt alle Ratings in der Liste wieder zurück in ratings.txt
    ```

    Unit Tests:
    ````
    Es wird das Einlesen, korrekte Erstellen von Rezepten & Bewertungen und das speicher von Rezepten & Bewertungen geprüft
    ````
### Programstart und Menü
- B3: Am Schluss gemeinsam Releasen 
- B4: Furkan 

     Status: in Bearbeitung 
### Bewertungen Verwalten
- B5: Oliver 
- B6: Oliver
- B7: Furkan
### Sortieren und Textumbruch
- B8: Oliver
- B9: Furkan
### Anzeigen und Statistik
- B10: Furkan 
- B11: Oliver
- B12: Furkan 
### Integration 
- Alle Teile zusammenführen: Laden beim Start, Speichern nach jeder Änderung, Menü mit echter Logik.
- Fehlerfälle durchspielen (siehe Abnahmetests); alle Unit Tests sind grün. 
