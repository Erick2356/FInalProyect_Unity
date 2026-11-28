# Auditoría técnica del proyecto

**Proyecto** `FInalProyect_Unity` · **Editor** Unity `6000.3.22f1` · **Destino activo** Windows de 64 bits.

## Diagnóstico general

El primer nivel sirve como base para un juego 3D de plataformas y combate en tercera persona. Los scripts propios cubren disparo instantáneo, enemigos cuerpo a cuerpo, destrucción, vida, puntuación y reinicio. Al momento de la auditoría, los archivos guardados de `Level1` y `Level2` tienen el mismo contenido byte a byte, con GUID de escena distintos. El segundo nivel ya contiene la base jugable del primero y aún requiere contenido o reglas propias para diferenciarse.

El primer bloqueo para una entrega jugable es la lista vacía de escenas de compilación. El editor devolvió un índice de compilación de `-1` para `Level2`, y el reinicio depende de ese índice. Tampoco se encontró un flujo de victoria o de avance entre niveles. La navegación del segundo nivel referencia el mismo bake del primero y debe revisarse cuando cambie la geometría.

### Alcance y método

Mediante Unity MCP se consultaron la escena activa, la jerarquía, propiedades serializadas de componentes, la lista global de escenas de compilación y la consola. En disco se revisaron scripts, escenas YAML, GUID, prefabs, controlador de animación, configuración y estado de Git. `Level2` era la escena activa y estaba guardada. `Level1` se inspeccionó desde disco. El diagnóstico cubre la configuración y el código actuales. El comportamiento en Play Mode, el resultado de un build y el rendimiento quedan pendientes de validación.

## 1. Arquitectura y dependencias

- `Assets/Scripts/` contiene siete componentes propios en `Assembly-CSharp`. La composición se hace principalmente en cada escena mediante campos serializados. `ScoreManager.Instance` es el punto de acceso estático al puntaje y `Enemy` localiza al jugador por etiqueta.
- `Assets/Scenes/` contiene los dos niveles y el bake de navegación. `Assets/Prefabs/` contiene los efectos de impacto y destrucción. `Assets/Enemy/` agrupa modelo, animaciones y material de Warrok. `Assets/Audio/` contiene los clips de juego y música.
- `Assets/Starter Assets/` aporta locomoción, entrada, cámara, animación de personaje y perfiles URP. Inferno World aporta el entorno, Mirza Beig aporta efectos y TextMesh Pro se utiliza en el HUD. Hay escenas de demostración y kits importados fuera de `Assets/Scenes/`.
- `Packages/manifest.json` declara Input System `1.20.0`, Cinemachine `3.1.7`, AI Navigation `2.0.17`, URP `17.3.0` y UGUI `2.0.0`. Unity MCP apunta a la rama `main` en el manifiesto y tiene una revisión concreta en `Packages/packages-lock.json`. Conservar el lockfile ayuda a reproducir el entorno de entrega.

### Scripts propios

| Ruta | Función y dependencias |
| --- | --- |
| [PlayerShooter.cs](Assets/Scripts/PlayerShooter.cs) | Lee el ratón con Input System. Usa `Camera.main`, física 3D, `ShootPoint`, `LineRenderer`, `AudioSource` y el prefab de impacto. Busca `Obstacle` y `Enemy` en los padres del collider. |
| [PlayerHealth.cs](Assets/Scripts/PlayerHealth.cs) | Inicializa la vida, aplica daño y actualiza un texto TMP y el `RectTransform` de la barra. Llama a `GameManager.GameOver()` al llegar a cero. |
| [Enemy.cs](Assets/Scripts/Enemy.cs) | Controla persecución, ataque, impactos y muerte. Requiere `NavMeshAgent`, `Animator` y un objetivo con etiqueta `Player`. Usa `PlayerHealth`, `ScoreManager.Instance` y un clip opcional de muerte. |
| [Obstacle.cs](Assets/Scripts/Obstacle.cs) | Acumula impactos, entrega puntos y destruye la instancia. Puede reproducir audio 2D e instanciar un prefab de partículas. |
| [ScoreManager.cs](Assets/Scripts/ScoreManager.cs) | Mantiene el puntaje de la escena y actualiza `ScoreText` mediante TextMesh Pro. Publica la referencia estática en `Awake`. |
| [GameManager.cs](Assets/Scripts/GameManager.cs) | Bloquea llamadas duplicadas a Game Over, congela el tiempo, muestra la cuenta regresiva y recarga mediante `SceneManager`. |
| [KillZone.cs](Assets/Scripts/KillZone.cs) | En el trigger compara la etiqueta `Player` y llama al `GameManager` asignado en el Inspector. |

