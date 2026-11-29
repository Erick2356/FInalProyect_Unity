# Ruinas del vacío · Implementación de Level2, fase 2.2

**28 de noviembre de 2026 · Unity 6000.3.22f1 · URP 17.3.0.** El escenario quedó guardado en [Level2.unity](Assets/Scenes/Level2.unity), índice de compilación **1**. El recorrido contiene doce plataformas, cinco zonas de aparición, cuatro Warrok existentes reubicados y una arena de 18 × 18 m con portal azul. Las tres losas móviles quedan colocadas en su primer atraque y tienen puntos de recorrido para la fase siguiente.

## Protección y archivos

Git estaba limpio al iniciar. Se verificaron las huellas SHA-256 antes y después de la implementación.

| Archivo | SHA-256 antes y después |
| --- | --- |
| `Assets/Scenes/Level1.unity` | `E5C4F0CB570E525A2AFF40FDE91DB6C6326ABA593A12E5AB6F866A4BDEBDBADD` |
| `Assets/Scenes/Level1/NavMesh-Platforms.asset` | `0112FF59A889F4CF6F2D05CD942C216FAED38A3BF9A40A6B92E2C61F3C67833E` |

El [respaldo previo](Backups/Fase2.2-20261128-181942/) incluye `Level2.unity` y su `.meta`. La escena respaldada tiene SHA-256 `C6C37C115E2A7F14329E8A89950B1D97885A06F35E56F7ACC7780B3BAD9FA4D9`. La escena final tiene SHA-256 `267559944DD476DB0849D2B99BBD36F16BDB54CBA24F7D050F867EE25410ACDC`.

| Archivo o carpeta | Cambio |
| --- | --- |
| [Assets/Scenes/Level2.unity](Assets/Scenes/Level2.unity) | Ambiente, plataformas, destructibles, posiciones, iluminación y navegación |
| [Assets/Level2/Materials](Assets/Level2/Materials/) | 33 materiales y la textura local de piedra `SlateCourse.asset` |
| [Assets/Level2/Prefabs](Assets/Level2/Prefabs/) | Doce mallas biseladas `P01_Bevel.asset` a `P12_Bevel.asset` y cuatro prefabs propios, `Gate_Crates`, `Gate_Barrels`, `Destructible_Crate` y `Destructible_Barrel` |
| [Assets/Level2/Lighting/Void_Volume.asset](Assets/Level2/Lighting/Void_Volume.asset) | Perfil local de Bloom |
| [Assets/Level2/Navigation/NavMesh-Level2.asset](Assets/Level2/Navigation/NavMesh-Level2.asset) | Bake propio para agente de tipo 0 |
| [Capturas_Level2](Capturas_Level2/) | Cuatro vistas de revisión de la escena y del juego |

Los assets y carpetas nuevos tienen sus `.meta` de Unity. La comprobación del árbol de trabajo no encontró diferencias en scripts, paquetes ni ajustes globales. Tras renderizar, Git llegó a mostrar un estado transitorio para `ProjectSettings/URPProjectSettings.asset`. Su identificador de contenido en disco coincidió byte a byte con el de HEAD, `61fe00df374ad31413f3cb35ecafa8c4ab7c8887`. Las herramientas de escena se ejecutaron únicamente sobre `Level2`. No se hicieron commits ni operaciones remotas.

## Escenario y plataformas

La jerarquía conserva los siete objetos raíz. `Environment` organiza `Platforms/StaticPlatforms`, `Platforms/MovingPlatforms`, `Ruins`, `Vegetation`, `DecorativeIslands`, `MagicEffects`, `Lighting`, `Navigation` y `KillZone`. `Enemies`, `Obstacles`, `Managers`, `Player`, `UI` y `EventSystem` siguen como sistemas independientes.

