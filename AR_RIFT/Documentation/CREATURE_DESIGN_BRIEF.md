# AR RIFT — Creature Design Brief

**Status:** Provisional concepts ready — **human design sign-off PENDING** before final 3D modeling.  
**Spike Model:** Procedural articulated quadruped (`ProceduralCreatureBuilder.cs`) used strictly to validate scale, doorway emergence clipping, and animation hooks.

## Three Original Concepts

### Concept 1 (RECOMMENDED): **Aetheris (Veyl-Pup)**
- **Concept Art Reference:** `Assets/Art/ConceptBriefs/aetheris_concept_ref.jpg`
- **Appearance:** Sleek stylized crystalline quadruped (~1.05 m shoulder/crest height). Slate-blue mineral armor plates with cyan-teal bioluminescent seams, floating twin crest horns, expressive oversized eyes, tapered articulated tail with glowing tip.
- **Personality:** Curious, slightly shy at first, playful once greeted.
- **Movement Style:** Light cat-like/fox-like trot with cautious pause at the doorway threshold.
- **Interaction Behaviour:** Tilts head inquisitively, performs small joyful hop, wags luminous tail tip, chirps gently.
- **Why Recommended:** High silhouette readability against both bright/dark real-world rooms AND the cool indigo pocket world; low poly-friendly armor segments optimize mobile AR shading.

### Concept 2: **Sporeling Sentinel**
- **Appearance:** Bipedal mossy lantern creature with floating fungal cap (~0.90 m tall), warm amber core light.
- **Personality:** Gentle, observant, slow-moving.
- **Trade-off:** Soft silhouette blends easily into warm indoor lighting/wooden floors; requires trickier cloth/bounce physics for cap.

### Concept 3: **Prism Drake**
- **Appearance:** Small hovering winged serpent with translucent glass-like fins (~1.2 m wingspan).
- **Personality:** Proud, energetic.
- **Trade-off:** Transparent wing overdraw hurts low-end GPU fill-rate; lacks grounded floor footsteps for convincing AR contact cues.

## Technical Asset Budgets (Target — validate on device)
| Metric | Target | Low Quality Tier |
|---|---|---|
| Triangle Count | <= 20,000 tris | LOD0 <= 12,000–20,000 (profiled) |
| Skeleton Bones | <= 40 bones | <= 40 bones |
| Texture Set | 1 × 2048 PBR set (Albedo, Normal, Mask, Emission) | 1 × 1024 variant |
| Skin Weights | Max 4 bones/vertex | Max 2–4 bones/vertex |

## Mandatory 6 Animation Slots (`CreatureAnimationClipId`)
1. `Emergence` — Cautious step through doorway threshold into real room.
2. `Idle` — Breathing, ear/crest drift, periodic curious glance.
3. `Movement` — Grounded trot inside pocket world / approaching portal.
4. `Reaction` — First-look surprise/chirp upon crossing doorway.
5. `Interaction` — Playful hop + head tilt + tail wag on player tap.
6. `Retreat` — Smooth turn/backstep retreating into the pocket world.
