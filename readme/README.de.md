<div align="center">

# Z2IP C# SDK

**Mit der Z2IP-Kunden-API entwickeln**

Offizieller Client für IP-Listen und gesperrte Domains dynamischer Residential-Proxys.

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-inactive-dark.svg"><img src="badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/de-active-dark.svg"><img src="badges/de-active-light.svg" alt="Deutsch" height="30"></picture></a>
  <a href="README.ja.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ja-inactive-dark.svg"><img src="badges/ja-inactive-light.svg" alt="日本語" height="30"></picture></a>
  <a href="README.ko.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ko-inactive-dark.svg"><img src="badges/ko-inactive-light.svg" alt="한국어" height="30"></picture></a>
  <br>
  <a href="README.fr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/fr-inactive-dark.svg"><img src="badges/fr-inactive-light.svg" alt="Français" height="30"></picture></a>
  <a href="README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ru-inactive-dark.svg"><img src="badges/ru-inactive-light.svg" alt="Русский" height="30"></picture></a>
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-inactive-dark.svg"><img src="badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[Webseite](https://z2ip.com/) · [Entwicklerdokumentation](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## Über Z2IP

Z2IP bietet dynamische und statische Residential-Proxys sowie Reise-eSIM-Datentarife. Wechselnde Sitzungen eignen sich für Marktforschung und Lokalisierungstests, feste IPs für länger laufende Aufgaben. Dieses SDK verwaltet dynamische Proxy-Regeln.

[Dynamische Residential-Proxys](https://z2ip.com/zh/products/dynamic-residential/) · [Statische Residential-Proxys](https://z2ip.com/zh/products/static-residential/) · [Reise-eSIM](https://z2ip.com/zh/products/esim/)

## SDK-Funktionen

- IP-Zulassungs- und Sperrlisten lesen und ändern.
- Gesperrte Domains und Regelnotizen verwalten.
- Mit dem Kunden-API-Schlüssel authentifizieren.
- Die enthaltene OpenAPI-Spezifikation als Referenz nutzen.

## Einrichtung

Repository klonen und den Einrichtungsbefehl im Stammverzeichnis ausführen. Z2IP_API_KEY mit dem Schlüssel aus der Kontoverwaltung setzen. Den Schlüssel auf dem Server aufbewahren und nicht einchecken.

[Kontoverwaltung](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## Abfragebeispiel

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API-Operationen

| Methode | Pfad | Operation |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Schreibmethoden erwarten ein Objekt gemäß openapi.json. IP-Anfragen verwenden list und ips sowie optional remark. Domain-Anfragen verwenden domain und optional remark. Bei Notizänderungen ist remark erforderlich.

IP-Stapelantworten enthalten auch bei HTTP 201 die Arrays succeeded und failed. Beide prüfen. Nach einem Timeout oder Serverfehler vor einem erneuten Schreibversuch den Zustand abfragen. Schreibvorgänge werden nicht automatisch wiederholt.

Die Standard-Basis-URL lautet https://z2ip.com/api/v1. Anfragen werden mit X-API-Key authentifiziert. Das SDK umfasst die acht dokumentierten dynamischen Regel-Endpunkte.

[OpenAPI](../openapi.json)

## Weitere SDKs

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Support

[Z2IP kontaktieren](https://z2ip.com/zh/help-center/pre-sales/)
