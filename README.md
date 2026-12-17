<div align="center">

  <h1>Z2IP C# SDK</h1>
  <p><strong>Build with the Z2IP Customer API</strong></p>
  <p>Official C# client for dynamic residential proxy IP lists and blocked domains.</p>
  <p><a href="https://z2ip.com/">Website</a> · <a href="https://z2ip.com/console/developers?lang=en">Developer documentation</a> · <a href="https://github.com/z2ip">GitHub</a></p>
<p align="center">
  <a href="README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/en-active-dark.svg"><img src="readme/badges/en-active-light.svg" alt="English" height="30"></picture></a>
  <a href="readme/README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/zh-CN-inactive-dark.svg"><img src="readme/badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="readme/README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/zh-TW-inactive-dark.svg"><img src="readme/badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="readme/README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/es-inactive-dark.svg"><img src="readme/badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="readme/README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/de-inactive-dark.svg"><img src="readme/badges/de-inactive-light.svg" alt="Deutsch" height="30"></picture></a>
  <a href="readme/README.ja.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/ja-inactive-dark.svg"><img src="readme/badges/ja-inactive-light.svg" alt="日本語" height="30"></picture></a>
  <a href="readme/README.ko.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/ko-inactive-dark.svg"><img src="readme/badges/ko-inactive-light.svg" alt="한국어" height="30"></picture></a>
  <br>
  <a href="readme/README.fr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/fr-inactive-dark.svg"><img src="readme/badges/fr-inactive-light.svg" alt="Français" height="30"></picture></a>
  <a href="readme/README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/ru-inactive-dark.svg"><img src="readme/badges/ru-inactive-light.svg" alt="Русский" height="30"></picture></a>
  <a href="readme/README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/tr-inactive-dark.svg"><img src="readme/badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="readme/README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/pt-BR-inactive-dark.svg"><img src="readme/badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="readme/README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/uk-inactive-dark.svg"><img src="readme/badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="readme/README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="readme/badges/ar-inactive-dark.svg"><img src="readme/badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>
</div>

## About Z2IP

[Z2IP](https://z2ip.com/) provides dynamic and static residential proxies and travel eSIM data plans. Choose rotating sessions for market research and localization testing, or fixed residential IPs for long-running tasks. This SDK covers the documented dynamic proxy rule management API.

Explore [Dynamic Residential](https://z2ip.com/zh/products/dynamic-residential/) · [Static Residential](https://z2ip.com/zh/products/static-residential/) · [Travel eSIM](https://z2ip.com/zh/products/esim/).

## SDK features

- Read and update IP allowlists and blocklists.
- Manage blocked domains and rule remarks.
- Authenticate with your customer API key.
- Use the included [OpenAPI specification](./openapi.json) for integration reference.

## Setup

Clone this repository and use the source package. Set `Z2IP_API_KEY` in your environment with the key from [Account management](https://z2ip.com/console/account). Keep the key on your server and out of source control. The key uses the permissions of your customer account.

Build with `dotnet build` using the .NET 8 SDK and reference the project from your application.

## Read example

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API operations

| Method | Path | Operation |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Write methods accept a JSON-shaped object with the fields defined in [openapi.json](./openapi.json). IP requests use `list` and `ips`, with an optional `remark`. Domain requests use `domain` and an optional `remark`. Remark updates require `remark`. See the OpenAPI schemas for constraints and response shapes.

IP batch responses contain both `succeeded` and `failed` arrays, even on HTTP 201. Inspect both. After a timeout or server error, query the current state before retrying a write. Writes are not automatically retried.

The default API base URL is `https://z2ip.com/api/v1`. Requests authenticate with the `X-API-Key` header. This SDK covers the eight documented dynamic rule endpoints.

## More SDKs

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Support

Visit the [developer documentation](https://z2ip.com/console/developers?lang=en) for authentication and response details, or [contact Z2IP](https://z2ip.com/zh/help-center/pre-sales/).
