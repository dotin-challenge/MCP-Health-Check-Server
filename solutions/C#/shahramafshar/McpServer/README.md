MCP Health Check Server (ASP.NET Core)
📌 Overview

This project implements a standalone MCP (Model Context Protocol) server using ASP.NET Core.
The server allows AI models (e.g. Claude-like agents) to query the health status of cloud services over the public internet using a standardized HTTP + SSE interface.

The focus of this project is backend protocol implementation, not UI.

🎯 Features

✅ MCP lifecycle implementation:

Initialize

Handshake (HTTP + Server-Sent Events)

✅ Session-based communication (fully isolated sessions)

✅ Tool execution framework

✅ Built-in tool: check_api_status

✅ Real SSE streaming per session

✅ Thread-safe session management

✅ Session expiration (TTL)

✅ SSRF protection (IPv4 + IPv6)

✅ Timeout & error handling

✅ Unit Tests + Integration Tests

✅ ASP.NET Core 8 (LTS)

🧱 Architecture
Client (AI Model)
   |
   |  HTTP (Initialize, Tool Call)
   |  SSE (Handshake, Events)
   v
MCP Server (ASP.NET Core)
   ├── SessionStore (thread-safe)
   ├── SSE Client per Session
   ├── Tool Dispatcher
   └── Security (SSRF Guard)

📁 Project Structure
McpServer/
├── src/
│   └── McpServer.Api/
│       ├── Controllers/
│       │   ├── InitializeController.cs
│       │   ├── HandshakeController.cs
│       │   └── ToolsController.cs
│       ├── Sessions/
│       │   ├── McpSession.cs
│       │   └── SessionStore.cs
│       ├── Sse/
│       │   └── SseClient.cs
│       ├── Tools/
│       │   └── CheckApiStatusTool.cs
│       ├── Security/
│       │   └── SsrfGuard.cs
│       └── Program.cs
│
└── tests/
    ├── McpServer.UnitTests/
    └── McpServer.IntegrationTests/

🔄 MCP Lifecycle
1️⃣ Initialize

Endpoint

POST /mcp/initialize


Response

{
  "protocol": "mcp/0.1",
  "session_id": "GUID",
  "tools": [
    { "name": "check_api_status" }
  ],
  "sse_endpoint": "/mcp/handshake/{session_id}"
}


Creates a new MCP session and returns:

Session ID

Supported tools

SSE endpoint for the session

2️⃣ Handshake (SSE)

Endpoint

GET /mcp/handshake/{session_id}
Accept: text/event-stream


First SSE Event

event: handshake
data: { "status": "ready" }


Opens a long-lived SSE connection

Binds the connection to the session

All future events are session-scoped

3️⃣ Tool Call: check_api_status

Endpoint

POST /mcp/tools/call


Request

{
  "sessionId": "GUID",
  "name": "check_api_status",
  "input": {
    "url": "https://example.com/health"
  }
}


Behavior

Performs an HTTP GET request

Uses a configurable timeout (default: 3000ms)

Handles network, DNS, TLS and timeout errors gracefully

Success Response (via SSE)

{
  "url": "https://example.com/health",
  "status": "UP",
  "http_status": 200,
  "latency_ms": 87,
  "checked_at": "2025-12-30T12:00:00Z"
}


Failure Response

{
  "url": "https://example.com/health",
  "status": "DOWN",
  "error": "Timeout after 3000ms",
  "checked_at": "2025-12-30T12:00:00Z"
}

🔐 Security Considerations
SSRF Protection (Enabled by Default)

Blocked targets include:

localhost

Loopback addresses (127.0.0.1, ::1)

Private IPv4 ranges (RFC1918)

Link-local addresses

IPv6 Unique Local (fc00::/7)

IPv6 Link-local (fe80::/10)

Implementation uses:

Dns.GetHostAddresses

Manual IP range checks (no non-existent APIs)

🧪 Testing Strategy
Unit Tests

SessionStore (creation, isolation, TTL)

SSRF Guard

Tool logic (without real network calls)

Deterministic and fast

Integration Tests

Full server startup

Initialize endpoint

SSE handshake

Tool call end-to-end

Session isolation

Run all tests:

dotnet test

▶️ How to Run
Prerequisites

.NET SDK 8.0+

Run Server
cd src/McpServer.Api
dotnet run


Server will start on:

http://localhost:5000

🧠 Design Decisions

No external libraries for SSE or SSRF
→ Maximum transparency and control

Session-based SSE routing
→ No event leakage between clients

Separation of Unit vs Integration tests
→ Clear responsibility boundaries

Minimal MCP protocol (documented & testable)
→ Easy to extend later

🚀 Possible Extensions

Domain allowlist from configuration

Authentication / API keys

Multiple tools support

Docker & CI pipeline

Metrics & observability

Load / concurrency testing

📄 License

MIT (or as required by the organization)

✅ Status

✔ Build
✔ Run
✔ Test
✔ Ready for submission / review