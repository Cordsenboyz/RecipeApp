# RecipeApp

## Project

RecipeApp is a learning project and portfolio application for a full-stack developer.
The backend is an ASP.NET Core Web API using EF Core and PostgreSQL.
The frontend is Vue 3 with TypeScript, Vite, Vue Router and Pinia.

## Repository

- `backend/RecipeApp.Api` contains the API, models, database context and migrations.
- `frontend/src` contains the Vue application.
- `docker-compose.yml` defines the local PostgreSQL service.

## Working together

- Explain the reasoning behind significant changes in plain language.
- Keep changes focused on the requested feature.
- Follow the existing project structure and naming conventions.
- Keep API responses in DTOs and enforce permissions on the server when adding protected features.
- Keep credentials in local configuration. Never commit secrets.
- Describe what changed and mention any checks that were not run.

## Local development

- Start PostgreSQL from the repository root with `docker compose up -d`.
- Open `backend/RecipeApp.slnx` in Visual Studio for backend development.
- Open `frontend` in VS Code and use `npm run dev` for frontend development.
- The Vite proxy forwards API requests to the local HTTPS launch profile.
