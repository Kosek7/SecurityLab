# SecurityLab
Lokalne laboratorium dydaktyczne. Nie publikować działającej aplikacji w internecie. Dane są fikcyjne, baza SQLite jest odtwarzana w pamięci na każde wyszukiwanie, a hasła nie są zapisywane. To nie jest system uwierzytelniania ani produkcyjna aplikacja.

## Start w Riderze
1. Zainstaluj .NET 10 SDK, jeśli go nie masz. Sprawdź `dotnet --list-sdks` w terminalu Ridera.
2. Otwórz `SecurityLab.csproj` jako projekt. W terminalu w katalogu projektu wykonaj `dotnet restore`, potem `dotnet build`.
3. Wykonaj `dotnet run` i otwórz http://127.0.0.1:5080. Nie udostępniaj portu.
4. Zatrzymaj Ctrl+C przed zmianami C#, potem uruchom ponownie. Po zmianie JS odśwież przeglądarkę (Ctrl+F5).

## Demonstracje
1. SQL: Anna działa; O'Brien powoduje błąd składni. W Program.cs zastąp linię pod LIVE 1 dwoma zakomentowanymi liniami (usuń //). Po restarcie obie nazwy powinny działać. Parametr jest danymi, nie kodem SQL.
2. Hasła: Demo123! daje jawny tekst. W Program.cs pod LIVE 2 zastąp `var stored = input.Password;` linią z `HashPassword`. Po restarcie dwukrotnie podaj to samo fikcyjne hasło. Skróty powinny się różnić dzięki losowej soli. Weryfikacja w prawdziwej aplikacji: VerifyHashedPassword. To tylko model zapisu, nie faktyczne logowanie.
3. XSS: `<b>Test</b>` staje się pogrubionym tekstem. To nieszkodliwy dowód interpretacji HTML, a nie wykonania JavaScript. W wwwroot/app.js pod LIVE 3 zamień innerHTML na textContent. Po odświeżeniu znaczniki będą widoczne jako tekst.

## Git
`git init`, `git add .`, `git commit -m "Initial educational lab"`. Po poprawkach wykonaj `git add .` i `git commit -m "Apply security fixes"`. Zachowaj też kopię katalogu z gotowymi poprawkami jako rezerwę. Możesz utworzyć prywatne repozytorium i wypchnąć kod z Ridera.

## Źródła
- https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/parameters
- https://learn.microsoft.com/pl-pl/aspnet/core/security/data-protection/consumer-apis/password-hashing?view=aspnetcore-10.0
- https://developer.mozilla.org/en-US/docs/Web/API/Node/textContent
