# Result - PR #2 ([Solution] Standalone MCP Health Check Server - Saffarnejad)

Author: `Saffarnejad`  
Link: https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/2

Language: [فارسی](./result.fa.md) | English

## Summary

This solution implements a structured HTTP/SSE server with a separate protocol model project, thread-safe session storage, per-session queues, cleanup, health probing, configurable security, and integration tests. All ten submitted tests pass. The main deviations are that the Initialize response does not directly include the required tool list, the solution targets net10.0 rather than the allowed .NET 7/8 range, and no participant README was submitted. SSRF checks block literal private addresses but do not resolve ordinary hostnames before the request.

## Score Breakdown

| Criteria | Weight | Score (0-100) | Weighted | Notes |
|---|---:|---:|---:|---|
| Correctness | 35% | 82 | 28.70 | Working initialize, tools, SSE, tool execution, error handling, and cleanup; Initialize requires a second call to discover tools. |
| Code Quality | 15% | 78 | 11.70 | Clear service/controller/model split with DI and focused tests; some mutable session state and timer ownership could be cleaner. |
| MCP Lifecycle Compliance | 15% | 75 | 11.25 | Emits handshake and ready events and routes results per session, but uses a simplified custom envelope and split tool discovery. |
| Concurrency & Session Management | 15% | 80 | 12.00 | Concurrent dictionary/queue, cancellation, TTL timer, and session-bound streams are implemented. |
| Observability & Security | 5% | 55 | 2.75 | Logging and configurable policy exist; hostname DNS resolution, redirect checks, and the declared response-size limit are not enforced. |
| Documentation | 5% | 20 | 1.00 | No solution README; endpoint behavior must be inferred from source and tests. |
| Deliverable Quality | 10% | 60 | 6.00 | All 10 tests pass, but net10.0 is outside the stated .NET 7/8 constraint and a root ignore file required manual import. |
| **Total** | **100%** |  | **73.40** | |

## Strengths

- All submitted unit and integration tests pass.
- Session-bound queues and cancellation provide useful isolation.
- Clean split between protocol contracts, HTTP controllers, and services.
- Configurable timeout, cleanup, allowlist, and blocklist options.

## Areas to Improve

- Target the challenge-supported .NET version.
- Include tools directly in Initialize as required by the challenge contract.
- Resolve and validate every destination IP and handle redirects safely.
- Add a README with exact build, run, endpoint, and security instructions.

## Verification Notes

- `dotnet test tests/McpHealthServer.Tests/McpHealthServer.Tests.csproj`: 10 passed, 0 failed.
