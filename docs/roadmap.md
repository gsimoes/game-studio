# Neon Rain roadmap

Neon Rain is a 2D neo-noir metroidvania vertical slice: about 8 rooms, a dash ability that opens new paths, enemies and a save point.

| # | Milestone | Playable result | Unity concepts | Status |
|---|-----------|-----------------|----------------|--------|
| 0 | Setup | Empty Universal 2D project in the studio repo | Unity Hub, project layout, `.meta` files, Git LFS | Done |
| 1 | Grey-box room | A test ball falls and lands in a tiled room | Grid, Tilemaps, Tile Palette, TilemapCollider2D + CompositeCollider2D, layers, orthographic camera | In progress |
| 2 | Run and jump | A character runs and jumps around the room | Rigidbody2D, Update vs FixedUpdate, `Time.deltaTime`, Input Actions, Physics2D ground checks on the "Ground" layer | Not started |
| 3 | Game feel | Jumping feels tight and the camera follows the player | Coyote time, jump buffer, variable jump height, ScriptableObject tuning, Cinemachine follow + confiner | Not started |
| 4 | Rooms | Walk between connected rooms | Additive scene loading, triggers, a persistent game manager | Not started |
| 5 | First ability | Picking up the dash opens a blocked path | Ability unlocks, gating level design | Not started |
| 6 | Enemies and combat | Fight enemies that patrol and attack | State machines, hitbox/hurtbox, the layer collision matrix | Not started |
| 7 | Neo-noir look | Rain, neon lights and parallax backgrounds | URP 2D lights, particle systems, bloom, parallax, Animator | Not started |
| 8 | Save, map, HUD | Save at a save point, view the map and health | JSON saves, UI Toolkit | Not started |
| 9 | Windows build | A playable Windows build | Build profiles, player settings | Not started |
