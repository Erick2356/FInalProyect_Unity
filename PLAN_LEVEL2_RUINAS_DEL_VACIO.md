# Ruinas del vacío · Inventario y plan de Level2

**Fase 2.1 · 28 de noviembre de 2026.** El nivel se propone como un recorrido de doce plataformas suspendidas que termina en una arena de piedra. Las islas de Mid Moon ya ofrecen una base visual utilizable con URP. El arco medieval y dos muestras de Nature se renderizaron en magenta y requieren resolver sus materiales antes de decorar. El portal azul pasó una prueba aislada de visibilidad. La implementación queda pendiente de autorización.

## 1. Estado del proyecto

- Unity MCP reportó **Unity 6000.3.22f1**, destino Windows de 64 bits y [Level2](Assets/Scenes/Level2.unity) activo en modo edición, guardado y con siete objetos raíz. El proyecto usa **URP 17.3.0**, [High_PipelineAsset](<Assets/Starter Assets/Runtime/Settings/High_PipelineAsset.asset>) como pipeline efectivo, calidad Ultra, AI Navigation 2.0.17 e Input System 1.20.0.
- La auditoría inicial precede a la fase 1. Ahora [LevelManager](Assets/Scripts/LevelManager.cs) comparte el mensaje del HUD con [GameManager](Assets/Scripts/GameManager.cs), contabiliza bajas y permite reservar enemigos futuros. El índice de compilación de `Level1` es **0** y el de `Level2` es **1**. `Level1` apunta a `Level2` y conserva desactivada la salida antigua. `Level2` tiene destino vacío para mostrar la victoria final.
- `Level2` conserva la ambientación Inferno World, cuatro Warrok colocados y la superficie bajo `Environment/Platforms` que referencia [el bake de Level1](Assets/Scenes/Level1/NavMesh-Platforms.asset). El trazado propuesto requiere un bake propio.
- Al iniciar, Git mostraba cambios previos en `FInalProyect_Unity.slnx` y los cuatro árboles recién importados con sus `.meta` sin seguimiento. El HEAD observado era `036bb8a`. Los hashes de ambas escenas se comprobaron al cerrar la inspección.

## 2. Inventario y compatibilidad

Los recuentos corresponden a archivos presentes bajo cada raíz. Los materiales incrustados se indican aparte. El catálogo al final contiene todos los prefabs, materiales, FBX y shaders disponibles como archivos.

| Paquete | Raíz exacta | Prefabs | Materiales | FBX | Shaders propios |
| --- | --- | ---: | ---: | ---: | ---: |
| Floating Islands - vol.1 | [Assets/Mid Moon Studio/Floating Islands - vol 1](<Assets/Mid Moon Studio/Floating Islands - vol 1>) | 49 | 1 externo y `BASE` incrustado | 1 | 0 |
| WOODLAND - FREE - Low Poly Medieval Ruins | [Assets/LowPolyMedievalStarterPack](Assets/LowPolyMedievalStarterPack) | 20 | 72 | 20 | 0 |
| Low Poly Environment - Nature Free | [Assets/Polytope Studio](<Assets/Polytope Studio>) | 36 | 19 | 30 | 7 |
| Magic Effects FREE | [Assets/Hovl Studio/Magic effects pack](<Assets/Hovl Studio/Magic effects pack>) | 76 | 34 | 4 | 0 |

### Floating Islands

`Island 1`, `Island 2` y `Island 3` comparten el modelo [floating island1.fbx](<Assets/Mid Moon Studio/Floating Islands - vol 1/Meshes/floating island1.fbx>) como archivo fuente, con varias mallas. También hay rocas, pinos, palmeras, troncos, setas, estructuras, un puente, un faro y una fogata. El material incrustado `BASE` usa **URP/Lit** y la muestra se dibujó sin magenta. [Fire-mat.mat](<Assets/Mid Moon Studio/Floating Islands - vol 1/Materials/Fire-mat.mat>) usa **URP/Particles/Unlit**. El [Volume Profile del paquete](<Assets/Mid Moon Studio/Floating Islands - vol 1/URP/Volume Profile.asset>) queda como referencia para un volumen local.

Los tres prefabs `Island`, `Bridge`, `Plane.001` y `ROCK 1` carecen de collider. Sus mallas sirven para la silueta, y la superficie jugable debe definirse con colisión propia. `Prefabs/Object.prefab` tiene un `MeshFilter` sin malla resuelta. El GUID del FBX existe, así que falta resolver la referencia al subasset concreto. Excluir ese prefab del trazado.

### WOODLAND

