# Graph Report - Scripts  (2026-12-16)

## Corpus Check
- Corpus is ~26,463 words - fits in a single context window. You may not need a graph.

## Summary
- 584 nodes · 1521 edges · 19 communities (14 shown, 5 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 40 edges (avg confidence: 0.81)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- Enemy AI Tasks
- Item & Skill Tabs
- UI Tab Builders
- Modal Menus & Input
- Sheet Data Importer
- Camera & Scene Setup
- Animation Builders
- HUD & Player Preview
- Player Controller
- Settings Rows
- Equipment Tab
- Map Tab
- Respawn & Screen Fade
- Pickups & Parallax
- Settings & Static Reset
- Enemy Health & Detection
- Minimap & UI Stub
- Fixed Scrollbar

## God Nodes (most connected - your core abstractions)
1. `Player` - 49 edges
2. `SlotUI` - 35 edges
3. `SettingsUI` - 33 edges
4. `TabMenuUI` - 27 edges
5. `HUDUI` - 25 edges
6. `SettingRowUI` - 24 edges
7. `SkillTabUI` - 23 edges
8. `Item` - 22 edges
9. `EquipmentTabUI` - 20 edges
10. `EquipmentSlotUI` - 19 edges

## Surprising Connections (you probably didn't know these)
- `EquipmentSlotUI` --references--> `Item`  [EXTRACTED]
  UI/EquipmentSlotUI.cs → Item.cs
- `ItemPickupPopup` --references--> `Item`  [EXTRACTED]
  UI/ItemPickupPopup.cs → Item.cs
- `ItemUI` --references--> `Item`  [EXTRACTED]
  UI/ItemUI.cs → Item.cs
- `MapMarkerUI` --references--> `Item`  [EXTRACTED]
  UI/MapMarkerUI.cs → Item.cs
- `SkillUI` --references--> `Item`  [EXTRACTED]
  UI/SkillUI.cs → Item.cs

## Import Cycles
- None detected.

## Communities (19 total, 5 thin omitted)

### Community 1 - "Enemy AI Tasks"
Cohesion: 0.06
Nodes (12): Chase2D, Facing2D, IsTargetInFront2D, Patrol2D, PlayAttack2D, TargetInReach2D, EnemyTreeBuilder, N (+4 more)

### Community 2 - "Item & Skill Tabs"
Cohesion: 0.08
Nodes (12): SkillTabSetup, ItemDetailUI, ItemTabUI, SkillDetailUI, SkillTabUI, IsPicking, SkillUI, CanSelect (+4 more)

### Community 3 - "UI Tab Builders"
Cohesion: 0.12
Nodes (7): EquipmentTabBuilder, FontAtlasRebuilder, HUDBuilder, MapTabBuilder, MarkerDef, SettingsBuilder, TabGlowSetup

### Community 4 - "Modal Menus & Input"
Cohesion: 0.07
Nodes (9): ITabContent, ItemPickupPopup, IsOpen, SettingsUI, CurrentTab, IsOpen, TabMenuUI, CurrentTab (+1 more)

### Community 5 - "Sheet Data Importer"
Cohesion: 0.11
Nodes (9): MenuUIDataImporter, Entry, Inventory, Items, Item, Mission, Skill, MissionUI (+1 more)

### Community 6 - "Camera & Scene Setup"
Cohesion: 0.10
Nodes (7): CameraSetup, MenuUISetup, ItemUI, CanSelect, Data, TabButtonUI, Tab

### Community 7 - "Animation Builders"
Cohesion: 0.14
Nodes (5): EnemyAnimatorBuilder, PlayerDashAnimBuilder, PlayerDeathAnimBuilder, PlayerHurtAnimBuilder, PlayerJumpAnimBuilder

### Community 8 - "HUD & Player Preview"
Cohesion: 0.11
Nodes (4): PlayerPreviewBuilder, HUDUI, BarFx, MenuVFXView

### Community 10 - "Settings Rows"
Cohesion: 0.13
Nodes (6): SettingRowUI, IsOn, Kind, Slider, Toggle, Value

### Community 11 - "Equipment Tab"
Cohesion: 0.18
Nodes (8): EquipmentSlotUI, CanSelect, Data, Kind, Device, Equipped, Weapon, EquipmentTabUI

### Community 12 - "Map Tab"
Cohesion: 0.22
Nodes (3): MapMarkerUI, Data, MapTabUI

### Community 13 - "Respawn & Screen Fade"
Cohesion: 0.26
Nodes (3): RespawnTrigger, ScreenFader, IsFading

### Community 15 - "Settings & Static Reset"
Cohesion: 0.21
Nodes (5): GameSettings, AmbientVolume, MasterVolume, Music, Sfx

### Community 16 - "Enemy Health & Detection"
Cohesion: 0.24
Nodes (4): TargetDetected2D, EnemyHealth, Hits, IsDead

## Knowledge Gaps
- **33 isolated node(s):** `NextAttackTime`, `Ready`, `IsDead`, `Hits`, `Items` (+28 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 103 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **5 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Player` connect `Player Controller` to `Script File Index`, `Enemy AI Tasks`, `UI Tab Builders`, `Modal Menus & Input`, `Camera & Scene Setup`, `Respawn & Screen Fade`, `Pickups & Parallax`, `Enemy Health & Detection`, `Minimap & UI Stub`?**
  _High betweenness centrality (0.136) - this node is a cross-community bridge._
- **What connects `NextAttackTime`, `Ready`, `IsDead` to the rest of the system?**
  _33 weakly-connected nodes found - possible missing edges._
- **Should `Script File Index` be split into smaller, more focused modules?**
  _Cohesion score 0.0654320987654321 - nodes in this community are weakly interconnected._
- **Why does `SettingsUI` connect `Modal Menus & Input` to `Script File Index`, `UI Tab Builders`, `Camera & Scene Setup`, `Player Controller`, `Settings Rows`, `Settings & Static Reset`, `Minimap & UI Stub`?**
  _High betweenness centrality (0.092) - this node is a cross-community bridge._
- **Should `Enemy AI Tasks` be split into smaller, more focused modules?**
  _Cohesion score 0.06120218579234973 - nodes in this community are weakly interconnected._
- **Why does `SlotUI` connect `Item & Skill Tabs` to `Script File Index`, `Sheet Data Importer`, `Camera & Scene Setup`, `Settings Rows`, `Equipment Tab`, `Map Tab`, `Minimap & UI Stub`?**
  _High betweenness centrality (0.075) - this node is a cross-community bridge._
- **Should `Item & Skill Tabs` be split into smaller, more focused modules?**
  _Cohesion score 0.07743496672716274 - nodes in this community are weakly interconnected._