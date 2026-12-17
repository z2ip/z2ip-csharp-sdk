<div align="center">

# Z2IP C# SDK

**Z2IP 顧客 API で開発する**

動的住宅プロキシの IP リストとブロック対象ドメインを管理する公式クライアント。

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-inactive-dark.svg"><img src="badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/de-inactive-dark.svg"><img src="badges/de-inactive-light.svg" alt="Deutsch" height="30"></picture></a>
  <a href="README.ja.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ja-active-dark.svg"><img src="badges/ja-active-light.svg" alt="日本語" height="30"></picture></a>
  <a href="README.ko.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ko-inactive-dark.svg"><img src="badges/ko-inactive-light.svg" alt="한국어" height="30"></picture></a>
  <br>
  <a href="README.fr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/fr-inactive-dark.svg"><img src="badges/fr-inactive-light.svg" alt="Français" height="30"></picture></a>
  <a href="README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ru-inactive-dark.svg"><img src="badges/ru-inactive-light.svg" alt="Русский" height="30"></picture></a>
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-inactive-dark.svg"><img src="badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[公式サイト](https://z2ip.com/) · [開発者ドキュメント](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## Z2IP について

Z2IP は動的・静的住宅プロキシと旅行用 eSIM データプランを提供します。ローテーションセッションは市場調査やローカライズテストに、固定 IP は長期的な作業に適しています。この SDK は動的プロキシのルール管理 API を扱います。

[動的住宅プロキシ](https://z2ip.com/zh/products/dynamic-residential/) · [静的住宅プロキシ](https://z2ip.com/zh/products/static-residential/) · [旅行用 eSIM](https://z2ip.com/zh/products/esim/)

## SDK の機能

- IP 許可リストと拒否リストを取得・更新します。
- ブロック対象ドメインとルールのメモを管理します。
- 顧客 API キーで認証します。
- 付属の OpenAPI 仕様を連携の参考にできます。

## セットアップ

リポジトリをクローンし、ルートでセットアップコマンドを実行します。アカウント管理の API キーを環境変数 Z2IP_API_KEY に設定してください。キーはサーバーに保管し、コードに含めないでください。

[アカウント管理](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## 照会例

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API 操作

| メソッド | パス | 操作 |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

書き込みメソッドには openapi.json に従うオブジェクトを渡します。IP リクエストは list と ips、および任意の remark を使います。ドメインは domain と任意の remark を使います。メモ更新には remark が必要です。

IP 一括処理では HTTP 201 でも succeeded と failed の両配列を確認してください。タイムアウトやサーバーエラー後は状態を照会してから書き込みを再試行します。書き込みは自動再試行されません。

既定のベース URL は https://z2ip.com/api/v1 です。X-API-Key で認証します。文書化された 8 つの動的ルール API に対応しています。

[OpenAPI](../openapi.json)

## 他の SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## サポート

[Z2IP に問い合わせる](https://z2ip.com/zh/help-center/pre-sales/)
