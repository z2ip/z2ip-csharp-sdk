<div align="center">

# Z2IP C# SDK

**Z2IP Müşteri API ile geliştirin**

Dinamik konut proxy IP listeleri ve engellenen alan adları için resmi istemci.

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-inactive-dark.svg"><img src="badges/es-inactive-light.svg" alt="Español" height="30"></picture></a>
  <a href="README.de.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/de-inactive-dark.svg"><img src="badges/de-inactive-light.svg" alt="Deutsch" height="30"></picture></a>
  <a href="README.ja.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ja-inactive-dark.svg"><img src="badges/ja-inactive-light.svg" alt="日本語" height="30"></picture></a>
  <a href="README.ko.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ko-inactive-dark.svg"><img src="badges/ko-inactive-light.svg" alt="한국어" height="30"></picture></a>
  <br>
  <a href="README.fr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/fr-inactive-dark.svg"><img src="badges/fr-inactive-light.svg" alt="Français" height="30"></picture></a>
  <a href="README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ru-inactive-dark.svg"><img src="badges/ru-inactive-light.svg" alt="Русский" height="30"></picture></a>
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-active-dark.svg"><img src="badges/tr-active-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[Web sitesi](https://z2ip.com/) · [Geliştirici belgeleri](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## Z2IP hakkında

Z2IP dinamik ve statik konut proxy’leri ile seyahat eSIM veri planları sunar. Dönen oturumlar pazar araştırması ve yerelleştirme testleri, sabit IP’ler uzun süreli işler için uygundur. Bu SDK dinamik proxy kurallarını yönetir.

[Dinamik konut proxy](https://z2ip.com/zh/products/dynamic-residential/) · [Statik konut proxy](https://z2ip.com/zh/products/static-residential/) · [Seyahat eSIM](https://z2ip.com/zh/products/esim/)

## SDK özellikleri

- IP izin ve engel listelerini okuyun ve güncelleyin.
- Engellenen alan adlarını ve kural notlarını yönetin.
- Müşteri API anahtarınızla kimlik doğrulayın.
- Dahil edilen OpenAPI belgesini kullanın.

## Kurulum

Depoyu klonlayıp kök dizinde kurulum komutunu çalıştırın. Hesap yönetimindeki anahtarı Z2IP_API_KEY ortam değişkenine yazın. Anahtarı sunucuda tutun ve kaynak koduna eklemeyin.

[Hesap yönetimi](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## Sorgu örneği

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## API işlemleri

| Yöntem | Yol | İşlem |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Yazma yöntemleri openapi.json şemasına uygun bir nesne alır. IP istekleri list ve ips, isteğe bağlı remark kullanır. Alan adı istekleri domain ve isteğe bağlı remark kullanır. Not güncellemeleri remark gerektirir.

IP toplu yanıtları HTTP 201 durumunda bile succeeded ve failed dizilerini içerir. İkisini de kontrol edin. Zaman aşımı veya sunucu hatasından sonra yazmayı yinelemeden önce durumu sorgulayın. Yazmalar otomatik tekrarlanmaz.

Varsayılan temel URL https://z2ip.com/api/v1 adresidir. Kimlik doğrulama X-API-Key ile yapılır. SDK belgelenen sekiz dinamik kural uç noktasını kapsar.

[OpenAPI](../openapi.json)

## Diğer SDK’lar

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Destek

[Z2IP ile iletişim](https://z2ip.com/zh/help-center/pre-sales/)