Cada plataforma usa una isla o una roca importada como cuerpo visible, una cubierta biselada de malla propia y un `BoxCollider` invisible de **0,42 m** de espesor en capa **Default**. La coordenada Y corresponde a la cara superior del collider. Z introduce desplazamientos laterales y mantiene corredores de salto donde las superficies se solapan en ese eje. Los huecos marcados como atraque corresponden al extremo de recorrido previsto.

| Plataforma | Función | Centro (X, Y, Z) | Superficie X × Z, m | Hueco X desde la anterior, m |
| --- | --- | --- | ---: | ---: |
| P01 | Isla inicial con arco | (0,00; 0,00; 0,00) | 8 × 7 | Inicio |
| P02 | Primer patio de combate | (10,00; 0,00; 1,40) | 8 × 9 | 2,00 |
| P03 | Atrio de embarque | (20,20; 0,20; 0,00) | 8 × 7 | 2,20 |
| P04 | Losa móvil preparada | (27,90; 0,20; −0,40) | 4 × 5 | 1,70 en atraque |
| P05 | Patio de ruinas | (42,00; 0,00; −2,40) | 8 × 10 | 1,70 en atraque |
| P06 | Segundo embarque | (52,10; 0,25; −1,20) | 8 × 7 | 2,10 |
| P07 | Losa móvil preparada | (59,70; 0,25; −0,60) | 4 × 5 | 1,60 en atraque |
| P08 | Patio de menhires | (74,20; −0,10; 2,10) | 8 × 10 | 1,70 en atraque |
| P09 | Cornisa de tercer embarque | (84,40; 0,15; 1,10) | 8 × 7 | 2,20 |
| P10 | Losa móvil preparada | (92,00; 0,15; 0,60) | 4 × 5 | 1,60 en atraque |
| P11 | Antesala | (106,30; 0,00; −1,60) | 8 × 10 | 1,70 en atraque |
| P12 | Arena y arco del portal | (121,50; −0,20; 0,50) | 18 × 18 | 2,20 |

Cada `Pxx_Route` tiene `Start` y `End` en coordenadas de escena. Las velocidades corresponden al plan para la fase siguiente. El periodo de ida y vuelta considera el desplazamiento lateral y no incluye pausas.

| Losa | Fin (X, Y, Z) | Velocidad prevista | Periodo previsto |
| --- | --- | ---: | ---: |
| P04 | (34,30; 0,20; −2,40) | 0,55 m/s | 24,4 s |
| P07 | (66,50; 0,25; 2,10) | 0,60 m/s | 24,4 s |
| P10 | (98,60; 0,15; −1,60) | 0,55 m/s | 25,3 s |

El jugador comienza en **(−2,50; 0,08; 0,00)** orientado al recorrido. Se conservan el personaje, Animator, CharacterController, Input System, cámaras y seguimientos, Canvas, HUD, audio, EventSystem, scripts y managers. En la cámara principal de Level2 se ajustaron el color de fondo y las opciones locales de posprocesado, con **Stop NaNs** para evitar el artefacto cian observado con Bloom. `KillZone` conserva su referencia al GameManager y cubre el recorrido bajo las islas.

## Arte, prefabs y materiales