## 2. Escenas y jerarquía

Los archivos son [Level1.unity](Assets/Scenes/Level1.unity) y [Level2.unity](Assets/Scenes/Level2.unity). Ambos devolvieron el SHA-256 `58D6F5D4B1D6AA6D535CD27210B1D26F4DB1EB62494FDFBC822E30AC52E45969`. La siguiente estructura proviene de `Level2` en MCP y corresponde al mismo contenido guardado en `Level1`.

```text
Environment
├─ Platforms (15 plataformas)
├─ Decoration (131 hijos directos)
├─ Lighting
├─ KillZone
└─ LavaFloor
Player
├─ PlayerArmature
├─ PlayerFollowCamera
└─ Main Camera
Enemies (4 instancias Enemy_Warrok)
Obstacles (25 hijos directos)
Managers
├─ GameManager (GameManager y ScoreManager)
└─ AudioManager (AudioSource)
UI
└─ Canvas
   ├─ GameOverText
   ├─ Crosshair
   ├─ ScoreText
   ├─ HealthText
   └─ HealthBarBG/HealthBarFill
EventSystem
```

Al iniciar la auditoría, Git mostraba `Level2.unity` y `Level2.unity.meta` como archivos sin seguimiento, además de cambios preexistentes en paquetes y ajustes. La entrega del segundo nivel depende de incluir tanto la escena como su archivo `.meta`.

## 3. Movimiento, salto y disparo

`Player/PlayerArmature` tiene la etiqueta `Player` y combina `CharacterController`, `Animator`, `PlayerInput`, `StarterAssetsInputs`, `ThirdPersonController`, `BasicRigidBodyPush` y los componentes propios de disparo y vida. El movimiento de [ThirdPersonController.cs](<Assets/Starter Assets/Runtime/ThirdPersonController/Scripts/ThirdPersonController.cs>) orienta al personaje respecto a la cámara, suaviza velocidad y giro, y llama a `CharacterController.Move` con el desplazamiento horizontal y vertical. La entrada procede de [StarterAssetsInputs.cs](<Assets/Starter Assets/Runtime/InputSystem/StarterAssetsInputs.cs>) y [StarterAssets.inputactions](<Assets/Starter Assets/Runtime/InputSystem/StarterAssets.inputactions>), con espacio para salto y Shift izquierdo para sprint en teclado. `Main Camera` usa `CinemachineBrain` y `PlayerFollowCamera` sigue el objetivo del personaje.

MCP mostró velocidad de marcha de **2 m/s**, sprint de **5,335 m/s**, altura configurada de **1,2 m**, gravedad de **−15 m/s²**, espera de salto de **0,3 s** y detección esférica de suelo con radio **0,28** y desplazamiento **−0,14**. La máscara de suelo vale `1` y selecciona la capa `Default`. Una plataforma nueva en otra capa requeriría revisar esa máscara para conservar el salto.

