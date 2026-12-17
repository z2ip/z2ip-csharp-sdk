<div align="center">

# Z2IP C# SDK

**Z2IP 고객 API로 개발하기**

동적 주거용 프록시 IP 목록과 차단 도메인을 관리하는 공식 클라이언트입니다.

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-inactive-dark.svg"><img src="badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/de-inactive-dark.svg"><img src="badges/de-inactive-light.svg" alt="Deutsch" height="30"></picture></a>
  <a href="README.ja.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ja-inactive-dark.svg"><img src="badges/ja-inactive-light.svg" alt="日本語" height="30"></picture></a>
  <a href="README.ko.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ko-active-dark.svg"><img src="badges/ko-active-light.svg" alt="한국어" height="30"></picture></a>
  <br>
  <a href="README.fr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/fr-inactive-dark.svg"><img src="badges/fr-inactive-light.svg" alt="Français" height="30"></picture></a>
  <a href="README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ru-inactive-dark.svg"><img src="badges/ru-inactive-light.svg" alt="Русский" height="30"></picture></a>
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-inactive-dark.svg"><img src="badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[웹사이트](https://z2ip.com/) · [개발자 문서](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## Z2IP 소개

Z2IP는 동적 및 정적 주거용 프록시와 여행용 eSIM 데이터 요금제를 제공합니다. 순환 세션은 시장 조사와 현지화 테스트에, 고정 IP는 장기 작업에 적합합니다. 이 SDK는 동적 프록시 규칙 관리 API를 지원합니다.

[동적 주거용 프록시](https://z2ip.com/zh/products/dynamic-residential/) · [정적 주거용 프록시](https://z2ip.com/zh/products/static-residential/) · [여행용 eSIM](https://z2ip.com/zh/products/esim/)

## SDK 기능

- IP 허용 및 차단 목록을 조회하고 수정합니다.
- 차단 도메인과 규칙 메모를 관리합니다.
- 고객 API 키로 인증합니다.
- 포함된 OpenAPI 명세를 연동에 활용합니다.

## 설정

저장소를 복제하고 루트에서 설정 명령을 실행하세요. 계정 관리의 API 키를 환경 변수 Z2IP_API_KEY에 설정하세요. 키는 서버에 보관하고 소스 관리에 포함하지 마세요.

[계정 관리](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## 조회 예제

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API 작업

| 메서드 | 경로 | 작업 |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

쓰기 메서드는 openapi.json에 맞는 객체를 받습니다. IP 요청은 list와 ips, 선택적 remark를 사용합니다. 도메인 요청은 domain과 선택적 remark를 사용합니다. 메모 수정에는 remark가 필요합니다.

IP 일괄 응답은 HTTP 201이어도 succeeded와 failed 배열을 포함합니다. 둘 다 확인하세요. 시간 초과나 서버 오류 후에는 상태를 조회한 다음 쓰기를 재시도하세요. 쓰기는 자동 재시도되지 않습니다.

기본 URL은 https://z2ip.com/api/v1입니다. X-API-Key로 인증합니다. 문서화된 동적 규칙 엔드포인트 8개를 지원합니다.

[OpenAPI](../openapi.json)

## 다른 SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## 지원

[Z2IP 문의](https://z2ip.com/zh/help-center/pre-sales/)
