
# SecurityLab

SecurityLab to edukacyjna aplikacja webowa prezentująca wybrane zagadnienia z zakresu bezpieczeństwa aplikacji internetowych i relacyjnych baz danych.

Celem projektu jest przedstawienie mechanizmów powstawania podatności oraz praktycznych metod ich eliminacji z wykorzystaniem współczesnych technologii programistycznych.

## Zakres projektu

- **SQL Injection (SQLi)** – bezpieczeństwo zapytań SQL oraz wykorzystanie zapytań parametryzowanych.
- **Password Hashing** – bezpieczne przechowywanie haseł z wykorzystaniem PBKDF2 i soli kryptograficznej.
- **Cross-Site Scripting (XSS)** – bezpieczeństwo przetwarzania i renderowania danych po stronie klienta.

## Technologie

| Technologia | Zastosowanie |
|---|---|
| C# / .NET 10 | Logika aplikacji |
| ASP.NET Core Minimal API | Backend i komunikacja HTTP |
| JavaScript | Logika warstwy klienckiej |
| HTML5 / CSS3 | Interfejs użytkownika |
| SQLite | Relacyjna baza danych |
| Git | Kontrola wersji |

## Architektura

Aplikacja wykorzystuje architekturę klient–serwer. Warstwa kliencka komunikuje się z backendem za pomocą HTTP i formatu JSON. Dane demonstracyjne przechowywane są w bazie SQLite tworzonej w pamięci operacyjnej.

## Gałęzie repozytorium

- `master` – wersja demonstracyjna zawierająca celowo wprowadzone problemy bezpieczeństwa.
- `secure` – wersja zawierająca implementację omawianych zabezpieczeń.

## Uruchomienie

Wymagania: .NET 10 SDK.

```bash
dotnet restore
dotnet run
```

Aplikacja dostępna jest pod adresem:

http://127.0.0.1:5080

## Charakter projektu

Projekt został przygotowany w ramach przedmiotu Inżynieria oprogramowania i baz danych na kierunku Informatyka.

Aplikacja ma charakter wyłącznie edukacyjny, wykorzystuje fikcyjne dane i jest przeznaczona do uruchamiania w lokalnym środowisku. Nie jest przeznaczona do wdrożenia produkcyjnego.