Incluye arcos, muros y torres de piedra, casas, cercas y utilería de madera. Los **72 materiales** resuelven al shader Built-in **Standard**. El render aislado de `RuinedArchway_Mat_001` y `RuinedArchway_Mat_002` produjo magenta en el área dibujada. Los materiales restantes comparten ese shader, por lo que requieren revisión antes de usarlos. Para la construcción, preparar materiales **URP/Lit** propios de Level2 y asignarlos a variantes del proyecto. Revisar color, textura, normales y smoothness con luz neutra antes de aplicar el tratamiento violeta y azul.

El arco, los muros, la torre, los barriles, las cajas y el grupo de rocas inspeccionados carecen de collider. Usar volúmenes sencillos para muros y props, y preservar una abertura navegable bajo los arcos.

### Nature Free

`Lowpoly_Environments` contiene rocas, menhires, pinos, árboles frutales, arbustos, plantas, flores y setas. `Lowpoly_Village` aporta un puente y cercas modulares. `Lowpoly_Demos/Environment_Free` incluye una escena de muestra y controladores auxiliares.

Los siete shaders propios presentes usan `#pragma surface` y están orientados a Built-in. Los renders de `PT_Pine_Tree_Trunk_Mat` y `PT_Rocks_mat` fueron magenta con URP. Entre los 19 materiales también hay dos **Standard**, un **Nature/Terrain/Standard** y un **Skybox/Cubemap**. El [archivo de compatibilidad URP 17](<Assets/Polytope Studio/Lowpoly_Environments/URP/PT_Nature_Free_URP_17.unitypackage>) está incluido junto a los de URP 12, 14 y 16. Su contenido lista shaders de vegetación, agua, roca y edificios en rutas de origen de Polytope. Sigue empaquetado y una eventual importación podría sustituir archivos del proveedor. Para el primer pase, preferir copias de materiales URP/Lit propias para roca y tronco, con corte alfa donde haya hojas. Evaluar viento y LOD por separado si se necesitan.

`Lowpoly_Demos/Environment_Free/Helpers/Fence.prefab` tiene tres `MeshFilter` sin malla resuelta, correspondientes a `PT_Medieval_Village_Gate_01_fixed`, `PT_Medieval_Village_Gate_01_left_moblie` y `PT_Medieval_Village_Gate_01_right_mobile`. Evitar el helper de demo. La advertencia de `PT_Pine_Tree_03_stump` afecta al billboarding o la iluminación del sistema de árboles que espera **Nature/Soft Occlusion**. Para este mapa modular, probar el pino muerto como malla colocada directamente antes de considerar árboles de Terrain.

### Magic Effects FREE

Los 76 prefabs cubren portales, teletransporte, círculos mágicos, auras, escudos, destellos, humo, impactos, cortes y áreas de efecto. El pack contiene 40 PNG, tres EXR, un PSD y los modelos `Torus1`, `Slash`, `Cylinder` y `Crystal1`. Los 34 materiales usan **Particles/Standard Unlit** (32), **Particles/Standard Surface** (1) y **Standard** (1). No incluye shaders propios como archivos.

El prefab `Portal blue` contiene cuatro sistemas de partículas y usa `Circle`, `Point`, `Smoke26` y `DistortionPoint`. En una previsualización temporal con el URP activo, sus partículas visibles generaron 654 y 757 píxeles sobre fondo negro desde dos vistas, sin píxeles magenta en ninguna. Esta prueba confirma salida visible del conjunto. Queda pendiente comprobar cada capa, el blending, la distorsión y el aspecto con bloom dentro de Level2. `Crystal effect blue` mezcla **Particles/Standard Surface** y **Particles/Standard Unlit**, por lo que conviene revisar su geometría y partículas por separado. Si un efecto se pierde, usar variantes de materiales URP/Particles Unlit y revisar blend aditivo, alpha, profundidad y orden de render.

### Consola y dependencias observadas

- Unity MCP devolvió **0 errores y 6 advertencias** al iniciar. Hubo tres `CS0618` de `FindObjectOfType` en `Assets/Mirza Beig/Particle Systems/_Common/Scripts/_Demo/DemoManager.cs`, una advertencia del pino de Nature, un timeout de Account API del editor y una advertencia de `LightingData` antiguo. Las dos demos de Hovl referencian [su LightingData](<Assets/Hovl Studio/Magic effects pack/Demo scene/LightingData.asset>), candidato asociado a la advertencia. La consola carecía de ruta para atribuirla de forma concluyente.
- Los **181 prefabs** se cargaron mediante AssetDatabase y el recorrido de su jerarquía encontró **0 componentes con script faltante** y cuatro `MeshFilter` sin malla. Los candidatos inspeccionados tenían materiales asignados. La comprobación de shaders no devolvió errores de compilador para los materiales cargados, incluso en los casos que dibujaron magenta. La compatibilidad efectiva se contrastó con el render, además de leer los metadatos.
- La prueba aislada cubrió una muestra por familia de riesgo. Quedan por validar las combinaciones finales de iluminación, transparencia, partículas y shaders en el ejecutable.

