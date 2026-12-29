# Architektura LiveCaptions

Projekt stosuje Clean Architecture: zależności wskazują do środka, w stronę `Domain`.
Poniżej jest struktura docelowa. Foldery i klasy powstają w miarę potrzeb.

## Przepływ

1. `Agent` rozpoznaje mowę lokalnie (Azure Speech) i wysyła napisy do `Api`.
2. `Api` zapisuje napisy w bazie i rozsyła je na żywo do klientów.

## Projekty

| Projekt | Odpowiedzialność |
|---|---|
| `LiveCaptions.Domain` | Encje i reguły biznesowe, bez zewnętrznych pakietów |
| `LiveCaptions.Application` | Przypadki użycia i interfejsy (np. repozytoriów) |
| `LiveCaptions.Infrastructure` | Implementacje interfejsów, EF Core, SQL Server |
| `LiveCaptions.Contracts` | DTO wspólne dla `Agent` i `Api` |
| `LiveCaptions.Api` | Endpointy HTTP, SignalR, konfiguracja DI |
| `LiveCaptions.Agent` | Przechwytywanie dźwięku i rozpoznawanie mowy |
| `LiveCaptions.Tests` | Testy jednostkowe `Domain` i `Application` |

## Referencje

```
Domain          → nic
Contracts       → nic
Application     → Domain
Infrastructure  → Application
Api             → Application, Infrastructure, Contracts
Agent           → Contracts
Tests           → Domain, Application
```

## Foldery

```
LiveCaptions.Domain/
  Entities/                     # CaptionSession, Caption
  Enums/                        # np. SessionStatus

LiveCaptions.Application/
  Abstractions/                 # ICaptionRepository, ICaptionBroadcaster
  Sessions/                     # StartSession, EndSession, GetSession
  Captions/                     # AddCaption, GetCaptions
  DependencyInjection.cs        # AddApplication()

LiveCaptions.Infrastructure/
  Persistence/
    AppDbContext.cs
    Configurations/             # mapowania EF
    Repositories/
    Migrations/
  DependencyInjection.cs        # AddInfrastructure()

LiveCaptions.Contracts/
  Captions/
  Sessions/

LiveCaptions.Api/
  Endpoints/                    # CaptionEndpoints, SessionEndpoints
  Realtime/                     # CaptionHub, SignalRCaptionBroadcaster
  Program.cs                    # tylko DI i pipeline

LiveCaptions.Agent/
  Speech/                       # Azure Speech, SpeechOptions
  ApiClient/                    # wysyłka napisów do Api
  Program.cs

LiveCaptions.Tests/
  Domain/
  Application/
```

## Zasady

- `Domain` i `Application` nie znają bazy danych, Azure ani HTTP. Dzięki temu logikę można testować bez nich.
- Azure Speech zostaje w `Agent`, bo to osobny proces. W `Infrastructure` dokładałby Speech SDK do `Api`, a EF Core do `Agent`.
- Encje z `Domain` nie wychodzą poza `Api`. Na zewnątrz trafiają tylko DTO z `Contracts`.
- Do bazy trafiają tylko wyniki końcowe (`Recognized`). Wyniki robocze (`Recognizing`) można najwyżej rozsyłać na żywo.
