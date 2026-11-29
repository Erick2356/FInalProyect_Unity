# Ruinas del vacío · Rediseño y jugabilidad de Level2

**28 de noviembre de 2026 · Unity 6000.3.22f1.** El rediseño conserva la escena, el jugador, las cámaras, el HUD, los managers y los recursos visuales de la fase 2.2. Se reutilizaron las doce plataformas y se añadieron seis. El nuevo trazado gira hacia el norte, vuelve hacia el oeste y desciende hacia la arena situada al sur. Su envolvente vertical es de **9,50 m**.

## Archivos

| Archivo o carpeta | Trabajo |
| --- | --- |
| [Level2.unity](Assets/Scenes/Level2.unity) | Trazado, rutas, portada y luces de la arena, apariciones, referencias y primera colocación de enemigos |
| [NavMesh-Level2.asset](Assets/Level2/Navigation/NavMesh-Level2.asset) | Bake de los colliders de las catorce islas fijas y barreras permanentes |
| [MovingPlatform.cs](Assets/Scripts/MovingPlatform.cs) y [PlatformRider.cs](Assets/Scripts/PlatformRider.cs) | Movimiento periódico y transporte con el CharacterController existente |
| [EnemySpawner.cs](Assets/Scripts/EnemySpawner.cs) | Reserva de apariciones, selección aleatoria, anticipación y oleadas |
| [Enemy.cs](Assets/Scripts/Enemy.cs) y [LevelManager.cs](Assets/Scripts/LevelManager.cs) | Reglas optativas de alcance local de Warrok, lectura del registro y activación del portal al resolver la victoria |
| [Assets/Level2/Prefabs](Assets/Level2/Prefabs/) | `Warrok_Base`, `Warrok_Explorer`, `Warrok_Warrior`, `Warrok_Guardian`, `Warrok_SpawnCue` y `Destructible_VoidStone` |
| [Assets/Level2/Materials](Assets/Level2/Materials/) | Materiales locales `Warrok_Explorer`, `Warrok_Warrior`, `Warrok_Guardian` y `RockCluster_Void` |
| [Respaldo Fase 2.3](Backups/Fase2.3-20261128-194108/) | Escena y meta previos de Level2, NavMesh de Level2, `Enemy.cs` y `LevelManager.cs` |

## Trazado y medidas

Las coordenadas Y son las caras superiores del collider. Las dimensiones están en metros y corresponden al ancho X y profundidad Z de los `BoxCollider` en el espacio del mundo. Todos tienen 0,42 m de espesor y están en la capa `Default`. La última columna registra la distancia horizontal mínima entre bordes y el desnivel de llegada. Para las móviles se midió la entrada en `Start` y la salida en `End`.

| Plataforma | Zona | Centro en reposo o Start (X, Y, Z) | Huella X × Z | Hueco desde anterior · desnivel |
| --- | --- | --- | --- | --- |
| P01 | Santuario olvidado | (0,00; 0,00; 0,00) | 8 × 7 | Inicio |
| P02 | Santuario olvidado | (9,10; 0,45; 0,90) | 8 × 9 | 1,10 · +0,45 |
| P03 | Santuario olvidado | (18,05; 0,98; 2,40) | 7,5 × 7,5 | 1,20 · +0,53 |
| P04 | Santuario olvidado | (24,55; 0,98; 2,40) | 4 × 5 | 0,75 · 0,00 |
| P05 | Ascenso de las ruinas | (36,55; 1,52; 3,20) | 8 × 8 | 0,75 · +0,54 |
| P06 | Ascenso de las ruinas | (36,80; 2,10; 12,45) | 8 × 8,7 | 0,90 · +0,58 |
| P07 | Ascenso de las ruinas | (36,80; 2,10; 20,05) | 5 × 5 | 0,75 · 0,00 |
| P08 | Ascenso de las ruinas | (36,80; 6,45; 27,55) | 9 × 8,5 | 0,75 · 0,00 |
| P09 | Abismo fragmentado | (34,90; 7,05; 36,70) | 8 × 8,2 | 0,80 · +0,60 |
| P10 | Abismo fragmentado | (28,15; 7,05; 36,70) | 4 × 5 | 0,75 · 0,00 |
| P11 | Abismo fragmentado | (15,50; 9,50; 38,20) | 8 × 8 | 0,75 · +0,55 |
| P12 | Abismo fragmentado | (6,30; 8,88; 37,10) | 8 × 9 | 1,20 · −0,62 |
| P13 | Fortaleza suspendida | (−2,85; 9,35; 35,10) | 8,2 × 8 | 1,05 · +0,47 |
| P14 | Fortaleza suspendida | (−2,85; 9,35; 27,85) | 4 × 5 | 0,75 · 0,00 |
| P15 | Fortaleza suspendida | (−9,00; 8,70; 20,35) | 8 × 8,5 | 0,75 · −0,65 |
| P16 | Fortaleza suspendida | (−9,40; 9,30; 11,00) | 7,5 × 8,5 | 0,85 · +0,60 |
| P17 | Fortaleza suspendida | (−11,80; 8,67; 1,25) | 8 × 8 | 1,50 · −0,63 |
| P18 | Núcleo del vacío | (−11,80; 8,12; −15,00) | 22 × 22 | 1,25 · −0,55 |