## 3. Prefabs recomendados

| Uso | Prefabs con ruta exacta | Criterio |
| --- | --- | --- |
| Islas principales | [Island 1](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 1.prefab>), [Island 2](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 2.prefab>), [Island 3](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 3.prefab>) | Variar siluetas y escalar la malla visual según el ancho del tablero de colisión. |
| Plataformas fijas | [Plane.001](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Plane.001.prefab>), [Bridge](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Bridge.prefab>) | Usar el plano como cubierta y el puente solo dentro de una isla, sin cerrar los huecos previstos. |
| Plataformas móviles | [ROCK 1](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK 1.prefab>) y [Plane.001](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Plane.001.prefab>) | Roca y losa como hijos visuales de una raíz móvil con caja y zona de aterrizaje plana. |
| Ruinas antiguas | [RuinedArchway](Assets/LowPolyMedievalStarterPack/Prefabs/RuinedArchway.prefab), [RuinedWall](Assets/LowPolyMedievalStarterPack/Prefabs/RuinedWall.prefab), [CastleTower](Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower.prefab), [StoneWall](Assets/LowPolyMedievalStarterPack/Prefabs/StoneWall.prefab) | Arcos como hitos, muros rotos y torres para la silueta y la cobertura. Aplicar material URP propio. |
| Obstáculos destructibles | [WoodenCrate](Assets/LowPolyMedievalStarterPack/Prefabs/WoodenCrate.prefab), [WoodenBarrel](Assets/LowPolyMedievalStarterPack/Prefabs/WoodenBarrel.prefab), [RockCluster](Assets/LowPolyMedievalStarterPack/Prefabs/RockCluster.prefab), [PT_Ore_Rock_01](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Ore_Rock_01.prefab>) | Cajas y barriles fáciles de leer, roca mineral como variante. Crear variantes con collider sólido y `Obstacle` en la raíz. |
| Portales y señales | [Portal blue](<Assets/Hovl Studio/Magic effects pack/Prefabs/Portals/Portal blue.prefab>), [Magic circle 2](<Assets/Hovl Studio/Magic effects pack/Prefabs/Magic circles/Magic circle 2.prefab>), [Teleport](<Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Teleport.prefab>), [Crystal effect blue](<Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Crystal effect blue.prefab>) | Portal como hito de llegada, círculo y destello como aviso de spawn. El VFX del portal carece de collider y lógica de transición. |
| Vegetación y decoración | [PT_Pine_Tree_03_dead](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_dead.prefab>), [PT_Generic_Shrub_01_dead](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_dead.prefab>), [PT_Menhir_Rock_02](<Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Menhir_Rock_02.prefab>), [Pine](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Pine.prefab>) | Vegetación escasa en bordes, menhires como puntos de orientación y pino de Mid Moon como opción con URP directo. |
| Arena final | [Island 3](<Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 3.prefab>), [CastleWall](Assets/LowPolyMedievalStarterPack/Prefabs/CastleWall.prefab), [RuinedWall](Assets/LowPolyMedievalStarterPack/Prefabs/RuinedWall.prefab), [RuinedArchway](Assets/LowPolyMedievalStarterPack/Prefabs/RuinedArchway.prefab) | Componer una explanada propia de 18 × 18 m. Enmarcar el portal al fondo y dejar un circuito de combate despejado entre coberturas. |

## 4. Salto y trazado de las doce plataformas

Unity MCP confirmó **2 m/s** de marcha, **5,335 m/s** de sprint, **1,2 m** de altura nominal y **−15 m/s²** de gravedad. El `CharacterController` tiene radio **0,28 m**, altura **1,8 m**, escalón **0,25 m** y skin **0,02 m**. La máscara de suelo actual es `1` y selecciona `Default`. La velocidad vertical de salida se calcula como `sqrt(2 × 15 × 1,2) = 6 m/s`. La altura se alcanza a los **0,40 s** en el modelo continuo.

Para un aterrizaje a altura relativa `Δy`, el tiempo descendente es `(6 + sqrt(36 − 30 × Δy)) / 15`. Multiplicarlo por la velocidad horizontal da el alcance ideal con velocidad estable.

| Desnivel del destino | Tiempo | Marcha | Sprint |
| ---: | ---: | ---: | ---: |
| 0 m | 0,80 s | 1,60 m | 4,27 m |
| +0,20 m | 0,77 s | 1,53 m | 4,08 m |
| +0,25 m | 0,76 s | 1,51 m | 4,03 m |
| −0,20 m | 0,83 s | 1,66 m | 4,44 m |
| −0,35 m | 0,85 s | 1,71 m | 4,56 m |

