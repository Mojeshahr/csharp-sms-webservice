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

## متدهای نسخه ۳

<div dir="rtl">

| نمونه | متد سرویس | کار |
|---|---|---|
| [account-info.cs](examples/v3/account-info.cs) | `AccountInfo` | اعتبار و خطوط فعال |
| [send.cs](examples/v3/send.cs) | `Send` | یک متن به یک یا چند شماره، با GET |
| [send-bulk.cs](examples/v3/send-bulk.cs) | `SendBulk` | یک متن به چند گیرنده، با شناسه پی‌گیری |
| [send-multiple.cs](examples/v3/send-multiple.cs) | `SendMultiple` | متن متفاوت برای هر گیرنده |
| [send-token-single.cs](examples/v3/send-token-single.cs) | `SendTokenSingle` | ارسال قالب به یک شماره |
| [send-token-single-get.cs](examples/v3/send-token-single-get.cs) | `SendTokenSingle` | همان، با GET |
| [send-token-single-concat-param.cs](examples/v3/send-token-single-concat-param.cs) | `SendTokenSingleConcatParam` | ارسال قالب با پارامترها در یک رشته |
| [send-token-single-concat-param-get.cs](examples/v3/send-token-single-concat-param-get.cs) | `SendTokenSingleConcatParam` | همان، با GET |
| [send-token-multi.cs](examples/v3/send-token-multi.cs) | `SendTokenMulti` | یک قالب، چند گیرنده |
| [token-list.cs](examples/v3/token-list.cs) | `TokenList` | فهرست قالب‌ها و وضعیت تأییدشان |
| [status-by-id.cs](examples/v3/status-by-id.cs) | `StatusById` | وضعیت با شناسه سامانه |
| [status-by-user-trace-id.cs](examples/v3/status-by-user-trace-id.cs) | `StatusByUserTraceId` | وضعیت با شناسه خودتان |
| [get-inbox.cs](examples/v3/get-inbox.cs) | `GetInbox` | پیامک‌های رسیده به خطوط شما |

</div>

هر نسخه جدول مستقل خود را دارد تا مسیر و قرارداد API با نسخه دیگر اشتباه نشود.

## متدهای نسخه ۴

<div dir="rtl">

| نمونه | روش HTTP و مسیر | کار |
|---|---|---|
| [get-account-info.cs](examples/v4/get-account-info.cs) | `POST /GetAccountInfo` | اعتبار و خطوط مجاز |
| [send.cs](examples/v4/send.cs) | `POST /Send` | یک متن به گیرندگان با شناسه پی‌گیری |
| [send-bulk.cs](examples/v4/send-bulk.cs) | `POST /SendBulk` | یک متن به چند گیرنده |
| [send-multiple.cs](examples/v4/send-multiple.cs) | `POST /SendMultiple` | متن متفاوت برای هر گیرنده |
| [send-otp.cs](examples/v4/send-otp.cs) | `POST /SendOtp` | کد پیامکی ۴ تا ۸ رقمی بدون قالب اختصاصی |
| [send-voice-otp.cs](examples/v4/send-voice-otp.cs) | `POST /SendVoiceOtp` | کد ۴ تا ۸ رقمی با تماس صوتی |
| [send-token-multi.cs](examples/v4/send-token-multi.cs) | `POST /SendTokenMulti` | یک قالب تأییدشده برای چند گیرنده |
| [send-token-single.cs](examples/v4/send-token-single.cs) | `POST /SendTokenSingle` | قالب با پارامترهای جداگانه |
| [send-token-single-get.cs](examples/v4/send-token-single-get.cs) | `GET /SendTokenSingle` | همان، با پارامترهای نشانی |
| [send-token-single-concat-param.cs](examples/v4/send-token-single-concat-param.cs) | `POST /SendTokenSingleConcatParam` | قالب با پارامترهای جداشده با نقطه‌ویرگول |
| [send-token-single-concat-param-get.cs](examples/v4/send-token-single-concat-param-get.cs) | `GET /SendTokenSingleConcatParam` | همان، با پارامترهای نشانی |
| [get-token.cs](examples/v4/get-token.cs) | `POST /GetToken` | فهرست قالب‌ها و وضعیت تأیید |
| [status-by-id.cs](examples/v4/status-by-id.cs) | `POST /StatusById` | وضعیت تحویل با شناسه پیام‌ها |
| [status-by-user-trace-id.cs](examples/v4/status-by-user-trace-id.cs) | `POST /StatusByUserTraceId` | وضعیت تحویل با شناسه‌های پی‌گیری شما |
| [get-inbox.cs](examples/v4/get-inbox.cs) | `POST /GetInbox` | پیام‌های خوانده‌نشده |
| [phonebook-groups.cs](examples/v4/phonebook-groups.cs) | `POST /phonebook/groups` | فهرست گروه‌های دفترچه تلفن |
| [phonebook-group.cs](examples/v4/phonebook-group.cs) | `POST /phonebook/group` | ساخت گروه |
| [phonebook-group-with-contacts.cs](examples/v4/phonebook-group-with-contacts.cs) | `POST /phonebook/group-with-contacts` | ساخت گروه همراه مخاطبان |
| [phonebook-contacts.cs](examples/v4/phonebook-contacts.cs) | `POST /phonebook/contacts` | افزودن یا ویرایش مخاطبان گروه |
| [phonebook-contacts-remove.cs](examples/v4/phonebook-contacts-remove.cs) | `POST /phonebook/contacts/remove` | حذف مخاطبان گروه |
| [campaign-draft.cs](examples/v4/campaign-draft.cs) | `POST /campaign/draft` | پیش‌نویس و برآورد هزینه بدون ارسال |
| [campaign-draft-finalize.cs](examples/v4/campaign-draft-finalize.cs) | `POST /campaign/draft/finalize` | نهایی‌سازی پیش‌نویس برای ارسال |
| [campaign-submit.cs](examples/v4/campaign-submit.cs) | `POST /campaign/submit` | ساخت و نهایی‌سازی کمپین |
| [campaign-get.cs](examples/v4/campaign-get.cs) | `POST /campaign/get` | پیشرفت و هزینه کمپین |
| [campaign-search.cs](examples/v4/campaign-search.cs) | `POST /campaign/search` | جست‌وجوی صفحه‌به‌صفحه کمپین‌ها |
| [campaign-recipients.cs](examples/v4/campaign-recipients.cs) | `POST /campaign/recipients` | گیرندگان و وضعیت آن‌ها |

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