El controlador de Level2 mantiene marcha **2 m/s**, sprint **5,335 m/s**, tasa de cambio de velocidad **10**, altura nominal de salto **1,2 m** y gravedad **−15 m/s²**. El CharacterController conserva radio **0,28 m**, altura **1,8 m**, pendiente límite **45°**, escalón **0,25 m** y skin **0,02 m**. La prueba de suelo sigue usando la máscara **Default**. El salto teórico sale a 6 m/s verticales, pero el trazado se validó con la aceleración y el salto reales, sin cambiar esos parámetros.

| Móvil | Tipo | End (X, Y, Z) | Pico de velocidad | Ida y vuelta |
| --- | --- | --- | ---: | ---: |
| P04 | Horizontal con deriva lateral | (29,80; 0,98; 3,20) | 1,30 m/s | 12,83 s |
| P07 | Elevador vertical | (36,80; 6,45; 20,05) | 1,10 m/s | 12,42 s |
| P10 | Diagonal ascendente | (22,25; 8,95; 38,20) | 1,30 m/s | 15,41 s |
| P14 | Transversal | (−9,00; 9,35; 27,85) | 1,35 m/s | 14,31 s |

Las cuatro rutas se editan mediante `Start`, `End` y `speed` en el Inspector. El giro sinusoidal reduce suavemente la velocidad en los extremos y mantiene el ciclo sin esperas. `PlatformRider` detecta el apoyo por sondeo antes de que se mueva la plataforma y aplica un solo desplazamiento de base. De este modo, Starter Assets conserva su propia llamada a `CharacterController.Move` y su referencia de velocidad para acelerar. Las plataformas se distinguen por el borde y los cristales violetas.

## Combate, apariciones y arena

| Warrok | Impactos | Daño por golpe | Velocidad | Escala | Aspecto |
| --- | ---: | ---: | ---: | ---: | --- |
| Explorador | 3 | 5 | 3,5 m/s | 0,88 | Tinte cian con emisión |
| Guerrero | 5 | 10 | 3,0 m/s | 1,00 | Tinte violeta con emisión |
| Guardián | 8 | 15 | 2,2 m/s | 1,10 | Tinte ámbar con emisión |

El prefab base conserva el modelo, Animator Controller, clips Walk, Attack y Death, NavMeshAgent, colliders, audio de muerte y **20 puntos** por baja. Se conservaron los cuatro objetos Warrok originales de la escena y se añadieron ocho. La opción `requireLocalEngagement`, marcada solo en las instancias y prefabs de Level2, exige un camino completo hasta la superficie del jugador. Para atacar exige además una diferencia vertical de hasta 0,65 m y línea de visión libre de muros y props.

| Sector | Warrok iniciales | Isla de aparición | Cupo dinámico |
| --- | --- | --- | --- |
| Santuario | 2 en P02 | P02 · SpawnZone_01 | 1 |
| Ascenso | 1 en P05 y 2 en P06 | P06 · SpawnZone_02 | 1 |
| Abismo | 1 en P08 y 1 en P09 | P09 · SpawnZone_03 | 2 de base y hasta 2 adicionales |
| Fortaleza | 1 en P12, 1 en P13 y 1 en P15 | P13 · SpawnZone_04 | 2 de base y hasta 2 adicionales |
| Núcleo | 2 guardianes en P18 | P18 · SpawnZone_05 | 4 en dos pares |
| **Total** | **12** | **5 zonas** | **12** |

