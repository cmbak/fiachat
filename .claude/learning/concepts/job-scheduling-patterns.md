# Job Scheduling Patterns

**DDIA Reference:** Chapter 11 — Stream Processing, p. 481–520 (related to task distribution)
**Supplementary:** Martin Fowler on Scheduling; AWS Lambda / Kubernetes Job patterns

---

## In a sentence

Scheduling is how you decide *when* to run a piece of work — and there are three fundamentally different patterns, each suited to different problems.

---

## Overview

Every system needs to run work at some point: process a batch of data, clean up old records, scrape a website. The question is: who decides *when* to run it, and who does the running?

**The three patterns:**

1. **Cron job (scheduled batch):** A scheduler (cron daemon, Kubernetes CronJob, Lambda scheduled rule) triggers the job at fixed intervals. The job runs, finishes, and the scheduler waits until the next trigger.

2. **Long-running daemon (continuous polling):** A process starts once and runs forever, polling for work (e.g., "are there pending jobs?") in a loop, with sleep between checks. If the process crashes, you need a separate supervisor (systemd, Docker, Kubernetes) to restart it.

3. **Event-driven (message queue):** Instead of polling, work is pushed to the job — via a message queue (RabbitMQ, Kafka, SQS) or event bus. The job wakes up, processes a message, and sleeps again.

**Key tradeoff:** Simplicity vs. latency.

- **Cron:** Simplest. Work happens at predictable times. Downside: if something fails, you might not notice for hours.
- **Daemon:** Lower latency (work starts as soon as it's available). Downside: one more service to keep alive.
- **Event-driven:** Lowest latency (work starts immediately when an event arrives). Downside: requires a message broker; more complex.

**When do orphaned jobs become visible?**

```
PATTERN          Job Created    Job Discovered   Latency
─────────────────────────────────────────────────────────
Cron 5min        T0             T0 + 5min        up to 5 min
Daemon (poll 10s) T0             T0 + 10s         up to 10 sec
Event queue      T0             T0 + 1ms         near-instant
```

---

## Example

**Context:** You've built a FIA scraper (finds new documents) and an ingester (processes them). You need to decide: when should each run?

**Scenario 1: Both as cron jobs**
```
Every day at 00:00 UTC:
  1. Scraper runs, finds new documents, writes PdfInfo + Job to MongoDB
  2. (Sleeps)

Every 5 minutes:
  1. Ingester runs, finds PENDING jobs, processes them, marks COMPLETED
  2. (Exits)
  
Problem: If a document is scraped at 00:15, the ingester won't see it until 00:20
         (if the ingester run at 00:15 misses it).
```

**Scenario 2: Scraper as cron, ingester as daemon**
```
Every day at 00:00 UTC:
  Scraper runs (one-shot)

Ingester runs forever (background process):
  Loop:
    1. Poll MongoDB for PENDING jobs
    2. Process them
    3. Sleep 10 seconds
    4. Go to step 1

Benefit: Job from 00:15 scrape is noticed within 10 seconds.
Problem: Ingester is another service to keep running and monitoring.
```

**Scenario 3: Scraper as cron, ingester uses Kafka/SQS**
```
Every day at 00:00 UTC:
  Scraper runs, finds documents, publishes message to Kafka topic

Ingester (runs forever or on-demand):
  1. Listens for messages on Kafka topic
  2. When message arrives, process immediately
  3. Acknowledge to Kafka

Benefit: Lowest latency, decoupled. Easy to scale ingester horizontally (many workers).
Problem: Introduces Kafka as a dependency; more operational overhead.
```

---

## Pros

### Cron
- **Simple** — No background process to manage; it's built into the OS or orchestration layer
- **Predictable cost** — You know exactly when work runs; easy to capacity-plan
- **Debuggable** — When does it run? Look at the cron schedule. No surprises.

### Daemon
- **Lower latency** — Work is discovered and started within polling interval
- **Responsive** — If load spikes, work is processed quickly
- **Single binary** — Scraper and ingester can be the same deployment

### Event-driven
- **Minimum latency** — Work starts immediately when available
- **Scalable** — Multiple workers can consume from the same queue
- **Decoupled** — Producers and consumers don't need to know about each other

## Cons / Trade-offs

### Cron
- **High latency** — Work might sit for hours waiting for the next scheduled run
- **Thundering herd** — If you schedule multiple crons at the same time (e.g., midnight), they compete for resources
- **Blind to failures** — A failed run is invisible until the next scheduled time

### Daemon
- **Operational burden** — Another service to deploy, monitor, restart if it crashes
- **Polling overhead** — Constantly polling the database uses CPU and network, even when there's no work
- **Single point of failure** — If the daemon goes down, work piles up

### Event-driven
- **Higher complexity** — Requires a message broker (Kafka, RabbitMQ, SQS)
- **Operational overhead** — One more system to run and troubleshoot
- **At-least-once delivery** — Need to handle duplicate messages (requires idempotency)

---

## Related concepts

- **Idempotency** — Essential for cron and event-driven; if a job runs twice (due to retry/rerun), it should be safe
- **Backpressure** — A daemon polling the DB needs to handle the case where work arrives faster than it can be processed
- **Exactly-once semantics** — Event-driven systems often guarantee "at-least-once"; achieving "exactly-once" is complex and usually not worth it
- **Circuit breaker** — A daemon polling a database should stop polling if the database is down, to avoid overloading it

---

*Sources: DDIA Chapter 11; Martin Fowler on Scheduling; AWS Batch / Kubernetes CronJob documentation*
