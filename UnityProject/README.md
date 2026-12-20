# RIDER Battlegrounds — Unity 6 Android Track

This Unity project is developed separately from the existing React + Three.js prototype. The original web project remains untouched.

## Target design
- Futuristic open-world battle royale with a third-person camera.
- A 900-metre procedural terrain foundation with a river, exploration road, perimeter cliffs, forest clusters, a futuristic city district, ancient ruins and an abandoned research outpost.
- A custom URP terrain shader that displays the generated vertex-color elevation blend with main-light shading, fog and shadow support.
- Chunked terrain rendering: a 3×3 world grid, three LOD meshes per chunk, and a high-detail collision mesh retained per chunk. LOD switching is driven by Unity's LODGroup screen-relative thresholds.
- Distance-based renderer visibility for static forest, cliff, city, ruin and lab groups, using periodic checks and hysteresis to reduce distant prop rendering.
- Mobile graphics profiles: Low, Medium and High presets for shadow distance/quality, LOD bias, anti-aliasing and target frame rate. A conservative hardware-based recommendation is selected on first launch; a saved user selection takes priority on later launches. This code is not yet benchmarked on Android devices.
- URP material compatibility pass: bot energy cores and collectible energy shards use a shared URP/Lit-first emissive material setup with a built-in shader fallback. In-Unity shader compilation and visual checks are still required.
- Dynamic day/night cycle: a 12-minute configurable cycle rotates the directional sun and blends ambient sky/equator/ground colors, fog, reflection intensity and procedural skybox tint/exposure. Visual timing and lighting still need Unity runtime verification.
- Dynamic weather foundation: Clear, Cloudy and Rain states with smooth atmospheric fog blending and a camera-following local rain particle field. Weather can be changed at runtime through the RiderDynamicWeather.SetWeather API. The current weather system is visual only and does not alter gameplay physics or wet-surface materials.
- Ambient sky traffic: a configurable set of lightweight futuristic aircraft follows wide elliptical routes above the city, with subtle altitude drift and banking. Vehicles are visual ambience only, use no colliders, and are not player-drivable or gameplay opponents.
- Holographic city signage: configurable floating wayfinding panels with emissive frames, readable district labels, subtle light pulsing and camera-facing orientation. Signs are ambient visuals only and currently use built-in TextMesh labels rather than localized or interactive UI.
- Animated city energy displays: lightweight power kiosks with rotating emissive rings, pulsing floating cores and status labels. These are decorative city props only; they are not interactive gameplay systems and do not change player energy.
- Futuristic landing infrastructure: configurable rooftop/ground landing pads with deck markings, perimeter approach lights, pulsing beacons and parked autonomous shuttle props. These are decorative set pieces only; vehicle boarding, take-off and player transport are not implemented.
- Animated city ground traffic: a configurable set of lightweight futuristic autonomous cars follows a closed elevated-terrain route through the city, with body, cabin and emissive front/rear lights. Vehicles are ambience only, have no colliders and are not player-drivable.
- Elevated city metro: a lightweight raised circular track with paired rails, support pylons and configurable multi-car trains moving continuously around the city district. Metro cars are decorative ambience only; stations, boarding, passenger interaction and transport gameplay are not implemented.
- Futuristic metro stations: four configurable open-sided station platforms with canopy roofs, glass screens, illuminated signage, edge markers and stair access structures positioned around the elevated metro route. Stations are environmental props only; passenger AI, boarding, ticketing and train-stop behaviour are not implemented.
- Futuristic city street environment: procedural district perimeter loops, a central boulevard and a cross street with segmented asphalt, raised sidewalks, curb edges, cyan sidewalk guide strips and lane guide dashes. Street props have no colliders and use distance-based visibility; road surface alignment, navigation and mobile performance require Unity testing.
- Futuristic city street furniture: configurable bus shelters with canopies, glass panels and route displays; public benches; emissive street lamps; and public information kiosks with built-in TextMesh labels. Props share a small set of materials, have no colliders and use distance-based visibility. They are decorative only; transit, lighting gameplay and interactive information services are not implemented. Placement, text readability and mobile performance require Unity testing.
- Futuristic city parks and green spaces: two configurable landscaped park plots with central/cross walkways, stylized trees and shrubs, decorative fountain structures, park benches, low-cost emissive path lights and district labels. Props share a small material set, have no colliders and are grouped under distance-based visibility. Fountain water is a static visual surface; flowing water, particle effects, park navigation and interactive seating are not implemented. Terrain alignment, visual quality and mobile performance require Unity testing.
- Futuristic riverfront and waterfront promenade: paired riverbank walking paths follow the existing procedural river centreline, with segmented deck surfaces, emissive edge guides and low-cost promenade lamps. Three configurable pedestrian viewing bridges span the river, with glass-style railings, illuminated centre guides and approach decks; additional viewing platforms overlook the water. Structures share a small material set, use distance-based visibility and have no colliders. These are decorative environment structures only; pedestrian navigation, bridge physics, water flow effects and interaction are not implemented. River alignment, terrain placement and mobile performance require Unity testing.
- Futuristic district gateway lighting: four configurable district entrance frames with cyan guide strips, low-cost point lights without shadows, distance-based visibility and emissive beacon intensity that adapts to the day/night cycle. These are visual navigation landmarks only; they do not define gameplay boundaries or interact with players. Unity lighting, placement and mobile performance remain unverified.
- Detailed futuristic tower architecture: adds sky-lobby glass belts, upper/lower framing, vertical facade accent strips, rooftop service decks, equipment housings and beacon details to the existing city towers. Detail props use shared materials, no colliders and distance-based visibility; Unity visual and mobile performance checks are still outstanding.
- Pedestrian city skybridges: configurable elevated walkways extend outward from metro stations, with structural side frames, glass railings, illuminated guide strips and small destination plazas. These are decorative environment structures only; pedestrian navigation, NPC foot traffic and interactive building access are not implemented.
- Early player movement, touch-input bridge and shrinking safe-zone prototype.

## Open the project
1. Install Unity 6.0.0f1 through Unity Hub.
2. Include Android Build Support, Android SDK & NDK Tools, and OpenJDK.
3. Open this `UnityProject` folder in Unity Hub.
4. After Unity finishes importing packages, use **RIDER → Generate Starter Open World Scene**.
5. Open `Assets/Scenes/RIDER_OpenWorld.unity` and press Play.

## Current milestone status
- Procedural world and exploration layout: foundation only; terrain vertex-color shading, static-prop distance visibility and chunked three-level terrain LOD are implemented in code, but high-resolution art and in-Unity visual verification remain outstanding.
- Player: capsule placeholder with third-person movement; not final character art or animation.
- Safe zone: shrinking ring prototype; damage, match flow and multiplayer are not implemented yet.
- Android APK: not built or verified.
- Weather, day/night, ambient sky traffic, holographic signage, city energy displays, landing infrastructure, animated ground traffic, elevated metro, metro stations and pedestrian skybridges: code foundations committed; Unity compile, visual behaviour, prop placement, text readability and mobile performance remain unverified.

## Art and asset policy
Final character, environment, animation, audio and VFX assets will be selected from suitable sources only after their license, attribution requirements, file size and Android performance suitability are checked. The project will not claim third-party assets are editable or redistributable unless their license allows it.
