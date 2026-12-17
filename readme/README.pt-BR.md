<div align="center">

# Z2IP C# SDK

**Desenvolva com a API de clientes Z2IP**

Cliente oficial para listas de IP e domínios bloqueados de proxies residenciais dinâmicos.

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
  <a href="README.tr.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/tr-inactive-dark.svg"><img src="badges/tr-inactive-light.svg" alt="Türkçe" height="30"></picture></a>
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-active-dark.svg"><img src="badges/pt-BR-active-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-inactive-dark.svg"><img src="badges/ar-inactive-light.svg" alt="العربية" height="30"></picture></a>
</p>

[Site](https://z2ip.com/) · [Documentação para desenvolvedores](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## Sobre a Z2IP

A Z2IP oferece proxies residenciais dinâmicos e estáticos e planos de dados eSIM para viagens. Sessões rotativas atendem a pesquisas de mercado e testes de localização, enquanto IPs fixos servem a tarefas prolongadas. Este SDK gerencia regras de proxies dinâmicos.

[Proxy residencial dinâmico](https://z2ip.com/zh/products/dynamic-residential/) · [Proxy residencial estático](https://z2ip.com/zh/products/static-residential/) · [eSIM de viagem](https://z2ip.com/zh/products/esim/)

## Recursos do SDK

- Consulte e atualize listas de IPs permitidos e bloqueados.
- Gerencie domínios bloqueados e notas de regras.
- Autentique com sua chave de API de cliente.
- Consulte a especificação OpenAPI incluída.

## Configuração

Clone o repositório e execute o comando de configuração na raiz. Defina Z2IP_API_KEY com a chave de Gerenciamento de conta. Mantenha a chave no servidor, fora do controle de versão.

[Gerenciamento de conta](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## Exemplo de consulta

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## Operações da API

| Método | Caminho | Operação |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

Os métodos de escrita recebem um objeto conforme openapi.json. Solicitações de IP usam list e ips, com remark opcional. Solicitações de domínio usam domain e remark opcional. Atualizações de notas exigem remark.

Respostas em lote de IP incluem succeeded e failed mesmo com HTTP 201. Verifique ambos. Após um tempo limite ou erro do servidor, consulte o estado antes de repetir uma escrita. Escritas não são repetidas automaticamente.

A URL base padrão é https://z2ip.com/api/v1. A autenticação usa X-API-Key. Este SDK cobre os oito endpoints documentados de regras dinâmicas.

[OpenAPI](../openapi.json)

## Outros SDKs

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## Suporte

[Contatar a Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
