# AllowedActionsService

Mikroserwis w .NET 8 generujący listę dozwolonych akcji dla karty
użytkownika na podstawie:

-   typu karty (Prepaid, Debit, Credit)
-   statusu karty (Active, Blocked, Closed itd.)
-   informacji czy PIN został nadany

Aplikacja została zaprojektowana zgodnie z zasadami Clean Architecture.

------------------------------------------------------------------------

## Wymagania

-   .NET 8 SDK

Sprawdzenie wersji:

    dotnet --version

------------------------------------------------------------------------

## Instalacja

1.  Sklonuj repozytorium:

```
    git clone https://github.com/piter0/AllowedActionsService.git
    cd AllowedActionsService
```
2.  Przywróć pakiety:

```
    dotnet restore
```
------------------------------------------------------------------------

## Uruchomienie

    dotnet run --project src/WebApi

Po uruchomieniu aplikacja będzie dostępna pod adresem:

http://localhost:5262


------------------------------------------------------------------------

## Przykład użycia

### Endpoint

GET http://localhost:5262/api/users/User1/cards/Card114/allowed-actions


### Przykładowa odpowiedź (200 OK)

``` json
{
  "cardNumber": "Card114",
  "allowedActions": [
    "ACTION3",
    "ACTION4",
    "ACTION9"
  ]
}
```

### Przykładowa odpowiedź (404 Not Found)

``` json
{
  "title": "Card not found",
  "detail": "Card 'Card114' for user 'User1' was not found."
}
```