Al comenzar, el generador reserva doce bajas futuras y distribuye dos cupos adicionales de forma aleatoria entre Abismo y Fortaleza. Sortea una zona entre las visitadas, con cupo y cercanas al avance por el orden de plataformas. El filtro de cuatro plataformas y 32 m evita tratar como vecinos dos extremos cercanos en línea recta del trazado en zigzag. La aparición elige posiciones al azar, consulta `NavMesh.SamplePosition` con el tipo de agente adecuado, comprueba que el punto pertenezca a la isla y exige un camino hasta el ancla del sector. Un sondeo de cápsula y una distancia mínima al jugador de 2,1 m protegen el punto. El círculo anuncia la aparición durante **0,65 s** y se revalida el espacio al terminar. Un intento fallido conserva la reserva.

El segundo par de la arena se mantiene en espera hasta que muera el primero. Cada par incluye al menos un guardián dinámico. P18 conserva el arco, las torres y el portal azul. Se añadieron dos columnas bajas, coberturas y una luz azul local. El portal comienza desactivado y se activa cuando el HUD anuncia victoria, tras eliminar a todos los enemigos con cero apariciones pendientes.

Los **20 obstáculos** son diez de un impacto y diez de tres. Cada uno da **10 puntos** y reutiliza `Obstacle`, partículas y audio de la fase anterior. Hay dos bloqueos obligatorios en cada una de P02, P06, P08, P12 y P15. Tienen muros laterales y carving local que libera el espacio de navegación al destruirlos. Las otras diez piezas sirven de cobertura o elementos destructibles fuera del corredor principal. En P05 y P13 se reutilizó [RockCluster](Assets/LowPolyMedievalStarterPack/Prefabs/RockCluster.prefab) como variante de roca rompible con el mismo collider sólido de una cobertura.

La navegación utiliza el bake de las catorce islas fijas, separado por huecos. Los cuatro colliders móviles, VFX y decorado no transitable quedan fuera. El patrón artístico conserva islas, ruinas, vegetación seca, luces azul y violeta, cristales y bloom local.

## Validación en Unity MCP

El recorrido integrado comenzó en el punto de inicio normal de P01 y llegó a P18 sin reposicionar al jugador. La prueba automatizó la entrada de Starter Assets y esperó el atraque, el despegue y el aterrizaje del controlador real para cada transición. Para controlar la duración de la prueba invocó los impactos de enemigos y el método real de disparo contra las coberturas visibles. Las comprobaciones focalizadas de combate y de la segunda oleada se iniciaron con posiciones de prueba y no se contabilizan como saltos.

