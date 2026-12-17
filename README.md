# z2ip-csharp-sdk

Csharp client for the Z2IP customer API. Manage dynamic residential proxy IP lists and blocked domains.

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
