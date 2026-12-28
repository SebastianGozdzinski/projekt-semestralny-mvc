# Myjnia Ręczna

Aplikacja do rezerwacji terminów ręcznego mycia samochodów. Klient wybiera usługę i godzinę, o której odda auto. Administrator zarządza usługami i terminami oraz zatwierdza rezerwacje.

Projekt z przedmiotu Programowanie aplikacji internetowych MVC, 2026/2027

Sebastian Goździński, nr albumu 147590, grupa 44_Inf_P_NW_7_GR16

## Uruchomienie

Potrzebny jest .NET SDK 10.

```
dotnet run --project MyjniaReczna
```

Aplikacja działa pod adresem http://localhost:5080. Baza SQLite tworzy się przy pierwszym uruchomieniu.

Konta testowe (hasło: Haslo123):

- admin@myjnia.test - administrator
- sebastian@myjnia.test - użytkownik
- jan@myjnia.test - użytkownik

## Maile

Maile zapisują się w folderze MyjniaReczna/App_Data/mail.
