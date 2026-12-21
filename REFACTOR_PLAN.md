# Refactorering och Implementationsplan: Labb 3

## 🎯 Mål
Att implementera alla krav för labbet med Entity Framework Core, samtidigt som projektets arkitektur refaktoreras för att separera användargränssnitt och input (View) från affärslogik och databashantering (Services/Backend).

## 🏗️ Arkitektonisk Refaktorering
**Mål:** Flytta all logik för användarinput, menyval och terminalinteraktion till `View`-lagret.

### Uppgifter:
- [ ] **Omdefiniera View-ansvar:** Se till att klasser i `View/` sköter `Console.ReadLine()`, skriver ut menyer och tolkar användarens val (t.ex. `int.TryParse`).
- [ ] **Implementera kommunikation (View $\rightarrow$ Service):** Använd events eller callbacks så att `View` kan meddela `Services` om en användare har gjort ett val (t.ex. `OnStudentSelected(int id)`).
- [ ] **Städa upp `Services`:** Ta bort alla anrop till `Console.ReadLine()` eller `int.TryParse()` från klasser i `Services/`. De ska bara ta emot färdigtolkad data.
- [ ] **Integrera `InputHandler`:** Se till att den används av `View`-lagret för att läsa in data.

---

## 🚀 Funktionell Roadmap

### 1. Grundläggande Labbkrav (Obligatoriskt)
- [ ] **Menysystem:** En huvudmeny där användaren kan navigera mellan olika datavyer.
- [ ] **Rapport - Lärare per avdelning:** Räkna hur många lärare som jobbar på varje olika avdelning.
- [ ] **Studentöversikt:** Visa information om alla studenter (Klass $\rightarrow$ Kurser $\rightarrow$ Betyg i varje kurs).
- [ ] **Kurslista:** Visa en lista på alla aktiva kurser.
- [ ] **Betygshantering:** Implementera funktion för att sätta betyg på en student med robust felhantering (`try-catch`).

### 2. Nya Funktioner & Utökningar (Planerat)

#### 📚 Kurs-meny (Ny)
- [ ] Visa tillgängliga kurser.
- [ ] Visa vilka lärare som är kopplade till varje kurs.
- [ ] Visa specifikt "aktiva" kurser.

#### 🎓 Student-meny (Utökning)
- [ ] Visa vilken klass varje student tillhör.
- [ ] **Sökfunktion:** Möjlighet att söka efter student via Namn, Identitetsnummer eller Student-ID.
- [ ] **Urvalsprocess:** Sök $\rightarrow$ Visa resultat $\rightarrow$ Användaren väljer student $\rightarrow$ Visa detaljerad info.
- [ ] **Sätta betyg:** Integrera funktionen för att sätta betyg direkt i studentflödet.

---

## 🛠️ Teknisk Specifikation
- **Dataåtkomst:** Entity Framework Core (`SchoolDBContext`).
- **Felhantering:** Obligatorisk `try-catch` vid skrivoperationer (t.ex. vid sättning av betyg).
- **Gränssnitt:** Konsolbaserad terminal.