El controlador integra la gravedad y acelera por frame. Esos valores son techos ideales. Los huecos propuestos se miden **entre bordes de colisión** y reservan **0,90 m** adicionales para despegar y aterrizar a 0,45 m de cada borde. Por ejemplo, un hueco de 2,20 m que sube 0,25 m exige recorrer 3,10 m frente a un máximo ideal de 4,03 m. El recorrido se diseña para saltos con sprint y ofrece al menos **3 m despejados** de carrera en las salidas fijas. Comprobar el ajuste con input real, a 30 y 60 FPS, antes de vestir el mapa.

El eje **X** marca el avance. **Y** es la altura de la cara superior jugable. **Z = 0** es el eje de saltos. Las medidas son de superficie efectiva en metros, antes de ajustar mallas artísticas.

| Plataforma | Centro X | Y superior | Tamaño X × Z | Tipo y función | Hueco desde la anterior |
| --- | ---: | ---: | ---: | --- | ---: |
| P01 | 0,0 | 0,00 | 8 × 7 | Fija · llegada con arco y portal | Inicio |
| P02 | 10,0 | 0,00 | 8 × 9 | Fija · primer encuentro y pista de sprint | 2,00 |
| P03 | 20,2 | 0,20 | 8 × 7 | Fija · atrio de embarque | 2,20 |
| P04 | 27,9 ↔ 34,3 | 0,20 | 4 × 5 | Móvil · losa a 0,55 m/s | 1,70 en atraque |
| P05 | 42,0 | 0,00 | 8 × 10 | Fija · patio de ruinas | 1,70 en atraque |
| P06 | 52,1 | 0,25 | 8 × 7 | Fija · escalón y segundo embarque | 2,10 |
| P07 | 59,7 ↔ 66,5 | 0,25 | 4 × 5 | Móvil · losa a 0,60 m/s | 1,60 en atraque |
| P08 | 74,2 | −0,10 | 8 × 10 | Fija · patio de menhires | 1,70 en atraque |
| P09 | 84,4 | 0,15 | 8 × 7 | Fija · cornisa y tercer embarque | 2,20 |
| P10 | 92,0 ↔ 98,6 | 0,15 | 4 × 5 | Móvil · losa a 0,55 m/s | 1,60 en atraque |
| P11 | 106,3 | 0,00 | 8 × 10 | Fija · antesala con cobertura | 1,70 en atraque |
| P12 | 121,5 | −0,20 | 18 × 18 | Fija · arena final con portal al fondo | 2,20 |

Las tres móviles se desplazan continuamente por ping-pong lineal, sin esperas en los extremos, con periodos aproximados de **23,3**, **22,7** y **24,0 s**, respectivamente. Señalizar la ventana de abordaje o salida mientras el centro esté a **0,40 m** del extremo. Un caso conservador añade 0,40 m de ventana y hasta 0,52 m de desplazamiento durante el vuelo. El hueco de atraque de 1,70 m pasa a 2,62 m y el salto total de diseño a 3,52 m con margen de bordes incluido.

Para el prototipo, cada móvil necesita collider y `Rigidbody` cinemático con interpolación. Probar un componente propio de Level2 que aplique el desplazamiento de la base al `CharacterController` mientras está apoyado, lo libere al saltar y conserve controles y cámara. Comprobar embarque en ambos sentidos, reversa, caída y retorno a islas anteriores. Mantener los colliders de suelo en la máscara actual.

## 5. Navegación, spawns y destructibles

Hornear un `NavMeshSurface` propio de Level2 a partir de **colliders de islas fijas**. Excluir móviles, decoración y zona de caída de sus fuentes. Warrok usa agente tipo **0**, radio de **0,50 m** y velocidad **3 m/s**. Mantener corredores de combate de **2 m** como mínimo donde haya cobertura y permitir que cada enemigo se desplace por su isla. La fase de construcción puede conservar las cuatro instancias actuales, trasladándolas a las islas fijas indicadas. El plan añade diez enemigos dinámicos, para **14 bajas totales** si se conservan esas instancias. Dejar libres los bordes de salto y reservar el combate más intenso para P12.