| Requisito | Resultado observado |
| --- | --- |
| 17 saltos obligatorios | **17 de 17** en una pasada continua. Incluye ocho transiciones de embarque y salida y nueve transiciones entre islas fijas |
| Cuatro móviles | Se abordaron, transportaron al jugador y permitieron saltar a destino. Los tramos medidos con el jugador encima fueron **5,02 / 3,95 / 6,09 / 5,86 m** para P04, P07, P10 y P14. La deriva observada sin entrada fue como máximo **0,03 / 0,07 / 0,04 / 0,02 m**, respectivamente |
| Elevador | Se mantuvo al jugador sobre P07 durante una subida y un descenso, con apoyo confirmado en el tramo bajo. En la subida siguiente se saltó con éxito a P08 |
| NavMesh | Las **14** islas fijas dieron una muestra válida. Los **12** agentes iniciales estaban sobre la malla en Play Mode. Las cinco anclas del generador dieron muestras válidas. La consulta P01→P02 produjo `PathPartial`, coherente con islas desconectadas |
| Enemigos y aleatoriedad | Dos pasadas completas generaron 12 enemigos cada una, con reparto **1/1/3/3/4** y **1/1/2/4/4**. Las cinco zonas participaron. La pasada final del recorrido registró **24 bajas**, cero vivos y cero reservas |
| Oleadas de arena | En la prueba focalizada, tras dos segundos seguía habiendo **dos generados y dos vivos**, con el portal apagado. Tras derrotarlos, el generador llegó a cuatro y el portal continuó apagado mientras quedaban enemigos o reservas |
| Victoria | En la pasada integrada se mostró **¡VICTORIA FINAL!** y se encendió el portal con el registro vacío. No se observó victoria durante apariciones pendientes |
| Diez bloqueos y veinte obstáculos | El CharacterController quedó detenido en los **10 de 10** bloqueos antes de disparar. El recorrido atravesó los diez después de romperlos. Durante la misma sesión se destruyeron 16 objetos en ruta y cuatro coberturas con puntería específica. El HUD sumó **680 puntos** por 24 bajas y 20 destrucciones. Tras el último cambio visual, las dos rocas se volvieron a romper con tres impactos y dieron 20 puntos entre ambas |
| Combate y animaciones | En persecución se observó **Walk** y velocidad medida de **3,39 m/s** en un explorador. En alcance libre entró en **Attack** y la vida bajó de 100 a 95. Con un bloqueo sólido interpuesto y con una diferencia de altura de 1,10 m, la vida se mantuvo en 100 y el enemigo no entró en ataque. Se observó el estado **Death** y 20 puntos al eliminar al explorador |
| Vida, barra y derrota | Tras 35 de daño la barra mostró proporción **0,65**. El daño letal mostró el contador desde **10** y `Time.timeScale = 0`. Se observó recarga tras **10,58 s**, con tiempo **1**, salud **100**, puntaje **0**, doce iniciales y doce reservas |
| Regresión Level1 → Level2 | Los cuatro Warrok de Level1 conservaron la rama anterior de combate y dieron **80 puntos**. Su derrota cargó Level2 con salud **100**, puntaje **0**, doce enemigos iniciales y doce reservas. Level1 se abrió para la prueba sin guardar la escena |
| Compilación y consola | La consulta final de Unity MCP devolvió **0 errores** y una advertencia de tiempo de espera de Account API del editor. En el primer intento se detectó la creación prematura del `NavMeshPath` del spawner. Se movió a `Start` y se repitió la prueba integral |

Queda pendiente una partida manual con ratón y teclado para ajustar la dificultad percibida, una compilación ejecutable y pruebas con otros límites de FPS. El recorrido automatizado verifica alcance y transporte con el motor real. Los tiempos de reacción y puntería humana quedan fuera de esa medición.

## Integridad de Level1

Git estaba limpio al inicio. La escena y el bake de Level1 conservaron exactamente sus huellas SHA-256. No hubo diferencias en paquetes, materiales de proveedores ni ajustes globales de URP. Los archivos compartidos conservan los valores predeterminados de Level1 y las referencias nuevas se configuraron exclusivamente en Level2. No se hicieron commits ni operaciones remotas.

| Archivo | SHA-256 inicial y final |
| --- | --- |
| [Level1.unity](Assets/Scenes/Level1.unity) | `E5C4F0CB570E525A2AFF40FDE91DB6C6326ABA593A12E5AB6F866A4BDEBDBADD` |
| [NavMesh-Platforms.asset](Assets/Scenes/Level1/NavMesh-Platforms.asset) | `0112FF59A889F4CF6F2D05CD942C216FAED38A3BF9A40A6B92E2C61F3C67833E` |

La huella de Level2 antes del trabajo fue `B7D768254F4D60327E071B67A92166567392BBCF6DB11D6EDBC27669A00D3D31`. La escena guardada quedó con `04190B3C5AD2A8E8F0ADB1C73D020CF114E324ECCE22A2DFD3466ACC2C6A831C`.

## Capturas

- [Vista superior · Scene View](Capturas_Level2_Fase_2_3/01_Vista_Superior.png)
- [Vista lateral · Scene View](Capturas_Level2_Fase_2_3/02_Vista_Lateral.png)
- [Combate con un explorador · Game View](Capturas_Level2_Fase_2_3/03_Combate_GameView.png)
- [Arena final y portal de victoria · Game View](Capturas_Level2_Fase_2_3/05_Arena_Final_GameView.png)
