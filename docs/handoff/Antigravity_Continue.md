# Continue Eternal Echoes in Antigravity

## 1. One-time setup (before the first prompt)

1. **Open the folder** `C:\Users\AJ_JAN\Desktop\AJ\Eternal Echos` as the Antigravity workspace.
2. **Add the Aseprite MCP server** in Antigravity's MCP settings. Its installer (`aseprite-ai-artist install`) has no Antigravity target, so add it by hand:
   ```json
   "aseprite": { "command": "npx", "args": ["-y", "@pebbly/aseprite-ai-artist", "serve"] }
   ```
3. **Start Aseprite after the MCP server** (`C:\Users\AJ_JAN\Desktop\bin\aseprite.exe`). The `aseprite-ai-artist` extension only connects if Aseprite launches after the bridge. If it reports "not attached" with no document open, close and reopen Aseprite. To check: `npx @pebbly/aseprite-ai-artist doctor`.
4. **Model:** `Gemini Pro (Thinking: High)`, in a new session (genOS kickoff tier).

## 2. Prompt to paste

```
This repo uses genOS, nested at genOS/ (there is no repo-root AGENTS.md, so it is not auto-loaded here).
Read genOS/AGENTS.md first and follow it exactly. Then run: kickoff

BOOT from genOS/brain/. The handoff state is in genOS/brain/20_PROGRESS.yaml (session_summary, working_on, known_issues);
the active milestone is M10.9 "Character & Enemy Library (Sequence 5)" in genOS/brain/50_ROADMAP.md.
The art tracker is docs/art/sequence5/characters/Characters_Library.md; art rules are genOS/brain/systems/Art.md
and docs/art/sequence2/Sequence2_StyleGuide.md (palette v2: docs/art/sequence2/EternalEchoes_Palette_v2.gpl).

Working rules for this milestone:
- All sprite work goes through the Aseprite AI Artist MCP (call preflight first). Edit a preview copy in
  ArtSource/Characters/<Name>_preview.aseprite, show me a before/after image, and only after I approve save it
  over the game file in Assets/Art/Sprites/... (DEC-004). Never edit .aseprite files on disk outside the MCP.
- Keep existing tags, frame counts, feet rows and pivots. Enemy layout: Idle 1-2, Move 3-6, Attack 7-9,
  Death 10-12, Hurt/Damage 13-14. Appending frames stretches the last tag: reset Death to 10-12 afterwards.
- Faction colours: player effects cyan + gold, enemy effects violet + red. Stay on palette v2.
- Art only: do not change gameplay code unless I ask.
- Unity: "C:/Program Files/Unity/Hub/Editor/6000.5.4f1/Editor/Unity.exe" (6000.5.4f1, never the older editor).
  Verify with EditMode tests in batch (-runTests -testPlatform EditMode); the last run was 95/95.
- Nothing is committed yet. Do not commit or push unless I say so.

First step: show me the full-size boss redraw previews waiting for approval
(ArtSource/Characters/RuinedWarden_redraw_preview.aseprite, AbyssalSovereign_redraw_preview.aseprite;
before/after docs/art/sequence5/characters/Bosses_redraw_before_after.png) and ask whether to apply them.
Then continue M10.9: the three new enemy types (corrupted knight, cursed archer, ancient guardian), then NPCs,
then player attack/dodge effect sprites. One item at a time, each shown to me before it reaches the game.
Run shutdown at the end of the session.
```

## 3. Follow-up command reference (genOS)

| Command | Use |
|---|---|
| `kickoff` | Start a work session from the brain (new session each time) |
| `shutdown` | Save state to the brain before closing; mandatory |
| `doctor` | Check and repair the brain's structure |
| `status` | Quick progress report |
| `update` | Check upstream genOS for a newer framework (currently v3.2, up to date) |