| Spawn | Plataforma | Posición objetivo (X, Y, Z) | Dinámicos | Colocados | Activación propuesta |
| --- | --- | --- | ---: | ---: | --- |
| S1 | P02 | (11,6; 0,10; 2,4) | 1 | 1 | Al entrar en el patio |
| S2 | P05 | (43,6; 0,10; −2,8) | 1 | 1 | Tras bajar de P04 |
| S3 | P08 | (75,8; 0,00; 2,8) | 2 | 1 | Dos apariciones escalonadas tras llegar |
| S4 | P11 | (107,9; 0,10; −2,8) | 2 | 1 | Dos apariciones escalonadas antes de la arena |
| S5 | P12 | (124,5; −0,10; 4,0) | 4 | 0 | Dos oleadas de dos tras cruzar la entrada |
| **Total** | | | **10** | **4** | |

Las coordenadas son puntos de diseño a 0,10 m del suelo. Validar con `NavMesh.SamplePosition` sobre el tipo de agente correcto con radio inicial de 0,50 m, y exigir que la muestra siga en la misma isla, sin solapamiento con jugador, enemigo u obstáculo. Para oleadas que comparten punto, esperar a que quede libre o usar una variación validada dentro de la isla. Preparar un prefab propio de Warrok con `Enemy`, Animator, agente, colliders y audio a partir de una instancia existente.

El futuro spawner debe llamar a `ReserveEnemies(10)` antes de la primera baja posible. Tras instanciar cada enemigo sobre una posición válida, debe llamar a `RegisterSpawnedEnemy`, que consume una reserva solamente si el registro fue aceptado. Una posición temporalmente bloqueada debe reintentarse sin perder la reserva. La victoria requiere que queden cero enemigos registrados vivos y cero reservas. Para evitar dejar una oleada atrás, activar cada encuentro al aterrizar, exigir su resolución antes del acceso al siguiente tramo o asegurar una vuelta practicable con las móviles. La última oleada debe poder completarse sin enlaces NavMesh sobre superficies que se desplazan.

Distribuir **15 destructibles** con `Obstacle`, collider de impacto y los efectos y clips existentes. Plan inicial de **8 cajas y 7 barriles**.

| Plataforma | Cajas | Barriles | Función |
| --- | ---: | ---: | --- |
| P02 | 1 | 1 | Aprender el disparo a utilería lejos del borde |
| P03 | 1 | 0 | Prop junto al atrio |
| P05 | 1 | 2 | Cobertura lateral del patio |
| P06 | 1 | 0 | Marcar la salida con espacio de carrera libre |
| P08 | 1 | 2 | Abrir ángulos de disparo entre menhires |
| P11 | 1 | 1 | Cobertura en la antesala |
| P12 | 2 | 1 | Tres piezas de cobertura alrededor del anillo |
| **Total** | **8** | **7** | |

Punto de partida de balance: un impacto por caja, dos por barril y diez puntos por destrucción, sin contar obstáculos para victoria. Separar la cobertura desmontable de las fuentes del bake para que el suelo siga siendo navegable tras destruirla. Si una pieza bloquea el paso de un agente, probar `NavMeshObstacle` con carving en esa variante y comprobar la reapertura tras su destrucción. Ubicar la zona de caída por debajo de todas las plataformas, fuera de los saltos y con margen suficiente para el jugador.

## 6. Dirección artística y sistemas reutilizables

- **Piedra y silueta.** Piedra pizarra `#262A42`, aristas gris lila `#777C9D` y plata mate en los bordes jugables. Usar la vegetación seca de forma contenida y orientar los arcos hacia el objetivo. Reservar el violeta brillante para las losas móviles y el cian para portales y apariciones, sin tapar enemigos ni mira.
- **Luz.** Dirección principal azul fría `#9DBBFF`, refuerzo violeta `#7853D9` en caras y arcos, energía cian `#58E5FF` y niebla azul oscuro `#111831` como punto de partida. Usar emisivos y bloom moderado mediante un Volume de Level2 y comprobar la cámara con el perfil activo. Situar el fondo oscuro detrás del portal final para mantener el contraste de la silueta. Limitar luces puntuales con sombra y partículas transparentes simultáneas.
- **Combate.** Reusar [PlayerShooter](Assets/Scripts/PlayerShooter.cs), el haz, alcance y detección de hit. Los destructibles y Warrok siguen recibiendo impactos a través de colliders. Evitar triggers VFX para objetos destinados a recibir disparos, ya que el raycast los ignora.
- **Vida, puntaje y resultado.** Conservar [PlayerHealth](Assets/Scripts/PlayerHealth.cs), [ScoreManager](Assets/Scripts/ScoreManager.cs), el Canvas y [GameManager](Assets/Scripts/GameManager.cs). El jugador comienza cada escena con 100 de vida y 0 puntos. El portal final es un hito visual y la condición de victoria sigue en [LevelManager](Assets/Scripts/LevelManager.cs).
- **Audio y partículas.** Conservar las rutas existentes de disparo, impacto, baja y destrucción. Usar [ImpactEffect](Assets/Prefabs/ImpactEffect.prefab) y [DestroyEffect](Assets/Prefabs/DestroyEffect.prefab) como base de producción. Incorporar los VFX de Hovl como avisos independientes de aparición, sin cambiar el daño ni las animaciones.
- **Enemigos.** Reusar [Enemy](Assets/Scripts/Enemy.cs), [EnemyController](Assets/Enemy/EnemyController.controller) y clips. Mantener los encuentros en plataformas fijas para que la IA de persecución no dependa de islas móviles. Probar visión y daño junto a muros y entre islas, ya que el ataque actual se basa en distancia.

