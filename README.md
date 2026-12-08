# ai-driven-sdlc-workshop

Governed AI-driven SDLC workshop project: ASP.NET Core Task API (.NET 8), xUnit tests,
Copilot governance instructions, a story-readiness gate and GitHub Actions CI.
Use only synthetic data in this repository.

## Run locally

```
dotnet restore
dotnet build
dotnet test
python3 scripts/validate_story.py     # Windows: py scripts/validate_story.py
dotnet run --project src/TaskApi
```

## Example calls (use the URL printed by dotnet run)

```
curl -X POST http://localhost:5000/tasks -H "Content-Type: application/json" -d '{"title":"Write docs","priority":"High"}'
curl http://localhost:5000/tasks
```

## Governance

- `.github/copilot-instructions.md` - rules for Copilot.
- `.github/prompts/refine-story.prompt.md` - reusable story-refinement prompt.
- `governance/story.json` - story state read by `scripts/validate_story.py`.
- `.github/workflows/ci.yml` - governance gate, then build and test.

The JSON approval is illustrative. Anyone with write access can edit it.
Merge decisions stay with a human.
