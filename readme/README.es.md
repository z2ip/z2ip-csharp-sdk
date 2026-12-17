<div align="center">

# Z2IP C# SDK

**Desarrolla con la API de clientes de Z2IP**

Cliente oficial para listas de IP y dominios bloqueados de proxies residenciales dinámicos.

<p align="center">
  <a href="../README.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/en-inactive-dark.svg"><img src="badges/en-inactive-light.svg" alt="English" height="30"></picture></a>
  <a href="README.zh-CN.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-CN-inactive-dark.svg"><img src="badges/zh-CN-inactive-light.svg" alt="简体中文" height="30"></picture></a>
  <a href="README.zh-TW.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/zh-TW-inactive-dark.svg"><img src="badges/zh-TW-inactive-light.svg" alt="繁體中文" height="30"></picture></a>
  <a href="README.es.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/es-active-dark.svg"><img src="badges/es-active-light.svg" alt="Español" height="30"></picture></a>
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

[Sitio web](https://z2ip.com/) · [Documentación para desarrolladores](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## Acerca de Z2IP

Z2IP ofrece proxies residenciales dinámicos y estáticos y planes de datos eSIM para viajes. Las sesiones rotativas sirven para estudios de mercado y pruebas de localización; las IP fijas sirven para tareas prolongadas. Este SDK gestiona reglas de proxies dinámicos.

[Residencial dinámico](https://z2ip.com/zh/products/dynamic-residential/) · [Residencial estático](https://z2ip.com/zh/products/static-residential/) · [eSIM de viaje](https://z2ip.com/zh/products/esim/)

## Funciones del SDK

- Consulta y actualiza listas de IP permitidas y bloqueadas.
- Gestiona dominios bloqueados y notas de reglas.
- Autentícate con tu clave API de cliente.
- Consulta la especificación OpenAPI incluida.

## Configuración

Clona el repositorio y ejecuta el comando de configuración desde la raíz. Define Z2IP_API_KEY en tu entorno con la clave de Gestión de cuenta. Guarda la clave en el servidor y fuera del control de versiones.

[Gestión de cuenta](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## Ejemplo de consulta

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## Operaciones de la API

| Método | Ruta | Operación |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Los métodos de escritura reciben un objeto según openapi.json. Las solicitudes de IP usan list e ips, con remark opcional. Las de dominio usan domain y remark opcional. Para actualizar notas se requiere remark.

Las respuestas por lotes de IP incluyen succeeded y failed incluso con HTTP 201. Revisa ambos. Tras un tiempo de espera o error del servidor, consulta el estado antes de reintentar una escritura. Las escrituras no se reintentan automáticamente.

La URL base predeterminada es https://z2ip.com/api/v1. Las solicitudes usan X-API-Key. Este SDK cubre los ocho endpoints documentados de reglas dinámicas.

[OpenAPI](../openapi.json)

## Más SDK

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Soporte

[Contactar con Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
