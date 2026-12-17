<div align="center">

# Z2IP C# SDK

**Разработка с клиентским API Z2IP**

Официальный клиент для списков IP и заблокированных доменов динамических резидентных прокси.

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
  <a href="README.ru.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ru-active-dark.svg"><img src="badges/ru-active-light.svg" alt="Русский" height="30"></picture></a>
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-inactive-dark.svg"><img src="badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[Сайт](https://z2ip.com/) · [Документация для разработчиков](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## О Z2IP

Z2IP предлагает динамические и статические резидентные прокси и тарифы данных для туристических eSIM. Ротация сессий подходит для исследования рынка и тестов локализации, фиксированные IP — для длительных задач. SDK управляет правилами динамических прокси.

[Динамические прокси](https://z2ip.com/zh/products/dynamic-residential/) · [Статические прокси](https://z2ip.com/zh/products/static-residential/) · [Туристическая eSIM](https://z2ip.com/zh/products/esim/)

## Возможности SDK

- Просмотр и изменение списков разрешённых и заблокированных IP.
- Управление заблокированными доменами и заметками к правилам.
- Аутентификация ключом API клиента.
- Использование приложенной спецификации OpenAPI.

## Настройка

Клонируйте репозиторий и выполните команду настройки в корне. Установите Z2IP_API_KEY из раздела управления аккаунтом. Храните ключ на сервере и не добавляйте его в репозиторий.

[Управление аккаунтом](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## Пример чтения

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## Операции API

| Метод | Путь | Операция |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Методы записи принимают объект по схеме openapi.json. IP-запросы используют list и ips, поле remark необязательно. Запросы доменов используют domain и необязательное remark. Для изменения заметки требуется remark.

Ответы пакетных IP-запросов содержат succeeded и failed даже при HTTP 201. Проверьте оба массива. После тайм-аута или ошибки сервера запросите текущее состояние перед повторной записью. Запись автоматически не повторяется.

Базовый URL по умолчанию — https://z2ip.com/api/v1. Для аутентификации используется X-API-Key. SDK охватывает восемь документированных методов динамических правил.

[OpenAPI](../openapi.json)

## Другие SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Поддержка

[Связаться с Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
