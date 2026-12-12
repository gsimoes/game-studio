# Learning log

Concepts learned, newest first.

| Date | Game | Concept | Notes |
| --- | --- | --- | --- |
| 2026-12-12 | Neon Rain | Tilemaps and composite colliders | Grid + Tilemaps paint tiles; CompositeCollider2D merges tile boxes so the player won't snag on seams. Gotcha: a TilemapCollider2D built from code may need its geometry regenerated after painting (paint first, or call `ProcessTilemapChanges()` + `GenerateGeometry()`). Builder: `games/neon-rain/Assets/Editor/GreyBoxRoomBuilder.cs` |
| 2026-12-12 | Studio | Delta time | Seconds since the last frame; multiply per-second rates by it. Interactive lesson: `docs/lessons/delta-time.html` |
