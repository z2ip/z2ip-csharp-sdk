<div align="center">

# Z2IP C# SDK

**使用 Z2IP 客户 API 进行开发**

动态住宅代理 IP 名单与屏蔽域名的官方客户端。

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-active-dark.svg"><img src="badges/zh-CN-active-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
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

[官网](https://z2ip.com/) · [开发者文档](https://z2ip.com/console/developers?lang=zh) · [GitHub](https://github.com/z2ip)

</div>

## 关于 Z2IP

Z2IP 提供动态住宅代理、静态住宅代理和旅行 eSIM 流量套餐。轮换会话适用于市场调研和本地化测试，固定住宅 IP 适用于需要长期保持出口的任务。本 SDK 用于管理动态代理规则。

[动态住宅代理](https://z2ip.com/zh/products/dynamic-residential/) · [静态住宅代理](https://z2ip.com/zh/products/static-residential/) · [旅行 eSIM](https://z2ip.com/zh/products/esim/)

## SDK 功能

- 查询和更新 IP 白名单及黑名单。
- 管理屏蔽域名和规则备注。
- 使用客户 API 密钥认证。
- 通过附带的 OpenAPI 规范查阅接口细节。

## 安装与配置

克隆仓库，在仓库根目录运行安装命令。将账户管理中的 API 密钥设置为环境变量 Z2IP_API_KEY。请将密钥保存在服务端，避免提交到代码仓库。

[账户管理](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## 查询示例

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API 接口

| 方法 | 路径 | 操作 |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

写入方法接收符合 openapi.json 定义的对象。IP 请求包含 list 和 ips，可选 remark。域名请求包含 domain，可选 remark。更新备注时必须提供 remark。

IP 批量响应即使返回 HTTP 201，也可能同时包含 succeeded 和 failed。请检查两个数组。超时或服务器报错后，先查询当前状态再重试写入。SDK 不会自动重试写入。

默认基础地址为 https://z2ip.com/api/v1，请求通过 X-API-Key 认证。本 SDK 包含文档中列出的 8 个动态规则接口。

[OpenAPI](../openapi.json)

## 其他语言 SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## 支持

[联系 Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
