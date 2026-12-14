# Scenariusz 38 minut
- 0–4: cel, poufność/integralność/dostępność, bezpieczeństwo jako część cyklu wytwarzania.
- 4–8: architektura przeglądarka → HTTP → ASP.NET → SQLite; granice zaufania; pokaż pliki.
- 8–17: SQL Injection. Pokaż Anna, zapytaj co zrobi apostrof w O'Brien, pokaż błąd, zmień zapytanie, powtórz test. Wyjaśnij różnicę między kodem a danymi. Nie jest to pełna demonstracja skutecznego ataku.
- 17–25: hasła. Pokaż jawny zapis, zapytaj o skutki wycieku bazy, zastosuj PasswordHasher, porównaj dwa wyniki. Wyjaśnij sól, koszt obliczeniowy, weryfikację, różnicę hashowania i szyfrowania. Nie jest to logowanie ani trwały zapis.
- 25–32: XSS. Pokaż zwykły tekst oraz znaczniki HTML, zapytaj, kto interpretuje HTML. Zmień innerHTML na textContent i ponów test. Wyjaśnij, że to demonstracja niebezpiecznego miejsca renderowania, nie wykonywanie skryptu.
- 32–36: test regresji wszystkich trzech poprawek, Git diff i code review. Omów ograniczenia: brak autoryzacji, HTTPS produkcyjnego, CSRF, monitoringu, prawdziwego logowania.
- 36–38: podsumowanie i pytania.

## Pytania kontrolne
- Czy walidacja zastępuje parametry SQL? Nie.
- Czy sól jest tajna? Nie, może być przechowywana obok hasha.
- Czy hash można odszyfrować? Nie, można zgadywać hasła i porównywać wyniki weryfikacji.
- Czy textContent nadaje się do wyświetlania tekstowych komentarzy? Tak, ale nie jest uniwersalnym zabezpieczeniem wszystkich kontekstów XSS.
