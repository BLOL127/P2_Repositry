## Aufgaben Verteilung für das Projekt "Rate My Recipe"

Die Koch-Plattform „RateMyRecipe“ benötigt das Bewertungsmodul ihrer Rezeptverwaltung. Benutzerinnen und Benutzer sollen bestehende Rezepte bewerten und ihre eigenen Bewertungen ändern und löschen können. Die Anmeldung passiert in einem anderen Programmteil; der aktuelle Benutzer wird als Programm-Argument übergeben.

Release-Command:
- dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

### Datenklasse 
- B1: Furkan 

	Status: abgeschlossen
		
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

    Status: abgeschlossen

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

Status: Abgeschlossen
````
Kann als .zip-Datei auf Github heruntergeladen werden. Es wurde als .zip veröffentlicht damit recipes.txt & ratings.txt
mit der .exe heruntergeladen werden.
````
- B4: Furkan 
 
 Status: abgeschlossen

  Implementierte:

          Menüführung mit einer do-while-Schleife.

          Verarbeitung der Menüauswahl über eine switch-Anweisung.

          Anzeige der gespeicherten Bewertungen direkt beim Programmstart.

          Möglichkeit, die Bewertungen erneut anzuzeigen oder das Programm zu beenden.

          Auslesen der Bewertungen aus ratings.txt.

          Verknüpfung von ratings.txt und recipes.txt über die RecipeId.

          Verwendung der Describe()-Methode aus der Klasse Recipe zur formatierten Ausgabe der Rezeptinformationen.

          Anzeige der User-ID, Rezension, Qualitätsnote, Schwierigkeitsnote und optionalen eigenen Zubereitungszeit.

 Unit Tests:

	     Die Funktionen zur Rezeptsuche und zur Anzeige der Bewertungen werden in der Testklasse UnitTestB4 getestet.

         Testergebnis:
                       18 Unit Tests erfolgreich bestanden:
                                                            15 Tests für B1 (UnitTestB1)

                                                            3 Tests für B4 (UnitTestB4)
### Bewertungen Verwalten
- B5: Oliver 
  
  Status: abgeschlossen
````
Nutzer kann Rezepte nun bearbeiten (Zeile für Zeile) und Rezepte hinzufügen
````
- B6: Oliver

  Status: abgeschlossen
````
Nutzer muss am anfang eine ID eingeben, alle Bewertung dieser ID können ausgegeben werden.
Nutzer kann Bewertungen mithilfe der Guid löschen. (die IDs müssen auch übereinstimmen)
````
- B7: Furkan
 
 Status: abgeschlossen

 Implementierte:

      Generische Klasse UndoStack<T> zur Speicherung vorheriger Zustände.

      Verwendung eines Stack<T> nach dem LIFO-Prinzip (Last In, First Out).

      Methode Push() zum Speichern eines Elements.

      Methode TryPop() zum Abrufen des zuletzt gespeicherten Elements.

      Rückgabe von false, wenn der Stack leer ist.

Unit Tests:

     Die Funktionen des UndoStack<T> werden in der Testklasse UnitTestB7 getestet:

     Push_AddsItemToStack: Überprüft, ob ein Element gespeichert und wieder abgerufen werden kann.

     TryPop_EmptyStack_ReturnsFalse: Überprüft das Verhalten bei einem leeren Stack.

     Push_MultipleItems_ReturnsLastItemFirst: Überprüft, ob die Elemente in der richtigen LIFO-Reihenfolge zurückgegeben werden.

Testergebnis:

    3 Unit Tests für B7 erfolgreich bestanden.
### Sortieren und Textumbruch
- B8: Oliver

Status: abgeschlossen
````
Nutzer kann selbst auswählen ob nach Qualität oder Datum sotiert werden soll.
Beide Arten sind eigene Methoden SortByQuality(), SortByNewest() -> beide nutzen Swap<T>(ref a, ref b)
````
- B9: Furkan

Status: abgeschlossen 


Implementierte:

    Rekursive Methode WrapReview() zum Umbruch langer Reviews.

    Begrenzung auf maximal 60 Zeichen pro Zeile.

    Automatischer Zeilenumbruch an Leerzeichen.

    Wörter werden beim Umbruch nicht getrennt.

    Integration der Umbruchfunktion in die Describe()-Methode der Klasse Rating.

Unit Tests:

    Die Funktionen werden in der Testklasse UnitTestB9 getestet:

    WrapReview_ShortReview_RemainsUnchanged: Überprüfung kurzer Reviews.

    WrapReview_LongReview_CreatesNewLines: Überprüfung des Zeilenumbruchs.

    WrapReview_LinesDoNotExceed60Characters: Überprüfung der maximalen Zeilenlänge.

    WrapReview_DoesNotSplitWords: Überprüfung, dass Wörter nicht getrennt werden.

Testergebnis:

             4 Unit Tests für B9 erfolgreich bestanden. 
### Anzeigen und Statistik
- B10: Furkan 

Status: abgeschlossen

       IMenuAction-Schnittstelle implementiert
       ListAction, ManageAction und UndoAction hinzugefügt
       Menü auf die Verwendung der Action-Klassen umgestellt
       Bestehende Menüfunktionen beibehalten
       Undo- und Verlaufsfunktion aus B7 angepasst
       README-Dokumentation aktualisiert


- B11: Oliver

Status: Abgeschlossen
````
Berechnet den Zeitunterschied zwischen der letzten Änderung und dem heutigen Datum.
Gibt "vor X Zeiteinheit" in der kleinsten ganzen Einheit an
Beispiel: 70 Minuten -> 1 Stunde
````        
- B12: Furkan 

Status: abgeschlossen

````
Es wurde eine Statistikfunktion implementiert, welche alle vorhandenen Bewertungen auswertet.

Die Auswertung erfolgt mithilfe eines zweidimensionalen Arrays int[5,5].

Die Zeilen stellen die Qualität der Bewertungen dar (Note 1–5).

Die Spalten stellen die Schwierigkeit der Bewertungen dar (Note 1–5).

Jede Zelle enthält die Anzahl der Bewertungen für die jeweilige Kombination aus Qualität und Schwierigkeit.

Es werden die Bewertungen aller Benutzer berücksichtigt.

Die Statistik wird bei jedem Aufruf neu berechnet. Dadurch werden neu hinzugefügte und gelöschte Bewertungen automatisch berücksichtigt.

Die Statistik kann über den Menüpunkt 11 – Statistik anzeigen aufgerufen werden.
````

### Bonus & Vertiefung

#### Bonus
- X1: Oliver

Status: Abgeschlossen
````
Bei AddRating wird eine _amountOfRatings um +1 erhöht, bei drei ist das hinzufügen nicht möglich.
Beim Löschen um -1 gesenkt. Editieren von Bewertungen ist davon aber unbetroffen.
````
- X3: Oliver

Status: Abgeschlossen
````
Unbeachtet die Ausgabe schon in ein sehr ähnlichen Format gemacht.
````

#### Vertiefung
- V2: Oliver

Status: Abgeschlossen
````
Alle Bewertungen werden gelesen, nur die welche die eingegebene ID besitzen werden ausgegeben.
````

### Integration 
- Alle Teile zusammenführen: Laden beim Start, Speichern nach jeder Änderung, Menü mit echter Logik.
- Fehlerfälle durchspielen (siehe Abnahmetests); alle Unit Tests sind grün. 
