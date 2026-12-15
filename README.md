# RecipeApp

RecipeApp is a full-stack recipe project built with ASP.NET Core, EF Core,
PostgreSQL and Vue with TypeScript.

## GitHub Actions

The CI workflow runs on pull requests and pushes to `main`.
The backend job restores dependencies and builds the API in Release mode.
The frontend job installs locked dependencies, runs lint checks and unit tests,
and builds the application with TypeScript checks.

View results in the pull request checks or the repository's Actions tab.
The backend currently has no automated test project.

## Codex agents

Project agent definitions live in `.codex/agents/`.

| Agent | Responsibility |
| --- | --- |
| `backend-developer` | ASP.NET Core and EF Core changes |
| `frontend-developer` | Vue and TypeScript changes |
| `code-reviewer` | Reviews changes without editing files |

Example prompt

> Ask the backend-developer to add a recipe endpoint. Once it is finished,
> ask the code-reviewer to review the changes and summarize the findings.

For work spanning both applications, agree on the API response shape first
and assign each agent its own files. Review the combined changes before merging.
