<div align="center">

# Z2IP C# SDK

**Développez avec l’API client Z2IP**

Client officiel pour les listes IP et les domaines bloqués des proxys résidentiels dynamiques.

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-inactive-dark.svg"><img src="badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/de-inactive-dark.svg"><img src="badges/de-inactive-light.svg" alt="Deutsch" height="30"></picture></a>
  <a href="README.ja.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ja-inactive-dark.svg"><img src="badges/ja-inactive-light.svg" alt="日本語" height="30"></picture></a>
  <a href="README.ko.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ko-inactive-dark.svg"><img src="badges/ko-inactive-light.svg" alt="한국어" height="30"></picture></a>
  <br>
  <a href="README.fr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/fr-active-dark.svg"><img src="badges/fr-active-light.svg" alt="Français" height="30"></picture></a>
  <a href="README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ru-inactive-dark.svg"><img src="badges/ru-inactive-light.svg" alt="Русский" height="30"></picture></a>
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-inactive-dark.svg"><img src="badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[Site officiel](https://z2ip.com/) · [Documentation développeur](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## À propos de Z2IP

Z2IP propose des proxys résidentiels dynamiques et statiques ainsi que des forfaits eSIM de voyage. Les sessions tournantes conviennent aux études de marché et aux tests de localisation, les IP fixes aux tâches de longue durée. Ce SDK gère les règles des proxys dynamiques.

[Proxy résidentiel dynamique](https://z2ip.com/zh/products/dynamic-residential/) · [Proxy résidentiel statique](https://z2ip.com/zh/products/static-residential/) · [eSIM de voyage](https://z2ip.com/zh/products/esim/)

## Fonctions du SDK

- Consulter et modifier les listes IP autorisées et bloquées.
- Gérer les domaines bloqués et les notes des règles.
- S’authentifier avec la clé API du compte.
- Consulter la spécification OpenAPI fournie.

## Configuration

Clonez le dépôt et exécutez la commande de configuration à sa racine. Définissez Z2IP_API_KEY avec la clé de Gestion du compte. Conservez-la sur le serveur, hors du dépôt.

[Gestion du compte](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## Exemple de lecture

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## Opérations API

| Méthode | Chemin | Opération |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Les méthodes d’écriture acceptent un objet conforme à openapi.json. Les requêtes IP utilisent list et ips, avec remark facultatif. Les requêtes de domaine utilisent domain et remark facultatif. La mise à jour d’une note exige remark.

Les réponses par lots IP contiennent succeeded et failed même avec HTTP 201. Vérifiez les deux tableaux. Après un délai dépassé ou une erreur serveur, consultez l’état avant de réessayer une écriture. Les écritures ne sont pas relancées automatiquement.

L’URL de base est https://z2ip.com/api/v1 par défaut. L’authentification utilise X-API-Key. Ce SDK couvre les huit points de terminaison documentés des règles dynamiques.

[OpenAPI](../openapi.json)

## Autres SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Assistance

[Contacter Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