Mantener el botón izquierdo dispara cada **0,25 s** hasta **60 m**. El script lanza el rayo desde el centro de la cámara, ignora triggers y colliders del árbol del jugador, selecciona el impacto más cercano y dibuja el haz desde `ShootPoint` durante **0,08 s**. El disparo tiene una dependencia directa de ratón, así que un mando necesitaría una acción de disparo integrada al mapa de entrada. La diferencia entre el origen del rayo y el del haz puede permitir que la mira tenga visión cuando la boca del arma está detrás de cobertura. `Physics.RaycastAll` devuelve un arreglo por disparo. Es un candidato a perfilar si sube la cadencia o aumenta el número de armas.

## 4. Enemigos, animación y NavMesh

- Cada nivel tiene **cuatro Warrok colocados en escena**. El modelo es [Enemy.fbx](Assets/Enemy/Enemy.fbx), con [warrok_MAT.mat](Assets/Enemy/warrok_MAT.mat) y texturas en el mismo directorio. Los agentes tienen velocidad **3** y distancia de frenado **1,8**. Cada enemigo detecta a **15 m**, ataca a **2 m** e inflige **10** de daño cada **1 s**. El valor de la escena es de **5 impactos** para morir y **20 puntos** por baja.
- El [controlador EnemyController](Assets/Enemy/EnemyController.controller) contiene `Walk`, `Attack` y `Death`, vinculados a los FBX correspondientes. El código usa el booleano `IsAttacking` y el trigger `Die`. La muerte desactiva el agente y los colliders y elimina la instancia a los **4 s**. El daño se decide por alcance y temporizador. El código puede aplicar el primer golpe antes del contacto visual de la animación y no verifica visibilidad ni diferencia vertical de forma específica. Tampoco alimenta un parámetro de velocidad al Animator para distinguir marcha de reposo.
- `Environment/Platforms` tiene `NavMeshSurface` y referencia [NavMesh-Platforms.asset](Assets/Scenes/Level1/NavMesh-Platforms.asset) en ambos niveles. La superficie recolecta de sus hijos y usa geometría de renderizado. No se encontraron componentes `NavMeshLink` en las dos escenas. Cuando cambie el trazado de `Level2`, conviene hornear datos propios y verificar las rutas entre islas. Una plataforma alcanzable con el salto del jugador puede quedar desconectada para el agente.
- La lectura de un agente en modo edición devolvió `isOnNavMesh=false`. Ese dato requiere verificación en Play Mode antes de concluir si la colocación es válida. `Update` omite agentes fuera de la malla, pero `Die()` escribe `agent.isStopped` sin esa comprobación. Matar un enemigo fuera de la superficie es un caso concreto para reproducir.

## 5. Destrucción, partículas y audio

Se contaron **98 componentes `Obstacle` serializados** por nivel. De ellos, **73** requieren **20** impactos y dan **0** puntos. Los otros **25** dan **10** puntos, con **14** configurados a un impacto y **11** a cinco. La jerarquía `Obstacles` tiene 25 hijos directos entre cajas, vasijas y `Obstacle_01`. El conteo de componentes abarca toda la escena. `Obstacle` conserva un contador por instancia y destruye el objeto completo al superar el umbral. Si se añade otra fuente de impactos, conviene proteger la entrega de puntos frente a dos llamadas antes de que termine el frame y se ejecute `Destroy`.

| Recurso | Uso |
| --- | --- |
| [ImpactEffect.prefab](Assets/Prefabs/ImpactEffect.prefab) | Se instancia en el punto de impacto orientado por la normal. Partícula de una sola emisión, duración configurada de **0,3 s** y acción de parada `Destroy`. |
| [DestroyEffect.prefab](Assets/Prefabs/DestroyEffect.prefab) | Efecto de una sola emisión configurado a **1 s**, con acción de parada `Destroy`. El script además programa su limpieza a **3 s**. |
| [Shoot.wav](Assets/Audio/Shoot/Shoot.wav) y [Impact.wav](Assets/Audio/Impact/Impact.wav) | Disparo mediante `PlayOneShot` en la fuente asignada e impacto mediante `PlayClipAtPoint` en la posición alcanzada. |
| [Explosion.wav](Assets/Audio/Destruction/Explosion.wav) y [Monster.wav](Assets/Audio/EnemyDeath/Monster.wav) | Destrucción y muerte mediante fuentes 2D temporales que se eliminan después del clip. |
| [Música](Assets/Audio/Music/) y audio de Starter Assets | `AudioManager` inicia la música al cargar, en bucle, con volumen **0,369**. Starter Assets dispara pasos y aterrizaje mediante eventos de animación. |

