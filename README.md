<div align="center">

<a href="https://payam-resan.com">
  <img src=".github/assets/logo.svg" width="64" height="64" alt="پیام رسان">
</a>

<h1>نمونه‌کدهای C# وب‌سرویس پیام رسان</h1>

اتصال به وب‌سرویس <a href="https://payam-resan.com"><b>پنل پیامکی پیام رسان</b></a> با C# و دات‌نت<br>
یک فایل قابل اجرا به‌ازای هر متد سرویس، بدون هیچ وابستگی

[![API](https://img.shields.io/badge/API-V3%20%2B%20V4-0a7cbd)](https://payam-resan.com)
[![.NET](https://img.shields.io/badge/.NET-10-512bd4)](https://dotnet.microsoft.com)
[![Dependencies](https://img.shields.io/badge/dependencies-none-2ea44f)](#شروع-سریع)
[![License](https://img.shields.io/badge/license-MIT-6e7781)](LICENSE)

<b>فارسی</b> · <a href="README.en.md">English</a>

</div>

<sub>دنبال زبان دیگری هستید؟ همین نمونه‌ها برای زبان‌های دیگر هم در
[github.com/Mojeshahr](https://github.com/Mojeshahr) هست.</sub>

---

## شروع سریع

```bash
git clone https://github.com/Mojeshahr/csharp-sms-webservice.git
cd csharp-sms-webservice

export PAYAM_RESAN_API_KEY='123456-XXXXXXXXXXXXXXX'
export PAYAM_RESAN_SENDER='30004040'

dotnet run examples/v3/account-info.cs
```

نه بسته‌ای از NuGet لازم است و نه فایل پروژه. هر نمونه یک برنامه تک‌فایلی دات‌نت
۱۰ است و فقط از `HttpClient` و `System.Text.Json` استفاده می‌کند که هر دو در خود
دات‌نت هستند.

با `account-info.cs` شروع کنید: چیزی ارسال نمی‌کند، اعتباری مصرف نمی‌کند، و اگر
جواب داد یعنی کلید و اتصال هر دو سالم‌اند.

نمونه‌های نسخه ۴ در `examples/v4/` هستند و از نشانی `uapi/v4` استفاده می‌کنند.
برای شروع همان بررسی حساب را با این فایل اجرا کنید:

```bash
dotnet run examples/v4/get-account-info.cs
```

## پیش از ارسال واقعی

یک سرور آزمایشی هست که مثل سرور عملیاتی جواب می‌دهد ولی پیامکی نمی‌فرستد و
اعتباری مصرف نمی‌کند. در نمونه‌های V3 کافی است `V3` در نشانی را با `V3SandBox`
عوض کنید؛ در V4 از `uapi/v4/sandbox` استفاده کنید. `TokenList` روی sandbox
V3 پیاده نشده است.

## متدها

<div dir="rtl">

| نمونه | متد | کار |
|---|---|---|
| [account-info.cs](examples/v3/account-info.cs) | `AccountInfo` | اعتبار و خطوط فعال |
| [send.cs](examples/v3/send.cs) | `Send` | ارسال ساده با `GET` |
| [send-bulk.cs](examples/v3/send-bulk.cs) | `SendBulk` | یک متن به چند گیرنده، با شناسه پی‌گیری |
| [send-multiple.cs](examples/v3/send-multiple.cs) | `SendMultiple` | متن جدا برای هر گیرنده |
| [token-list.cs](examples/v3/token-list.cs) | `TokenList` | فهرست قالب‌ها |
| [send-token-single.cs](examples/v3/send-token-single.cs) | `SendTokenSingle` | ارسال قالب به یک شماره |
| [send-token-single-get.cs](examples/v3/send-token-single-get.cs) | `SendTokenSingle` | همان، با `GET` |
| [send-token-single-concat-param.cs](examples/v3/send-token-single-concat-param.cs) | `SendTokenSingleConcatParam` | مقادیر قالب در رشته `p` با جداکننده نقطه‌ویرگول |
| [send-token-single-concat-param-get.cs](examples/v3/send-token-single-concat-param-get.cs) | `SendTokenSingleConcatParam` | همان، با `GET` |
| [send-token-multi.cs](examples/v3/send-token-multi.cs) | `SendTokenMulti` | یک قالب، چند گیرنده |
| [status-by-id.cs](examples/v3/status-by-id.cs) | `StatusById` | وضعیت با شناسه سامانه |
| [status-by-user-trace-id.cs](examples/v3/status-by-user-trace-id.cs) | `StatusByUserTraceId` | وضعیت با شناسه خودتان |
| [get-inbox.cs](examples/v3/get-inbox.cs) | `GetInbox` | پیامک‌های رسیده |

</div>

### نسخه ۴

نسخه ۴ علاوه بر ارسال و گزارش وضعیت، کمپین، دفترچه تلفن و OTP صوتی را هم پوشش
می‌دهد. همه نمونه‌ها از هدر `source-app: fsc-csharp` استفاده می‌کنند.

<div dir="rtl">

| گروه | نمونه‌ها |
|---|---|
| حساب و پیام‌های ورودی | [get-account-info.cs](examples/v4/get-account-info.cs)، [get-inbox.cs](examples/v4/get-inbox.cs)، [get-token.cs](examples/v4/get-token.cs) |
| ارسال | [send.cs](examples/v4/send.cs)، [send-bulk.cs](examples/v4/send-bulk.cs)، [send-multiple.cs](examples/v4/send-multiple.cs) |
| OTP و قالب | [send-otp.cs](examples/v4/send-otp.cs)، [send-voice-otp.cs](examples/v4/send-voice-otp.cs)، [send-token-single.cs](examples/v4/send-token-single.cs)، [send-token-multi.cs](examples/v4/send-token-multi.cs) |
| وضعیت | [status-by-id.cs](examples/v4/status-by-id.cs)، [status-by-user-trace-id.cs](examples/v4/status-by-user-trace-id.cs) |
| کمپین | [campaign-draft.cs](examples/v4/campaign-draft.cs)، [campaign-submit.cs](examples/v4/campaign-submit.cs)، [campaign-get.cs](examples/v4/campaign-get.cs)، [campaign-search.cs](examples/v4/campaign-search.cs)، [campaign-recipients.cs](examples/v4/campaign-recipients.cs)، [campaign-draft-finalize.cs](examples/v4/campaign-draft-finalize.cs) |
| دفترچه تلفن | [phonebook-groups.cs](examples/v4/phonebook-groups.cs)، [phonebook-group.cs](examples/v4/phonebook-group.cs)، [phonebook-group-with-contacts.cs](examples/v4/phonebook-group-with-contacts.cs)، [phonebook-contacts.cs](examples/v4/phonebook-contacts.cs)، [phonebook-contacts-remove.cs](examples/v4/phonebook-contacts-remove.cs) |

</div>

## اگر دات‌نت شما قدیمی‌تر است

اجرای تک‌فایلی از دات‌نت ۱۰ به بعد هست. روی نسخه‌های قدیمی‌تر، بدنه هر نمونه را
داخل پروژه خودتان بگذارید؛ کدش بدون تغییر کار می‌کند، چون هیچ چیزی جز کتابخانه
استاندارد لازم ندارد.

## استفاده در پروژه خودتان

نمونه‌ها عمداً به هیچ چیز این مخزن وابسته نیستند، پس کپی‌کردن بدنه فایل داخل
سرویس خودتان کافی است. اگر ترجیح می‌دهید با کلاس‌های نوع‌دار کار کنید به‌جای
`JsonNode`، فقط بخش خواندن پاسخ را عوض کنید؛ شکل درخواست همان است:

```csharp
public record SendResult(long Id, long? UserTraceId);
public record SendResponse(bool Success, int? ErrorCode, string? Error, SendResult[]? Result);
```

یک بسته نصب‌شدنی NuGet هم در برنامه هست و در مخزن جداگانه‌ای منتشر می‌شود.

## چند نکته که وقت‌تان را می‌خرد

**متد `EnsureSuccessStatusCode` اینجا چیزی ثابت نمی‌کند.** سرویس همیشه `200`
برمی‌گرداند، حتی وقتی کلید اشتباه است. تصمیم را از فیلد `Success` بگیرید. هر
نمونه اینجا همین کار را می‌کند.

**بدنه را با `JsonObject` بسازید، نه با نوع بی‌نام.** برنامه تک‌فایلی دات‌نت ۱۰
سریال‌سازی مبتنی بر reflection را خاموش می‌کند، پس `PostAsJsonAsync` با یک نوع
بی‌نام در زمان اجرا می‌شکند، نه هنگام کامپایل.

**شماره گیرنده صفر ابتدایی ندارد.** یعنی `9121112222` یا با کد کشور
`989121112222`. شماره‌ای که با `9` یا `989` شروع نشود کد خطای `13` می‌گیرد.

**متن را دوباره encode نکنید.** در `send.cs` کلاس `FormUrlEncodedContent` خودش
یک بار این کار را می‌کند. اگر پیش از آن هم `UrlEncode` کنید، پیامک با نویسه‌های
`%D8` به گوشی می‌رسد.

**برای هر گیرنده یک `UserTraceId` یکتا بفرستید.** بعد از یک timeout، این تنها
راه فهمیدن این است که پیامک ثبت شده یا نه.

## امنیت کلید

کلید یک راز است. در مخزن کد، در جاوااسکریپت مرورگر و در بسته اپلیکیشن موبایل
نباید قرار بگیرد. جای آن متغیر محیطی است، همان‌طور که همه نمونه‌ها می‌خوانندش.

اگر کلیدی لو رفت، از پنل یکی تازه بسازید. کلید حذف‌شده برنمی‌گردد.

## ساختار

<div dir="rtl">

| مسیر | چه چیزی دارد |
|---|---|
| `examples/v3/` | یک نمونه مستقل به‌ازای هر عملیات سرویس |
| `examples/v4/` | نمونه‌های مستقل API نسخه ۴، شامل کمپین و دفترچه تلفن |
| `.env.example` | نمونه متغیرهای محیطی |

</div>

عدد `v3` در مسیر عمدی است. نسخه تازه سرویس یعنی پوشه `examples/v<n>/` تازه، و
پوشه موجود دست‌نخورده می‌ماند.

## مستندات و پشتیبانی

راهنمای کامل وب‌سرویس در [docs.payam-resan.com](https://docs.payam-resan.com)
است. توصیف ماشین‌خوان OpenAPI هم در
[sms-webservice-spec](https://github.com/Mojeshahr/sms-webservice-spec).

سؤال یا خطایی هست؟ [issue باز کنید](https://github.com/Mojeshahr/csharp-sms-webservice/issues)
یا با [پشتیبانی](https://payam-resan.com) تماس بگیرید.

## مجوز

منتشرشده با مجوز MIT. متن کامل در [`LICENSE`](LICENSE).

<br>
<div align="center">
  <sub>
    <img src=".github/assets/logo.svg" width="16" height="16" alt="" align="top">
    &nbsp;<b>پنل پیامکی پیام رسان - موج شهر</b>&nbsp;
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset=".github/assets/mojeshahr-dark.svg">
      <img src=".github/assets/mojeshahr-light.svg" width="16" height="16" alt="" align="top">
    </picture>
  </sub>
  <br>
  <sub>
    <a href="https://payam-resan.com">payam-resan.com</a>
    &nbsp;·&nbsp;
    <a href="https://mojeshahr.ir">mojeshahr.ir</a>
  </sub>
</div>
