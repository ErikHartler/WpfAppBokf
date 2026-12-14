# WpfAppBokf

## UI-tester

`WpfAppBokf.UITests` innehåller MSTest UI-tester för formulärfönstren. Testerna
öppnar appen och varje JSON-definierat formulär via menyn **Formulär**, kontrollerar
att fönstret innehåller knappen **Stäng** och stänger det sedan.

Kör i en interaktiv Windows-session:

```powershell
dotnet test .\WpfAppBokf.UITests\WpfAppBokf.UITests.csproj
```

Testerna använder Windows UI Automation och kräver därför en upplåst session med
åtkomst till skrivbordet. De startar appen med den lokala databasen som ligger i
appens projektkatalog.

## Rapporter

Access-rapporterna visas i en paginerad WPF-förhandsgranskning och kan skrivas ut
via Windows utskriftsdialog. Stödet omfattar dagbok, huvudbok, kundreskontra,
momsdeklaration, resultatradsrapport och svenska/engelska fakturor.