| Paquete | Prefabs utilizados | Aplicación |
| --- | --- | --- |
| Floating Islands - vol.1 | [Island 1](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 1.prefab>), [Island 2](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 2.prefab>), [Island 3](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 3.prefab>), [ROCK 1](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK 1.prefab>) | Cuerpos de las plataformas y siluetas decorativas sin colisión |
| WOODLAND | [RuinedArchway](Assets/LowPolyMedievalStarterPack/Prefabs/RuinedArchway.prefab), [RuinedWall](Assets/LowPolyMedievalStarterPack/Prefabs/RuinedWall.prefab), [CastleTower](Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower.prefab), [CastleWall](Assets/LowPolyMedievalStarterPack/Prefabs/CastleWall.prefab), [WoodenCrate](Assets/LowPolyMedievalStarterPack/Prefabs/WoodenCrate.prefab), [WoodenBarrel](Assets/LowPolyMedievalStarterPack/Prefabs/WoodenBarrel.prefab) | Hitos de piedra, parapetos, coberturas y bloqueos destructibles |
| Nature Free | [PT_Menhir_Rock_02](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Menhir_Rock_02.prefab>), [PT_Pine_Tree_03_dead](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_dead.prefab>), [PT_Generic_Shrub_01_dead](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_dead.prefab>) | Menhires y vegetación seca |
| Magic Effects FREE | [Portal blue](<Assets/Hovl Studio/Magic effects pack/Prefabs/Portals/Portal blue.prefab>), [Magic circle 2](<Assets/Hovl Studio/Magic effects pack/Prefabs/Magic circles/Magic circle 2.prefab>), [Crystal effect blue](<Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Crystal effect blue.prefab>) y el modelo [Crystal1](<Assets/Hovl Studio/Magic effects pack/Models/Crystal1.fbx>) | Portal, círculos de aparición, energía ambiental y lectura de plataformas |

Las instancias de ruinas, madera, menhires y vegetación usan copias locales **URP/Lit**. Las familias adaptadas son `RuinedArchway_Mat`, `RuinedWall_Mat`, `CastleTower_Mat`, `CastleWall_Mat`, `WoodenCrate_Mat`, `WoodenBarrel_Mat`, `PT_Rocks_mat`, `PT_Pine_Tree_Trunk_Mat` y `PT_Generic_Tree_Trunk_mat`. Las copias trasladan las texturas y colores expuestos por el material original, además de normales y parámetros metálicos cuando están disponibles.

Las copias para partículas usan **URP/Particles/Unlit**. Incluyen `Circle`, `Point`, `Smoke26`, `DistortionPoint`, `MagicCircle2`, `Mask1`, `Crystal1`, `Flare`, `GlowFree1` y el material de partículas por defecto usado por una instancia. Se trasladaron textura, tinte, recorte y mezcla disponibles. Los efectos resultantes se ven en la escena y el portal es visible en Game View. La adaptación de `DistortionPoint` reproduce su aporte mediante mezcla de partículas y no garantiza equivalencia con la distorsión del shader original.

`Island_Slate`, `Deck_Stone`, `Deck_Edges`, `Deck_Violet`, `Void_Cyan` y `Void_Violet` definen roca, cubiertas, aristas y cristales. La iluminación local usa una luz azul fría con sombras, relleno violeta y puntos de luz en los hitos. El fondo y la niebla exponencial de color **#101324** separan la ruta del vacío. El Volume exclusivo aplica Bloom con intensidad **0,37** y umbral **1,05**. Los archivos de los proveedores, el paquete de conversión de Nature y el URP global quedan intactos.

## Destructibles y navegación

Cada uno de los **15 destructibles** tiene collider sólido, `Obstacle.cs`, recompensa de **10 puntos**, el [efecto de destrucción](Assets/Prefabs/DestroyEffect.prefab) y [Explosion.wav](Assets/Audio/Destruction/Explosion.wav). Son **ocho cajas de un disparo** y **siete barriles de tres disparos**. P02, P03, P05, P08 y P11 tienen dos bloqueos cada una. Los pasos laterales quedan cerrados por muros y parapetos, y el centro se abre al destruir la caja y el barril. Las otras cinco piezas quedan fuera del corredor de carrera y aterrizaje, una en P06 y cuatro en P12.

Los cuatro Warrok originales se conservaron y se colocaron en P02, P05, P08 y P11. La superficie de navegación recoge colliders con `NavMeshModifier` de plataformas fijas y barreras permanentes de piedra. Los destructibles, plataformas móviles, decorado sin colisión, efectos y `KillZone` quedan fuera de las fuentes de bake. Cada isla fija tiene su zona navegable propia.

