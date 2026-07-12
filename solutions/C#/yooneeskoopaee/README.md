# MCP Health Check Server

یک سرور MCP (Model Context Protocol) برای بررسی وضعیت سلامت API ها و سرویس‌های وب.

## 📋 فهرست مطالب

- [درباره پروژه](#درباره-پروژه)
- [ویژگی‌ها](#ویژگیها)
- [پیش‌نیازها](#پیشنیازها)
- [نصب و راه‌اندازی](#نصب-و-راهاندازی)
- [استفاده](#استفاده)
- [API Documentation](#api-documentation)
- [تست‌ها](#تستها)
- [ساختار پروژه](#ساختار-پروژه)
- [تکنولوژی‌ها](#تکنولوژیها)

## 🎯 درباره پروژه

این پروژه یک سرور MCP است که امکان بررسی وضعیت دسترسی به URL های مختلف را فراهم می‌کند. این سرور به عنوان یک ابزار Health Check می‌تواند وضعیت API ها و سرویس‌های مختلف را چک کند و نتایج را به صورت استاندارد MCP برگرداند.

### ویژگی‌های کلیدی

- ✅ پیاده‌سازی کامل پروتکل MCP
- ✅ مدیریت Session های مجزا
- ✅ ابزار بررسی وضعیت API
- ✅ پشتیبانی از SSE (Server-Sent Events)
- ✅ Logging کامل
- ✅ Integration Tests

## 🔧 پیش‌نیازها

- .NET 9.0 SDK یا بالاتر
- یک IDE مانند Visual Studio 2022 یا VS Code

## 🚀 نصب و راه‌اندازی

### 1. کلون کردن پروژه
```bash
git clone <repository-url>
cd McpHealthCheckServer

### 2. بازیابی پکیج‌ها

bash
dotnet restore

### 3. اجرای پروژه

bash
dotnet run --project McpHealthCheck

سرور روی پورت پیش‌فرض (معمولاً 5000 یا 5001) اجرا می‌شود.

### 4. اجرای تست‌ها

bash
dotnet test

## 💡 استفاده

### مثال: بررسی وضعیت یک API

**مرحله 1: Initialize**

bash
curl -X POST http://localhost:5000/api/mcp/initialize \
  -H "Content-Type: application/json" \
  -d '{
"protocolVersion": "1.0",
"clientInfo": {
"name": "MyClient",
"version": "1.0"
}
  }'

**پاسخ:**

json
{
  "sessionId": "abc123...",
  "protocolVersion": "1.0",
  "serverInfo": {
"name": "mcp-healthcheck",
"version": "1.0.0"
  },
  "tools": [
{
"name": "check_api_status",
"description": "Check if an API endpoint is accessible",
"inputSchema": { ... }
}
  ],
  "sseUrl": "/api/mcp/events/abc123..."
}

**مرحله 2: Handshake**

bash
curl -X POST http://localhost:5000/api/mcp/handshake \
  -H "Content-Type: application/json" \
  -d '{
"sessionId": "abc123..."
  }'

**مرحله 3: استفاده از Tool**

bash
curl -X POST http://localhost:5000/api/mcp/tools/invoke \
  -H "Content-Type: application/json" \
  -H "X-Session-Id: abc123..." \
  -d '{
"name": "check_api_status",
"input": {
"url": "https://www.google.com"
}
  }'

**پاسخ:**

json
{
  "success": true,
  "result": {
"url": "https://www.google.com",
"status": 200,
"statusText": "OK",
"accessible": true,
"checkedAt": "2026-01-04T12:00:00Z"
  }
}

## 📚 API Documentation

### Endpoints

#### POST /api/mcp/initialize

ایجاد یک session جدید و دریافت لیست ابزارهای موجود.

**Request Body:**

json
{
  "protocolVersion": "string",
  "clientInfo": {
"name": "string",
"version": "string"
  }
}

#### POST /api/mcp/handshake

تکمیل فرآیند handshake برای یک session.

**Request Body:**

json
{
  "sessionId": "string"
}

#### POST /api/mcp/tools/invoke

اجرای یک ابزار مشخص.

**Headers:**
- `X-Session-Id`: شناسه session

**Request Body:**

json
{
  "name": "check_api_status",
  "input": {
"url": "string"
  }
}

#### GET /api/mcp/stats

دریافت آمار سرور.

#### GET /api/mcp/session/{sessionId}

دریافت اطلاعات یک session خاص.

#### GET /api/mcp/events/{sessionId}

اتصال به SSE برای دریافت رویدادهای real-time.

## 🧪 تست‌ها

پروژه شامل Integration Tests کامل است:

bash
# اجرای همه تست‌ها
dotnet test

# اجرای تست‌ها با جزئیات
dotnet test --logger "console;verbosity=detailed"

# اجرای یک تست خاص
dotnet test --filter "FullyQualifiedName~Initialize_ReturnsSessionIdAndTools"

### تست‌های موجود

1. `Initialize_ReturnsSessionIdAndTools` - تست فرآیند initialize
2. `ToolInvoke_CheckApiStatus_ReturnsResult` - تست اجرای ابزار
3. `MultipleSessionsAreIsolated` - تست جداسازی session ها

## 📁 ساختار پروژه


McpHealthCheckServer/
├── McpHealthCheck/
│   ├── Controllers/
│   │   └── McpController.cs
│   ├── Models/
│   │   ├── InitializeRequest.cs
│   │   ├── HandshakeRequest.cs
│   │   └── InvokeToolRequest.cs
│   ├── Services/
│   │   ├── HealthCheckService.cs
│   │   ├── SessionManager.cs
│   │   └── SseService.cs
│   ├── Program.cs
│   └── appsettings.json
└── McpHealthCheck.Tests/
├── IntegrationTests.cs
└── Models/
├── InitializeResponse.cs
└── ToolInvocationResponse.cs

## 🛠️ تکنولوژی‌ها

- **ASP.NET Core 9.0** - فریمورک اصلی
- **System.Text.Json** - سریالایز/دی‌سریالایز JSON
- **xUnit** - فریمورک تست
- **Microsoft.AspNetCore.Mvc.Testing** - تست‌های Integration

## 📝 یادداشت‌های توسعه

### مشکلات رایج و راه‌حل‌ها

**مشکل: خطای JsonException در تست‌ها**

این مشکل معمولاً به دلیل عدم تطابق نام propertyها بین Controller و Test Models رخ می‌دهد. اطمینان حاصل کنید که:

- نام propertyها با PascalCase باشند
- از `JsonSerializerOptions` با `PropertyNamingPolicy.CamelCase` استفاده شود

**مشکل: خطای PipeWriter**

در .NET 9، استفاده از `Ok(new { ... })` ممکن است باعث خطا شود. به جای آن از:

csharp
return Content(
JsonSerializer.Serialize(response),
"application/json"
);

## 🤝 مشارکت

برای مشارکت در پروژه:

1. Fork کنید
2. یک branch جدید بسازید
3. تغییرات خود را commit کنید
4. Push کنید و Pull Request ایجاد کنید

## 📄 License

این پروژه تحت لایسنس MIT منتشر شده است.

## yooneeskoopaee توسعه‌دهنده

توسعه داده شده با️ برای پشتیبانی از MCP Protocol

---

**نسخه:** 1.0.0  
**آخرین بروزرسانی:** January 2026


---

## 🎨 فایل .gitignore اضافی

اگه هنوز `.gitignore` نداری، این رو هم اضافه کن:

```gitignore
# Build results
[Dd]ebug/
[Rr]elease/
x64/
x86/
[Aa]rm/
[Aa]rm64/
bld/
[Bb]in/
[Oo]bj/

# Visual Studio
.vs/
*.user
*.suo
*.userosscache
*.sln.docstates

# Rider
.idea/

# VS Code
.vscode/

# User-specific files
*.suo
*.user
*.userosscache
*.sln.docstates

# Test Results
TestResults/
*.trx

# .NET
project.lock.json
project.fragment.lock.json
artifacts/
