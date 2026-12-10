## 1. Întrebarea

1. Câte evaluări îi trebuie modelului de recomandare? (curba de învățare)

## 2. Rezultatele

Am utilizat fișierul book-ratings.csv, care conține 6599 de evaluări.
Am păstrat aceiași parametri ai modelului MatrixFactorization:
20 de iterații și rank 4.

| Configurația | Rezultate |
|---|---|
| C1 – 100% | 5270 evaluări, RMSE = 0.9097 |
| C2 – 25% | 1317 evaluări, RMSE = 1.1212 |
| C3 – 50% | 2635 evaluări, RMSE = 1.0332 |

Toate cele trei configurații au fost evaluate pe același set
de 1309 observații. Am exclus 20 de observații din setul
inițial de test pentru care C2 nu putea genera predicții valide.

## 3. Concluzia și implementarea

* Configurația aleasă: C1 (100% din setul de antrenare).
* De ce: C1 a obținut cel mai mic RMSE. Rezultatele arată
  că eroarea modelului scade odată cu creșterea numărului
  de evaluări utilizate la antrenare.

* Unde este implementată în aplicație: pagina Admin afișează,
  după reantrenarea modelului, configurația utilizată,
  numărul de evaluări folosite la antrenare și valoarea RMSE.

Fișiere modificate:
- Biblioteca.ML.Training/Program.cs
- Biblioteca.ML.Training/book-ratings.csv
- Biblioteca/Services/RecommenderTrainer.cs
- Biblioteca/Controllers/AdminController.cs

Funcționalitatea a fost testată în browser.
Modelul a fost reantrenat pe 5272 de evaluări,
obținând un RMSE de 0.9875.

Rezultatele din aplicație diferă de cele din experiment
deoarece reantrenarea utilizează evaluările din baza de date
și un set de test diferit.

## 4. Folosirea AI

* Instrumente folosite: ChatGPT.
* La ce pași: clarificarea cerințelor, asistență în implementarea
  codului și verificarea rezultatelor.
