# Studio conventions

This repository is a learning studio. Guilherme is a seasoned C# developer (20+ years: C#, JavaScript, web, databases, distributed systems) who is new to Unity. Explain Unity-specific concepts and how they differ from everyday .NET; skip C# language basics.

## Layout

- Each game is a separate Unity project in `games/<game-name>/`. Never mix assets between games.
- Shared code lives in `packages/` as a local Unity package only once two games need it.
- Lessons and the learning log live in `docs/`. When a milestone introduces a concept, add a short entry to `docs/learning-log.md`.

## Unity

- Editor: Unity 6.7 LTS. Target: Windows desktop.
- Input: the Input System package with Input Actions, not the legacy `Input` class.
- Never commit `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` or build output.
- Commit `.meta` files together with their assets; a missing `.meta` breaks references.
- Scenes and prefabs are edited in the editor. Agents write and review C# scripts and give step-by-step editor instructions for the rest.

## C# style for game code

- One `MonoBehaviour` per file, file name equal to class name.
- Use `[SerializeField] private` fields for Inspector values; no public fields for tuning.
- Speeds and timers are per second and multiplied by `Time.deltaTime`; physics changes go in `FixedUpdate`.
- Cache `GetComponent` results in `Awake`; avoid allocations and LINQ in `Update`.
- Compare Unity objects with `== null`, never `?.` or `??`.
- Tuning values that designers change live in ScriptableObjects.