No se encontró un asset `.mixer` en `Assets`. La música y los efectos se controlan desde sus fuentes o volúmenes serializados. La creación repetida de objetos de audio y partículas merece perfilado si se agregan oleadas. La escala de tiempo usada en Game Over también difiere del reloj de reproducción del audio. Conviene comprobar qué sonidos se desea mantener durante la cuenta regresiva.

## 6. Vida, puntaje, interfaz y flujo de niveles

`PlayerHealth` comienza en **100**. Al recibir daño actualiza `HealthText` y el anclaje horizontal de `HealthBarFill`. `ScoreManager` comienza en cero y actualiza `ScoreText` con las recompensas que recibe de enemigos y obstáculos. El HUD usa un Canvas de pantalla, TextMesh Pro y una resolución de referencia de **800 × 600** en el escalador. Para la entrega, verificar alineación de mira, textos y barra en 16:9 y en ventanas estrechas. La zona de caída invoca Game Over directamente, por lo que la barra puede conservar la vida anterior mientras se muestra la derrota.

`GameManager` fija `Time.timeScale = 0`, muestra `GameOverText`, cuenta **10 segundos** con `Time.unscaledDeltaTime`, restablece el tiempo y recarga el índice de la escena. [EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset) contiene `m_Scenes: []`, igual que la respuesta MCP de Build Settings. En la configuración observada, el índice `-1` impide que este código recargue `Level2` correctamente. El conteo termina y el tiempo se restablece antes de intentar la carga, así que un fallo puede dejar el mensaje de derrota visible con la simulación activa.

La única llamada a `SceneManager.LoadScene` encontrada en los scripts de `Assets` pertenece al reinicio. No se encontró un objetivo de victoria, un portal conectado ni una política de arrastre de vida o puntaje. Para el avance eventual, definir primero la condición de salida, registrar el orden de escenas de entrega y decidir qué estado pasa al siguiente nivel. `ScoreManager.Instance` se asigna sin control de duplicados ni limpieza explícita, un punto a revisar si se introducen escenas aditivas o managers persistentes.

## 7. Plataformas móviles y generación dinámica

| Sistema | Evidencia actual | Base reutilizable y condición de integración |
| --- | --- | --- |
| Plataformas móviles | `Platforms` contiene 15 piezas colocadas. No se encontró un controlador propio de trayectorias o waypoints en `Assets/Scripts`, ni un sistema de transporte del jugador asociado al controlador inspeccionado. | Reutilizar geometría y colisión del entorno. Comprobar el arrastre del `CharacterController` en traslación y giro, salto al abandonar la plataforma y detección de suelo. Si los agentes deben cruzar, resolver esa conexión de navegación explícitamente. |
| Generación dinámica de enemigos | Los cuatro enemigos están serializados en cada escena. No se encontró un generador de enemigos, lógica de oleadas ni uso de `NavMesh.SamplePosition` en los scripts revisados. | Extraer un prefab de una instancia completa con modelo, Animator, agente, colliders y `Enemy`. El generador puede reutilizar el sistema de combate y puntaje tras comprobar posiciones sobre la superficie válida. La destrucción actual en `Die()` requeriría otro ciclo de vida si posteriormente se usa pooling. |

## 8. Prefabs, materiales e iluminación