## 7. Construcción propuesta y criterios de aceptación

1. Tras la autorización, bloquear las doce superficies de colisión en Level2 y validar todas las trayectorias con el controlador real. Ensayar ida y vuelta de las tres móviles antes de colocar decoración.
2. Hornear la malla propia y probar los cinco puntos. Confirmar que rechazar un spawn invalida ese intento sin consumir reservas, y que ninguna oleada pendiente permite victoria temprana.
3. Preparar variantes URP para las piezas seleccionadas. Probar bajo luz neutra, después aplicar la dirección artística. Verificar materiales y VFX con el mismo renderizador previsto para el ejecutable.
4. Colocar los 15 destructibles sin invadir huecos ni rutas de aterrizaje. Probar destrucción, restauración al reiniciar, daño, caída y conservación de la condición de victoria.
5. Completar una partida desde Level1 hasta victoria final en Level2 y revisar consola, tiempos de cuadro y lectura visual durante la última oleada.

## Anexo · Catálogo de archivos

Las rutas se expresan desde la raíz del proyecto. Los prefabs de partículas de Hovl se incluyen en el catálogo de prefabs.

### Floating Islands - vol.1

**.prefab · 49**

- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Bridge.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Campfire.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/House.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 1.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 2.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Island 3.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Lighthouse.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Mushroom 1.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Mushroom 2.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Object.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/palm.005.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/palm.008.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/palm.012.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/palm.013.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Particles/campfire-particle.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Pine .001.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Pine .002.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/pine .003.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Pine 9.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Pine.004.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Pine.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Plane.001.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Plane.002.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/rock  04.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK  20.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK  7.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/rock 01.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/rock 02.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/rock 03.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/rock 05.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK 1.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Rock 11.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Rock 15.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Rock 16.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK 5.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/ROCK 6.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Rock 9.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Source.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/stem 001.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/stem 002.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Tent 1.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/tree 005.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/tree 006.001.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/tree 04.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Tree 1.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Tree 2.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/tree 4.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Tree 7.prefab`
- `Assets/Mid Moon Studio/Floating Islands - vol 1/Prefabs/Trunk.prefab`

**.mat · 1**

- `Assets/Mid Moon Studio/Floating Islands - vol 1/Materials/Fire-mat.mat`

**.fbx · 1**

- `Assets/Mid Moon Studio/Floating Islands - vol 1/Meshes/floating island1.fbx`

### WOODLAND - FREE - Low Poly Medieval Ruins

**.prefab · 20**

- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleWall.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/HayBale.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalAxe.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalShield.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalSword.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MossyBoulder.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RockCluster.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RuinedArchway.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RuinedWall.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallRock.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/StoneWall.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenBarrel.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenCrate.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenFence.prefab`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenGate.prefab`

**.mat · 72**

- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower/Materials/CastleTower_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower/Materials/CastleTower_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower/Materials/CastleTower_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower/Materials/CastleTower_Mat_004.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleTower/Materials/CastleTower_Mat_005.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/CastleWall/Materials/CastleWall_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/HayBale/Materials/HayBale_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/HayBale/Materials/HayBale_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalAxe/Materials/MedievalAxe_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalAxe/Materials/MedievalAxe_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalAxe/Materials/MedievalAxe_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalAxe/Materials/MedievalAxe_Mat_004.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse/Materials/MedievalHouse_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse/Materials/MedievalHouse_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse/Materials/MedievalHouse_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse/Materials/MedievalHouse_Mat_004.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse/Materials/MedievalHouse_Mat_005.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalHouse/Materials/MedievalHouse_Mat_006.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalShield/Materials/MedievalShield_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalShield/Materials/MedievalShield_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalSword/Materials/MedievalSword_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalSword/Materials/MedievalSword_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MedievalSword/Materials/MedievalSword_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MossyBoulder/Materials/MossyBoulder_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MossyBoulder/Materials/MossyBoulder_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/MossyBoulder/Materials/MossyBoulder_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RockCluster/Materials/RockCluster_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RuinedArchway/Materials/RuinedArchway_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RuinedArchway/Materials/RuinedArchway_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RuinedWall/Materials/RuinedWall_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/RuinedWall/Materials/RuinedWall_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_004.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_005.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_006.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallMedievalHouse/Materials/SmallMedievalHouse_Mat_007.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/SmallRock/Materials/SmallRock_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/StoneWall/Materials/StoneWall_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_001.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_002.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_003.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_004.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_004.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_005.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_005.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_006.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_006.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_007.002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse/Materials/TwoStoryMedievalHouse_Mat_007.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_004.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_005.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_006.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_007.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/TwoStoryMedievalHouse_2/Materials/TwoStoryMedievalHouse_2_Mat_008.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenBarrel/Materials/WoodenBarrel_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenBarrel/Materials/WoodenBarrel_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenCrate/Materials/WoodenCrate_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenCrate/Materials/WoodenCrate_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenFence/Materials/WoodenFence_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenFence/Materials/WoodenFence_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenFence/Materials/WoodenFence_Mat_003.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenGate/Materials/WoodenGate_Mat_001.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenGate/Materials/WoodenGate_Mat_002.mat`
- `Assets/LowPolyMedievalStarterPack/Prefabs/WoodenGate/Materials/WoodenGate_Mat_003.mat`

