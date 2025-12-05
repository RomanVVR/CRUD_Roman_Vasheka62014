# CRUD Roman Vasheka 62014 - MyEntityAPI (dotnet + SQLite)

## Opis
Prosty projekt CRUD dla encji `Produkt` (Nazwa, Kategoria, Cena, DataDodania).
Backend: .NET 8 Web API. Baza: SQLite (produkty.db). Frontend: prosty HTML/JS w wwwroot.

## Uruchomienie lokalne
1. Zainstaluj .NET 8 SDK (https://dotnet.microsoft.com).
2. Otwórz terminal w folderze `MyEntityAPI`.
3. Przy pierwszym uruchomieniu wykonaj:
   ```bash
   dotnet restore
   ```
4. Uruchom aplikację:
   ```bash
   dotnet run
   ```
5. Otwórz w przeglądarce:
   ```
   https://localhost:7280/index.html
   ```
   (port może się różnić; sprawdź wyjście konsoli)

## API
- `GET /api/Produkty` — lista
- `GET /api/Produkty/{id}` — szczegóły
- `POST /api/Produkty` — dodaj (JSON)
- `PUT /api/Produkty/{id}` — edytuj (JSON)
- `DELETE /api/Produkty/{id}` — usuń

## Deploy (Render.com)
1. Wypchnij repo na GitHub.
2. Na Render: New → Web Service → wybierz repo.
3. Build command:
   ```
   dotnet publish -c Release -o publish
   ```
4. Start command:
   ```
   dotnet MyEntityAPI.dll
   ```
5. Po wdrożeniu URL będzie publiczny. DB zostanie utworzona lokalnie jako `produkty.db` w katalogu aplikacji.

## Uwaga do oceny
- Aplikacja tworzy DB automatycznie (EnsureCreated) — nie potrzebujesz migrations do szybkiego uruchomienia w labie.