- Los prefabs de [Inferno World](Assets/ithappy/Inferno_World_Free/Prefabs/) organizan plataformas, rocas, decoración y utilería. Ya existen piezas modulares y materiales como [Lava.mat](Assets/ithappy/Inferno_World_Free/Materials/Lava.mat). `LavaFloor` y el trigger de caída son objetos distintos en la jerarquía.
- El prefab [PlayerArmature](<Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerArmature.prefab>) aporta la base del personaje. Para reutilizar el conjunto en un nivel nuevo, conservar las referencias de escena del jugador a cámara, interfaz y managers. Warrok tiene un FBX y un controlador compartidos. No se encontró un prefab de Warrok ya configurado como unidad de juego en `Assets`.
- [GraphicsSettings.asset](ProjectSettings/GraphicsSettings.asset) referencia el perfil URP [High_PipelineAsset.asset](<Assets/Starter Assets/Runtime/Settings/High_PipelineAsset.asset>). La escena guardada contiene `Directional Light` con intensidad **1**, skybox incorporado y niebla desactivada. Antes de la entrega, evaluar visibilidad de plataformas, enemigos y mira con la iluminación y calidad efectivas de la compilación.

## 9. Consola y prioridades

Unity MCP devolvió **0 errores y 2 advertencias** en la consulta de consola.

1. `ApiAccessibleState.cs:46` del paquete `com.unity.ai.assistant` informó que Account API no estuvo accesible tras 30 segundos. El mensaje pertenece a un servicio del editor.
2. `McpLog.cs:45` de Unity MCP registró el uso anterior de `manage_script.read`, que el paquete conserva por compatibilidad. La lectura del código para este informe se realizó desde disco.

| Prioridad | Hallazgo | Verificación para cerrar el riesgo |
| --- | --- | --- |
| Alta | Las escenas faltan en la lista global de compilación y el reinicio depende del índice. | Validar la lista del perfil de entrega y ejecutar Game Over por daño y caída desde cada escena, también en el ejecutable. |
| Alta | `Level2` duplica el contenido guardado de `Level1` y el progreso entre ambos carece de un flujo conectado. | Verificar una partida que empieza en `Level1`, alcanza su condición de salida y entra en un `Level2` diferenciado. |
| Alta al cambiar el mapa | El segundo nivel comparte el bake del primero y las islas pueden quedar desconectadas. | Hornear según el trazado definitivo y probar cada agente y cada cruce previsto desde una partida. |
| Media | Varias referencias críticas se usan directamente, entre ellas cámara, haz, UI, manager y Animator. | En cada escena nueva, comprobar etiquetas y referencias serializadas. Probar disparos, derrota y destrucción con instancias colocadas y generadas. |
| Media | El daño enemigo depende de distancia y tiempo, y se recalcula la ruta cada frame dentro del alcance de detección. | Probar daño entre pisos, con paredes y al cambiar de isla. Perfilar navegación y efectos con la simultaneidad prevista. |

## 10. Inventario de reutilización para Level2

1. **Jugador y combate** — Conservar `PlayerArmature`, cámaras, controlador de tercera persona, disparo y vida. Enlazar cámara principal, `ShootPoint`, haz, fuente de audio y HUD de la nueva escena.
2. **Enemigo modular** — Reutilizar modelo, clips, controlador y `Enemy.cs`. Mantener parámetros y colisión en una plantilla de enemigo antes de incorporar un spawner.
3. **Objetos destructibles** — Reusar `Obstacle.cs` con ajustes por tipo de prop, collider, recompensa y efectos compartidos.
4. **HUD y estado de partida** — Reutilizar Canvas, `PlayerHealth`, `ScoreManager`, `KillZone` y la interfaz de derrota. La progresión de escenas y la persistencia entre niveles son trabajo pendiente.
5. **Entorno y presentación** — Reusar prefabs, materiales, iluminación, partículas y clips. Mantener el bake de navegación asociado al trazado que representa.