**.fbx · 20**

- `Assets/LowPolyMedievalStarterPack/Models/CastleTower/CastleTower.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/CastleWall/CastleWall.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/HayBale/HayBale.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/MedievalAxe/MedievalAxe.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/MedievalHouse/MedievalHouse.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/MedievalShield/MedievalShield.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/MedievalSword/MedievalSword.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/MossyBoulder/MossyBoulder.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/RockCluster/RockCluster.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/RuinedArchway/RuinedArchway.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/RuinedWall/RuinedWall.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/SmallMedievalHouse/SmallMedievalHouse.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/SmallRock/SmallRock.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/StoneWall/StoneWall.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/TwoStoryMedievalHouse/TwoStoryMedievalHouse.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/TwoStoryMedievalHouse_2/TwoStoryMedievalHouse_2.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/WoodenBarrel/WoodenBarrel.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/WoodenCrate/WoodenCrate.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/WoodenFence/WoodenFence.fbx`
- `Assets/LowPolyMedievalStarterPack/Models/WoodenGate/WoodenGate.fbx`

### Low Poly Environment - Nature Free

**.prefab · 36**

- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/Fence.prefab`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_Grass_02_v1.prefab`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_Grass_02_v2.prefab`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_High_Grass_02_v1.prefab`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_Poppy_02_v1.prefab`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_River_Rock_Pile_02_v1.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Flowers/PT_Poppy_02.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Mushrooms/PT_Caesars_Mushroom_01.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Plants/PT_Grass_02.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Generic_Rock_01.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Menhir_Rock_02.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Ore_Rock_01.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Ore_Rock_01_split.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_River_Rock_Pile_02.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_dead.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_green.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_apples.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_dead.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_dead_cut.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_green.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_green_cut.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_logs.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_pears.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_plums.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_stump.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_dead.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_dead_cut.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_green.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_green_cut.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_logs.prefab`
- `Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_stump.prefab`
- `Assets/Polytope Studio/Lowpoly_Village/Prefabs/Modular/Bridge/PT_Wooden_Bridge_02.prefab`
- `Assets/Polytope Studio/Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Fence_Wood_01.prefab`
- `Assets/Polytope Studio/Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Fence_Wood_02.prefab`
- `Assets/Polytope Studio/Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Fence_Wood_03.prefab`
- `Assets/Polytope Studio/Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Gate_Wood_01.prefab`

**.mat · 19**

- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/Plane mat.mat`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_Grass_Mat 1.mat`
- `Assets/Polytope Studio/Lowpoly_Demos/Environment_Free/Helpers/PT_High_Grass_Mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Fruit_Tree_Foliage_Mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Fruit_Tree_Opaque_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Generic_Leaf_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Generic_Tree_Leaves_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Generic_Tree_Trunk_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Grass_Mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Mushrooms_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Pine_Tree_Leaves_Mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Pine_Tree_Trunk_Mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Poppy_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Rocks_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Skybox_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Terrain_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Materials/PT_Water_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Materials/PT_Buildings_mat.mat`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Materials/PT_mat.mat`

**.fbx · 30**

- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Flowers/PT_Poppy_02.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Mushrooms/PT_Caesars_Mushroom_01.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Plants/PT_Grass_02.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Rocks/PT_Generic_Rock_01.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Rocks/PT_Menhir_Rock_02.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Rocks/PT_Ore_Rock_01.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Rocks/PT_Ore_Rock_01_split.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Rocks/PT_River_Rock_Pile_02.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Shrubs/PT_Generic_Shrub_01_dead.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Shrubs/PT_Generic_Shrub_01_green.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_apples.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_dead.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_dead_cut.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_green.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_green_cut.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_logs.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_pears.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_plums.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Fruit_Tree_01_stump.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Pine_Tree_03_dead.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Pine_Tree_03_dead_cut.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Pine_Tree_03_green.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Pine_Tree_03_green_cut.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Pine_Tree_03_logs.fbx`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Meshes/Trees/PT_Pine_Tree_03_stump.fbx`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Meshes/Modular/Bridge/PT_Wooden_Bridge_02.fbx`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Meshes/Modular/Fence/PT_Modular_Fence_Wood_01.fbx`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Meshes/Modular/Fence/PT_Modular_Fence_Wood_02.fbx`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Meshes/Modular/Fence/PT_Modular_Fence_Wood_03.fbx`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Meshes/Modular/Fence/PT_Modular_Gate_Wood_01.fbx`

**.shader · 7**

- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Shaders/PT_Rock_Shader.shader`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Shaders/PT_Vegetation_Flowers_Shader.shader`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Shaders/PT_Vegetation_Foliage_Shader.shader`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Shaders/PT_Vegetation_Opaque_Shader.shader`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Shaders/PT_Vegetation_Plants_Shader.shader`
- `Assets/Polytope Studio/Lowpoly_Environments/Sources/Shaders/PT_Water_Shader.shader`
- `Assets/Polytope Studio/Lowpoly_Village/Sources/Shaders/PT_Buildings_Shader_PBR.shader`

### Magic Effects FREE

**.prefab · 76**

- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/AoE slash blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/AoE slash green.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/AoE slash orange.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Crystals crossfade 2.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Crystals crossfade.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Crystals front attack.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Ground AOE explosion.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Laser AOE.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Meteors AOE.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Plexus AoE.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Red energy explosion.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Smoke AOE explosion.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/AoE effects/Snow AOE.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Buff.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Debuff.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Healing.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Lightning aura.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Love aura.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Plexus.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Character auras/Star aura.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Crystal effect blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Crystal effect green.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Crystal effect red.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Environment/Teleport.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Electro hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Explosion.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Green hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Holy hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Love hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Snow hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Star hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Hits and explosions/Stones hit.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic circles/Freeze circle.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic circles/Healing circle.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic circles/Magic circle 2.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic circles/Magic circle.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic shields/Magic shield blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic shields/Magic shield pink.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Magic shields/Magic shield yellow.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Portals/Portal blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Portals/Portal green.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Portals/Portal red.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Portals/Portal yellow.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Slash effects/Charge slash blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Slash effects/Charge slash purple.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Slash effects/Charge slash red.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Slash effects/Electro slash.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Slash effects/Snow slash.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Slash effects/Stone slash.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Dust ground.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Dust hemisphere loop.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Dust loop.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Dust puff.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Smoke ground.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Smoke hemisphere loop.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Smoke loop.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Smoke puff.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Smoke effects/Smoke vortex.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks explode blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks explode green.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks explode pink.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks explode red.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks explode white.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks explode yellow.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks flashing blue.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks flashing green.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks flashing pink.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks flashing red.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks flashing white.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks flashing yellow.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks green.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks pink.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks red.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks white.prefab`
- `Assets/Hovl Studio/Magic effects pack/Prefabs/Sparks/Sparks yellow.prefab`

**.mat · 34**

- `Assets/Hovl Studio/Magic effects pack/Materials/Additive.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Arrow1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Circle.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Circle2.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Crack.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/CraterFree1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Crystal1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/CrystalFree1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/DistortionPoint.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Electro.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Flare.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Flash.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/FlashFree1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/FlashFree2.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/FlashFree3.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Floor3.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/GlowFree1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Gradient.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Gradient2.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Heart.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/MagicCircle.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/MagicCircle2.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Mask1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Point.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/ProjectileFree1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Slash.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Smoke26.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/SmokeFree1.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Snowflake.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Star.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Stone.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/TechCircle.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/TechCircle2.mat`
- `Assets/Hovl Studio/Magic effects pack/Materials/Trail67.mat`

**.fbx · 4**

- `Assets/Hovl Studio/Magic effects pack/Models/Crystal1.fbx`
- `Assets/Hovl Studio/Magic effects pack/Models/Cylinder.fbx`
- `Assets/Hovl Studio/Magic effects pack/Models/Slash.fbx`
- `Assets/Hovl Studio/Magic effects pack/Models/Torus1.fbx`
