# Game Studio

A studio for learning Unity by building games with AI help. The root holds the shared AI tooling, conventions and lessons; each game is its own Unity project under `games/`.

```
.claude/skills/   shared Claude skills
.claude/agents/   shared Claude agents
CLAUDE.md         studio conventions that every agent reads
docs/             learning log and interactive lessons
packages/         shared C# code, turned into local Unity packages when two games need it
games/            one Unity project per game
```

## Games

| Folder | Game | Status |
| --- | --- | --- |
| `games/neon-rain` | 2D neo-noir metroidvania slice (working title) | Not started |

## Setup

- Unity 6.7 LTS through Unity Hub, Universal 2D template for 2D games.
- VS Code with the Unity extension as the code editor.
- Git LFS for binary assets (see `.gitattributes`). Run `git lfs install` once per machine.
