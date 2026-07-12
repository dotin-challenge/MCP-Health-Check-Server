# نتایج چالش سرور MCP بررسی سلامت

مخزن: https://github.com/dotin-challenge/MCP-Health-Check-Server  
تاریخ ارزیابی: ۲۰۲۶-۰۷-۱۲  
زبان: فارسی | [English](./challenge-result.md)

## روش ارزیابی

تمام راه‌حل‌ها بدون تغییر سورس شرکت‌کننده وارد مخزن شدند و سپس بر اساس روبریک رسمی README چالش بررسی شدند. ارزیابی شامل restore، build و test واقعی، بررسی endpointها و پروتکل، ایزوله‌سازی و cleanup مربوط به Sessionها، تحلیل SSRF، مستندات و تمیزی تحویل بود. Issue مربوط به SDK رسمی MCP و Streamable HTTP پاسخ رسمی نداشت؛ بنابراین استفاده از SDK جریمه نشد، اما HTTP/SSE که صریحاً در صورت چالش خواسته شده بود معیار سازگاری باقی ماند.

## معیارهای ارزیابی

| معیار | وزن |
|---|---:|
| صحت عملکرد — جریان کامل و ابزار قابل استفاده | ۳۵٪ |
| کیفیت کد — ساختار، خوانایی و اصول SOLID | ۱۵٪ |
| انطباق چرخه MCP — Initialize، Handshake و SSE | ۱۵٪ |
| هم‌زمانی و مدیریت Session | ۱۵٪ |
| رصدپذیری و امنیت — Logging و SSRF | ۵٪ |
| مستندات | ۵٪ |
| کیفیت تحویل — قابلیت اجرا و تمیزی مخزن | ۱۰٪ |
| **مجموع** | **۱۰۰٪** |

## Pull Requestهای بررسی‌شده

| PR | نویسنده | زمان ارسال UTC | نتیجه Build/Test | گزارش‌ها |
|---:|---|---|---|---|
| [#1](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/1) | KevinMKM | ۲۰۲۵-۱۲-۳۱ ۰۷:۳۹ | سرور build شد؛ تست‌ها compile نشدند | [فارسی](./solutions/C%23/KevinMKM/result.fa.md) · [English](./solutions/C%23/KevinMKM/result.md) |
| [#2](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/2) | Saffarnejad | ۲۰۲۵-۱۲-۳۱ ۱۱:۰۵ | ۱۰ پاس، صفر شکست | [فارسی](./solutions/C%23/Saffarnejad/result.fa.md) · [English](./solutions/C%23/Saffarnejad/result.md) |
| [#3](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/3) | ShahramAfshar | ۲۰۲۶-۰۱-۰۱ ۱۲:۵۸ | سرور build شد؛ reference تست‌ها خراب بود | [فارسی](./solutions/C%23/shahramafshar/result.fa.md) · [English](./solutions/C%23/shahramafshar/result.md) |
| [#5](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/5) | Saeed-Abbasi1992 | ۲۰۲۶-۰۱-۰۳ ۱۴:۱۹ | ۴ پاس، صفر شکست | [فارسی](./solutions/C%23/Saeed-Abbasi1992/result.fa.md) · [English](./solutions/C%23/Saeed-Abbasi1992/result.md) |
| [#6](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/6) | parsapanahpoor | ۲۰۲۶-۰۱-۰۳ ۱۶:۴۰ | ۱۸ پاس، یک شکست وابسته به شبکه | [فارسی](./solutions/C%23/parsapanahpoor/result.fa.md) · [English](./solutions/C%23/parsapanahpoor/result.md) |
| [#7](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/7) | yooneeskoopaee | ۲۰۲۶-۰۱-۰۴ ۰۶:۴۶ | ۳ پاس، صفر شکست؛ پوشش محدود | [فارسی](./solutions/C%23/yooneeskoopaee/result.fa.md) · [English](./solutions/C%23/yooneeskoopaee/result.md) |
| [#8](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/8) | yeeganeh / y.keramat | ۲۰۲۶-۰۱-۰۶ ۱۰:۴۰ | برنامه compile نشد | [فارسی](./solutions/C%23/y.keramat/result.fa.md) · [English](./solutions/C%23/y.keramat/result.md) |

## لیدربورد نهایی

| رتبه | PR | شرکت‌کننده | امتیاز |
|---:|---:|---|---:|
| **۱** | [#6](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/6) | **parsapanahpoor** | **۸۵٫۱۰** |
| **۲** | [#5](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/5) | **Saeed-Abbasi1992** | **۸۰٫۱۵** |
| **۳** | [#2](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/2) | **Saffarnejad** | **۷۳٫۴۰** |
| ۴ | [#3](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/3) | ShahramAfshar | ۵۷٫۵۰ |
| ۵ | [#1](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/1) | KevinMKM | ۵۵٫۶۰ |
| ۶ | [#7](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/7) | yooneeskoopaee | ۳۶٫۲۵ |
| ۷ | [#8](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/8) | yeeganeh / y.keramat | ۱۱٫۰۰ |

## برگزیدگان سه رتبه اول

### رتبه اول: PR شماره ۶ — parsapanahpoor

- قوی‌ترین معماری، مستندات و پوشش تست در مجموع.
- هدف صحیح .NET 8 همراه با Channel مستقل Session، Docker، اعتبارسنجی مفصل و راهنمای اجرای روشن.
- ۱۸ تست از ۱۹ تست پاس شد و تنها شکست به endpoint عمومی وابسته بود.

### رتبه دوم: PR شماره ۵ — Saeed-Abbasi1992

- کامل‌ترین راه‌حل با تمام تست‌های پاس روی .NET 8 مورد انتظار.
- صف نتیجه SSE، cleanup میزبانی‌شده، Logging ساختاریافته، allowlist و endpoint سبک JSON-RPC.
- هر چهار تست پاس شدند؛ مهم‌ترین ضعف، اعتبارسنجی ناقص DNS و redirect در SSRF بود.

### رتبه سوم: PR شماره ۲ — Saffarnejad

- پاس‌شدن تمام ۱۰ تست واحد و integration.
- جداسازی مناسب قراردادهای پروتکل، controllerها، Health Check و state هم‌زمان Session.
- استفاده از net10.0، نبود README اختصاصی و SSRF ناقص در سطح hostname باعث کسر امتیاز شد.

## مشاهدات کلی

- راه‌حل‌های قوی، SSE را کانال تحویل وابسته به Session در نظر گرفتند، نه صرفاً یک endpoint streaming.
- پاس‌شدن تست‌ها به‌تنهایی تضمین‌کننده صحت نبود؛ ناسازگاری مسیرها، Session Serviceهای جدا و SSRF خالی گاهی در تست‌های ارسالی پوشش نداشتند.
- SSRF رایج‌ترین بخش ناقص بود. بررسی IP literal بدون DNS resolution، رفتار fail-closed و اعتبارسنجی redirect/اتصال کافی نیست.
- نسخه framework و تمیزی مخزن مستقیماً بر قابلیت بازتولید و کیفیت تحویل اثر گذاشت.
- برای تست Health Check بهتر است به‌جای endpoint عمومی از handler کنترل‌شده یا سرور محلی استفاده شود.

