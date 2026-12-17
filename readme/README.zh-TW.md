<div align="center">

# Z2IP C# SDK

**使用 Z2IP 客戶 API 開發**

動態住宅代理 IP 名單與封鎖網域的官方用戶端。

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-active-dark.svg"><img src="badges/zh-TW-active-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-inactive-dark.svg"><img src="badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/de-inactive-dark.svg"><img src="badges/de-inactive-light.svg" alt="Deutsch" height="30"></picture></a>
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

[官網](https://z2ip.com/) · [開發者文件](https://z2ip.com/console/developers?lang=zh) · [GitHub](https://github.com/z2ip)

</div>

## 關於 Z2IP

Z2IP 提供動態住宅代理、靜態住宅代理和旅行 eSIM 流量方案。輪替工作階段適合市場調查與在地化測試，固定住宅 IP 適合需要長期維持出口的工作。本 SDK 用於管理動態代理規則。

[動態住宅代理](https://z2ip.com/zh/products/dynamic-residential/) · [靜態住宅代理](https://z2ip.com/zh/products/static-residential/) · [旅行 eSIM](https://z2ip.com/zh/products/esim/)

## SDK 功能

- 查詢及更新 IP 白名單與黑名單。
- 管理封鎖網域及規則備註。
- 使用客戶 API 金鑰驗證。
- 透過附帶的 OpenAPI 規格查閱介面細節。

## 安裝與設定

複製儲存庫後，在根目錄執行安裝指令。將帳戶管理中的 API 金鑰設為環境變數 Z2IP_API_KEY。請將金鑰保存在伺服器，避免提交至程式碼儲存庫。

[帳戶管理](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## 查詢範例

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API 介面

| 方法 | 路徑 | 操作 |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

寫入方法接收符合 openapi.json 定義的物件。IP 請求包含 list 和 ips，可選填 remark。網域請求包含 domain，可選填 remark。更新備註時必須提供 remark。

IP 批次回應即使傳回 HTTP 201，也可能包含 succeeded 和 failed，請檢查兩個陣列。逾時或伺服器出錯後，先查詢目前狀態再重試寫入。SDK 不會自動重試寫入。

預設基礎網址為 https://z2ip.com/api/v1，請求使用 X-API-Key 驗證。本 SDK 包含文件列出的 8 個動態規則介面。

[OpenAPI](../openapi.json)

## 其他語言 SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## 支援

[聯絡 Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