| Zona | Plataforma | Posición del marcador (X, Y, Z) | Resultado del muestreo |
| --- | --- | --- | --- |
| SpawnZone_01 | P02 | (12,25; 0,00; 3,90) | Posición válida en la isla |
| SpawnZone_02 | P05 | (44,25; 0,00; −4,90) | Posición válida, ajustada a Z ≈ −4,67 |
| SpawnZone_03 | P08 | (76,45; −0,10; 4,60) | Posición válida en la isla |
| SpawnZone_04 | P11 | (108,55; 0,00; −4,10) | Posición válida en la isla |
| SpawnZone_05 | P12 | (124,30; −0,20; 4,60) | Posición válida en la isla |

Los cinco marcadores tienen un círculo visible. En la fase siguiente, el generador deberá muestrear en la misma isla, comprobar solapamientos, reservar los diez enemigos dinámicos mediante `LevelManager` y registrar cada instancia cuando aparezca. El portal final funciona como hito visual. La victoria actual sigue contando los cuatro enemigos colocados.

## Pruebas y estado de los requisitos

| Área | Resultado comprobado |
| --- | --- |
| Protección de Level1 | Escena y NavMesh con hashes idénticos antes y después |
| Estado de Unity | Level2 guardado. Unity MCP devolvió **0 errores** y una advertencia de Account API del editor, ajena a la escena |
| Assets y referencias | Cero mallas faltantes en los renderers inspeccionados del entorno. Cero problemas de shader detectados en sus materiales y cero referencias faltantes en los campos comprobados de disparo, vida y Game Over |
| Visual | Revisadas las capturas de entrada y arena sin objetos magenta visibles. El artefacto cian inicial del personaje desapareció al habilitar Stop NaNs con el mismo Bloom |
| Saltos fijos | Pasaron **P01→P02, P02→P03, P05→P06, P08→P09 y P11→P12**. En Play Mode, se colocó al personaje en el tramo de carrera y se aplicó entrada de sprint y salto al controlador real. Se observó el aterrizaje en el destino |
| Bloqueos obligatorios | El CharacterController se detuvo en **10 de 10** pasos al intentar cruzar el centro y atravesó esos mismos diez pasos después de destruir los bloqueos. Se añadieron parapetos para cerrar los desvíos laterales |
| Disparos y puntaje | El rayo central encontró **15 de 15** objetivos. Se invocó el método real de disparo de `PlayerShooter` con una cámara colocada para cada prueba. Los 15 objetos se destruyeron con los impactos configurados y el HUD mostró **150 puntos** |
| Enemigos | Los cuatro agentes originales devolvieron `isOnNavMesh = true` en Play Mode. Los cinco puntos de aparición pasaron `NavMesh.SamplePosition` en el bake final |
| Vida y derrota | `TakeDamage(15)` mostró **85 de vida**. El daño letal mostró la cuenta desde 10 con tiempo en pausa. Unity recargó Level2 tras **10,49 s** observados, con tiempo en **1**, vida **100** y puntaje **0** |
| Victoria | Tras derrotar a los cuatro Warrok en una ejecución de prueba, se mostró **¡VICTORIA FINAL!** y **80 puntos** |
| Movimiento y spawner | Preparados los puntos de las tres rutas y las cinco zonas. La implementación de movimiento y generación dinámica queda para la próxima fase |

Las pruebas de salto cubrieron los cinco huecos entre plataformas fijas en sentido de avance. Quedan pendientes el transporte del jugador y los saltos de ida y vuelta en las losas, una partida completa con entradas manuales, una prueba del ejecutable y el perfilado de la última oleada con los diez enemigos dinámicos.

## Capturas

- [Vista general del recorrido · Scene View](Capturas_Level2/05_General_Final_SceneView.png)
- [Entrada y HUD · Game View](Capturas_Level2/02_Acceso_GameView.png)
- [Arena final y portal · Game View](Capturas_Level2/06_Arena_Final_GameView.png)
- [Arena final · Scene View](Capturas_Level2/07_Arena_Final_SceneView.png)
