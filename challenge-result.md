# MCP Health Check Server — Challenge Results

Repository: https://github.com/dotin-challenge/MCP-Health-Check-Server  
Assessment date: 2026-07-12  
Language: [فارسی](./challenge-result.fa.md) | English

## Assessment Method

Every submission was imported without modifying participant source code, then assessed from a clean review branch against the rubric published in the challenge README. Evaluation included restore/build/test execution, endpoint and protocol inspection, session-isolation and cleanup review, SSRF analysis, documentation review, and repository hygiene. The issue about using the official MCP SDK and Streamable HTTP had no maintainer answer, so SDK use was not penalized; the explicitly requested HTTP/SSE behavior remained the compatibility target.

## Evaluation Criteria

| Criterion | Weight |
|---|---:|
| Correctness — end-to-end flow and working tool | 35% |
| Code Quality — structure, readability, and SOLID principles | 15% |
| MCP Lifecycle Compliance — Initialize, Handshake, and SSE | 15% |
| Concurrency & Session Management | 15% |
| Observability & Security — logging and SSRF protection | 5% |
| Documentation | 5% |
| Deliverable Quality — runnable and clean submission | 10% |
| **Total** | **100%** |

## Reviewed Pull Requests

| PR | Author | Created (UTC) | Test/build outcome | Reports |
|---:|---|---|---|---|
| [#1](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/1) | KevinMKM | 2025-12-31 07:39 | Server builds; tests do not compile | [English](./solutions/C%23/KevinMKM/result.md) · [فارسی](./solutions/C%23/KevinMKM/result.fa.md) |
| [#2](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/2) | Saffarnejad | 2025-12-31 11:05 | 10 passed, 0 failed | [English](./solutions/C%23/Saffarnejad/result.md) · [فارسی](./solutions/C%23/Saffarnejad/result.fa.md) |
| [#3](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/3) | ShahramAfshar | 2026-01-01 12:58 | Server builds; test references are broken | [English](./solutions/C%23/shahramafshar/result.md) · [فارسی](./solutions/C%23/shahramafshar/result.fa.md) |
| [#5](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/5) | Saeed-Abbasi1992 | 2026-01-03 14:19 | 4 passed, 0 failed | [English](./solutions/C%23/Saeed-Abbasi1992/result.md) · [فارسی](./solutions/C%23/Saeed-Abbasi1992/result.fa.md) |
| [#6](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/6) | parsapanahpoor | 2026-01-03 16:40 | 18 passed, 1 network-dependent failure | [English](./solutions/C%23/parsapanahpoor/result.md) · [فارسی](./solutions/C%23/parsapanahpoor/result.fa.md) |
| [#7](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/7) | yooneeskoopaee | 2026-01-04 06:46 | 3 passed, 0 failed; limited coverage | [English](./solutions/C%23/yooneeskoopaee/result.md) · [فارسی](./solutions/C%23/yooneeskoopaee/result.fa.md) |
| [#8](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/8) | yeeganeh / y.keramat | 2026-01-06 10:40 | Application does not compile | [English](./solutions/C%23/y.keramat/result.md) · [فارسی](./solutions/C%23/y.keramat/result.fa.md) |

## Final Leaderboard

| Rank | PR | Author | Score |
|---:|---:|---|---:|
| **1** | [#6](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/6) | **parsapanahpoor** | **85.10** |
| **2** | [#5](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/5) | **Saeed-Abbasi1992** | **80.15** |
| **3** | [#2](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/2) | **Saffarnejad** | **73.40** |
| 4 | [#3](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/3) | ShahramAfshar | 57.50 |
| 5 | [#1](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/1) | KevinMKM | 55.60 |
| 6 | [#7](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/7) | yooneeskoopaee | 36.25 |
| 7 | [#8](https://github.com/dotin-challenge/MCP-Health-Check-Server/pull/8) | yeeganeh / y.keramat | 11.00 |

## Top 3 Highlights

### 1. PR #6 — parsapanahpoor

- Strongest overall architecture, documentation, and test coverage.
- Correct .NET 8 target with per-session channels, Docker support, detailed validation, and clear run instructions.
- Eighteen of nineteen tests passed; the only failure depended on a live external endpoint.

### 2. PR #5 — Saeed-Abbasi1992

- Most complete fully passing submission on the requested .NET 8 target.
- Coherent SSE result queue, hosted cleanup, structured logging, allowlist configuration, and JSON-RPC-style endpoint.
- All four submitted tests passed; DNS/redirect SSRF validation remains the main security gap.

### 3. PR #2 — Saffarnejad

- All ten unit and integration tests passed.
- Clean separation of protocol contracts, controllers, health checks, and concurrent session state.
- Lost points for targeting net10.0, omitting a solution README, and incomplete hostname-level SSRF protection.

## Overall Observations

- The strongest submissions treated SSE as a session-bound delivery channel rather than merely exposing a streaming endpoint.
- Passing tests alone did not guarantee correctness: route mismatches, disconnected session implementations, and missing SSRF logic were sometimes outside submitted test coverage.
- SSRF protection was the most commonly incomplete area. Literal private-IP filtering is insufficient without DNS resolution, fail-closed behavior, and redirect/connection-time revalidation.
- Clean framework targeting and repository hygiene materially affected deliverable quality. Generated artifacts and unsupported target frameworks made otherwise promising work harder to reproduce.
- Deterministic local HTTP fixtures are preferable to public endpoints in test suites.

