# Ollama Integrations API (Learning Project)

## Project Summary

This repository is a containerized ASP.NET API learning project focused on integrating with Ollama.

The main idea is simple:

1. Accept prompts from API clients.
2. Call Ollama's API for model responses.
3. Store request/response data in PostgreSQL.

This project is intentionally iterative and is being built as a practical learning sandbox that will eventually run on a personal AI server.

## Current Direction

- Build and run everything in containers with Docker Compose.
- Keep the API and database wired together in a clean local setup.
- Use PostgreSQL as the source of truth for persisted prompts and responses.
- Expand functionality in small, testable milestones.

## Tech Stack

- ASP.NET (minimal API)
- Entity Framework Core
- PostgreSQL
- Ollama
- Docker Compose

## High-Level Architecture

- `api`: ASP.NET API service
- `ollama`: local model runtime
- `postgres`: relational data store
- `open-webui`: optional UI for interacting with Ollama

## Intended Data Flow

1. A client sends a prompt to the API.
2. The API forwards the prompt to Ollama.
3. Ollama returns a model response.
4. The API stores the prompt, response, timestamp, and model metadata in PostgreSQL.
5. The API returns the response payload to the client.

## Local Run (Docker Compose)

From the repository root:

```bash
docker compose up -d --build
```

To view running containers:

```bash
docker compose ps
```

To stop:

```bash
docker compose down
```

## Learning Goals

- Understand end-to-end AI request pipelines in .NET.
- Practice container-first development.
- Design reliable persistence for AI interactions.
- Add production-minded concerns over time (caching, resiliency, observability, auth).

## Planned Roadmap

- Integrate real Ollama chat/generate calls (replace mock responses).
- Complete prompt/response persistence schema and query endpoints.
- Add Redis caching for repeated prompts and hot responses.
- Add structured logging, metrics, and tracing.
- Add authentication/authorization for secured usage.
- Add background processing for async workflows.
- Prepare deployment and operations on a personal AI server.

## Notes

This project is for learning and experimentation first. The architecture and conventions will continue to evolve as features are implemented.
