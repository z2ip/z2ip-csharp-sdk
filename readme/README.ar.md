<div align="center">

# Z2IP C# SDK

**التطوير باستخدام واجهة Z2IP للعملاء**

عميل رسمي لقوائم عناوين IP والنطاقات المحظورة في الوكلاء السكنيين الديناميكيين.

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
  <a href="README.pt-BR.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/pt-BR-inactive-dark.svg"><img src="badges/pt-BR-inactive-light.svg" alt="Português (Brasil)" height="30"></picture></a>
  <a href="README.uk.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/uk-inactive-dark.svg"><img src="badges/uk-inactive-light.svg" alt="Українська" height="30"></picture></a>
  <a href="README.ar.md"><picture><source media="(prefers-color-scheme: dark)" srcset="badges/ar-active-dark.svg"><img src="badges/ar-active-light.svg" alt="العربية" height="30"></picture></a>
</p>

[الموقع](https://z2ip.com/) · [وثائق المطورين](https://z2ip.com/console/developers?lang=en) · [GitHub](https://github.com/z2ip)

</div>

## نبذة عن Z2IP

توفر Z2IP وكلاء سكنيين ديناميكيين وثابتين وخطط بيانات eSIM للسفر. تناسب الجلسات المتناوبة أبحاث السوق واختبارات التوطين، بينما تناسب العناوين الثابتة المهام الطويلة. تدير هذه الحزمة قواعد الوكيل الديناميكي.

[وكيل سكني ديناميكي](https://z2ip.com/zh/products/dynamic-residential/) · [وكيل سكني ثابت](https://z2ip.com/zh/products/static-residential/) · [eSIM للسفر](https://z2ip.com/zh/products/esim/)

## ميزات الحزمة

- قراءة قوائم عناوين IP المسموحة والمحظورة وتحديثها.
- إدارة النطاقات المحظورة وملاحظات القواعد.
- المصادقة بمفتاح API الخاص بالعميل.
- استخدام مواصفات OpenAPI المرفقة مرجعًا للتكامل.

## الإعداد

استنسخ المستودع وشغّل أمر الإعداد من مجلده الرئيسي. اضبط Z2IP_API_KEY بمفتاح من إدارة الحساب. احتفظ بالمفتاح على الخادم وخارج مستودع الشيفرة.

[إدارة الحساب](https://z2ip.com/console/account)

```sh
git clone https://github.com/z2ip/z2ip-csharp-sdk.git
cd z2ip-csharp-sdk
dotnet build
```

## مثال للقراءة

```csharp
using Z2ip;
using var client = new Z2ipClient(Environment.GetEnvironmentVariable("Z2IP_API_KEY")!);
Console.WriteLine(await client.ListIpRulesAsync());
```

## عمليات API

| الطريقة | المسار | العملية |
| --- | --- | --- |
| GET | `/resources/dynamic/ip-lists` | `listIpRules` |
| POST | `/resources/dynamic/ip-lists/add` | `addIpRules` |
| POST | `/resources/dynamic/ip-lists/delete` | `deleteIpRules` |
| GET | `/resources/dynamic/blocked-domains` | `listBlockedDomains` |
| POST | `/resources/dynamic/blocked-domains/add` | `addBlockedDomain` |
| POST | `/resources/dynamic/blocked-domains/delete` | `deleteBlockedDomain` |
| PATCH | `/resources/dynamic/ip-lists/remark` | `updateIpRemark` |
| PATCH | `/resources/dynamic/blocked-domains/remark` | `updateDomainRemark` |

تقبل طرق الكتابة كائنًا وفق مخطط openapi.json. تستخدم طلبات IP الحقلين list وips والحقل الاختياري remark. تستخدم طلبات النطاق domain وremark اختياريًا. يتطلب تحديث الملاحظات الحقل remark.

تحتوي استجابات دفعات IP على succeeded وfailed حتى مع HTTP 201. تحقق من كليهما. بعد انتهاء المهلة أو خطأ الخادم، تحقق من الحالة قبل إعادة محاولة الكتابة. لا تعاد الكتابة تلقائيًا.

عنوان الأساس الافتراضي هو https://z2ip.com/api/v1. تستخدم المصادقة X-API-Key. تغطي الحزمة نقاط قواعد الوكيل الديناميكي الثماني الموثقة.

[OpenAPI](../openapi.json)

## حزم SDK الأخرى

[Python](https://github.com/z2ip/z2ip-python-sdk) · [JavaScript](https://github.com/z2ip/z2ip-javascript-sdk) · [TypeScript](https://github.com/z2ip/z2ip-typescript-sdk) · [Go](https://github.com/z2ip/z2ip-go-sdk) · [Java](https://github.com/z2ip/z2ip-java-sdk) · [PHP](https://github.com/z2ip/z2ip-php-sdk) · [C#](https://github.com/z2ip/z2ip-csharp-sdk) · [Ruby](https://github.com/z2ip/z2ip-ruby-sdk)

## الدعم

[التواصل مع Z2IP](https://z2ip.com/zh/help-center/pre-sales/)
