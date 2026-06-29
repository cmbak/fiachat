# Transient Errors and Retry with Exponential Backoff

**DDIA Reference:** Chapter 8 — The Trouble with Distributed Systems, p.273–277 (unreliable networks); Chapter 9 — Consistency and Consensus, p.306–307 (timeouts and retries)
*(Supplementary: AWS Architecture Blog — "Exponential Backoff and Jitter"; Google SRE Book — Chapter 22 "Addressing Cascading Failures")*

---

## In a sentence

A transient error is a temporary failure that may succeed on retry; handling them with exponential backoff and jitter lets your system recover gracefully without overloading the struggling dependency.

---

## Overview

In any distributed system, calls to external services — APIs, databases, queues — can fail for reasons that have nothing to do with your code: a momentary network blip, a downstream service briefly overwhelmed, a cloud provider cold-starting a container. These are **transient errors**. The key property is that the same operation, attempted again shortly after, is likely to succeed. Retrying is the right response.

The naive approach — retry immediately in a tight loop — is dangerous. If ten thousand clients all retry at once after a service hiccup, they collectively fire a second surge of traffic at a service that is already struggling, potentially preventing it from recovering. This is the **thundering herd problem**.

**Exponential backoff** addresses this by increasing the wait time between retries geometrically: wait 1 s, then 2 s, then 4 s, then 8 s. The total load from retrying clients drops dramatically because they spread out over time. A **max retry count** (or total deadline) ensures the caller eventually gives up rather than retrying forever — necessary because some errors are not actually transient.

**Jitter** adds a random offset to each wait interval (e.g. backoff ± 30%). Without it, multiple callers that all failed at the same moment will still all retry together after the same backoff period — you've just shifted the thundering herd forward in time. Jitter desynchronises them.

**Permanent errors** must not be retried: a `400 Bad Request` means your payload is wrong; retrying will always fail. The caller must distinguish transient from permanent, typically by status code or error type, and only retry on transient signals (network timeout, `429`, `503`, `500` in some contexts).

The **circuit breaker** pattern extends retries: after N consecutive failures, the circuit "opens" and all subsequent calls fail fast for a cooldown period without even attempting the request. This protects both the caller (no wasted latency) and the downstream service (no continued load while it recovers). After the cooldown, the circuit moves to "half-open" — a single probe request tests if the service is healthy before resuming normal traffic.

---

## Example

**Context:** The FIA Chat .NET API calls the Gemini embedding API during query handling. Gemini occasionally returns `429 Too Many Requests` under load.

**How it applies:**

1. `EmbeddingClient.GenerateQuestionEmbeddingAsync` receives a `429` response.
2. Without retry logic, the error surfaces immediately to the user.
3. With Polly (a .NET resilience library), you register a retry policy:
   - Retry up to 3 times on `429` or `503`
   - Wait: 2^attempt seconds + random jitter (0–500 ms)
   - Attempts: wait 1.3 s → 2.2 s → 4.4 s
4. On the second attempt (after ~1.3 s), Gemini has recovered and returns the embedding normally.
5. The user sees no error; the extra latency is imperceptible.

If Gemini were genuinely down, the circuit breaker would open after the third failure, and subsequent requests would fail fast with a clear error rather than waiting through the full retry ladder each time.

---

## Pros

- Recovers from brief, self-healing failures without surfacing errors to users
- Exponential backoff reduces load on a struggling downstream service
- Jitter prevents thundering herd re-synchronisation
- Circuit breaker adds fast-fail protection during extended outages

## Cons / Trade-offs

- Adds latency on the unhappy path — retries take time
- Harder to distinguish transient from permanent errors for every possible failure mode
- Retry loops can mask bugs: a permanent error that looks transient will exhaust retries every time rather than failing fast
- Circuit breaker adds state that must be managed (where is it stored in a multi-instance deployment?)

---

## Related concepts

- **Idempotency** — retrying is only safe if the operation produces the same result when called multiple times; non-idempotent operations (e.g. charging a card) need deduplication logic before adding retries
- **Thundering herd** — the failure mode that jitter prevents; large numbers of clients retrying in synchrony overwhelm a recovering service
- **Circuit breaker** — extends retry logic with a fast-fail state that activates after repeated failures, protecting both caller and callee
- **Timeouts** — a prerequisite for transient error handling; without a deadline on the original call, you can't detect a hanging request to retry it

---

*Sources: DDIA Chapter 8 p.273–277, Chapter 9 p.306–307; AWS Architecture Blog "Exponential Backoff and Jitter" (2015); Google SRE Book Chapter 22*
