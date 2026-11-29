# Corrección del elevador P07 · Fase 2.3.1

## Causa comprobada

La cubierta de P07 estaba centrada en **X = 41,60 m** y el collider en **X = 36,80 m**. El desfase de **4,80 m** dejaba únicamente **0,20 m** de solape de las dos huellas de 5 m sobre X. El `BoxCollider` de la raíz estaba habilitado, era sólido y pertenecía a `Default`, la capa que detecta el jugador. Tenía tamaño local **4 × 0,42 × 5 m**, centro local **(0; −0,21; 0)** y huella mundial **5 × 5 m** por la escala X de 1,25. La cubierta, la roca visual y los cuatro cristales eran hijos sin colliders.

Un rayo vertical bajo el centro de la cubierta falló, mientras que el mismo rayo bajo el centro de la raíz encontró el collider. En un ensayo de diagnóstico en Play Mode, el controlador real situado encima de la cubierta visible cayó mientras la plataforma subía. A los 0,48 s, el jugador estaba en **(41,60; 0,69; 20,05)**, la cara superior del collider en **Y = 4,175 m**, `Grounded = false`, la velocidad vertical del motor era **−9,19 m/s** y el apoyo estaba vacío.

## Cambio

Se recentraron únicamente los seis hijos visuales de P07 en [Level2.unity](Assets/Scenes/Level2.unity), desplazándolos **−4,80 m en X mundial**. La huella visible y la colisión quedaron centradas en **(36,80; Z = 20,05)** y el rayo bajo la cubierta volvió a impactar el collider. La superficie visual queda unos **8 mm** por debajo de la cara superior física, como antes. Se conservaron el collider, la ruta, la velocidad, los materiales y el punto de atraque. El [respaldo previo](Backups/Fase2.3.1-20261128-202544/) incluye la escena y ambos scripts de transporte.

`PlatformRider` consulta el apoyo en `Update` con orden **−200**. `MovingPlatform` se mueve en `Update` con orden **−100**, aplica una vez el delta al jugador si tiene apoyo y sincroniza transforms en ese caso. Con `Physics.autoSyncTransforms` desactivado, sin pasajero se observó el desfase temporal de la actualización de físicas. `ThirdPersonController` ejecuta gravedad, comprobación de suelo y su única llamada a `CharacterController.Move` en `Update`. Su `LateUpdate` actualiza la cámara. La gravedad sigue siendo **−15 m/s²**, la prueba de suelo usa radio **0,28 m** y desplazamiento vertical **−0,14 m**. El fallo reproducido se explica por la separación de las superficies en X. Los scripts, el orden de ejecución y el esquema sin Rigidbody se conservaron.

## Resultados en Play Mode

Se aplicó entrada automatizada de Starter Assets al controlador real. Cada caso se preparó en su posición inicial y se observó el movimiento resultante. Las entradas en P07 y el salto a P08 tuvieron fases de despegue, vuelo y aterrizaje reales. Se registraron posición, cara superior del collider, delta vertical, velocidad del motor, `Grounded` y apoyo.

| Prueba | Límite 30 FPS | Límite 60 FPS | Límite 120 FPS |
| --- | --- | --- | --- |
| Promedio observado en el editor | 28,3 FPS | 58,2 FPS | 116,4 FPS |
| Salto desde P06 y aterrizaje cerca del extremo inferior | Pasó | Pasó | Pasó |
| Aterrizaje con P07 subiendo y bajando | Pasaron ambos | Pasaron ambos | Pasaron ambos |
| Cinco ciclos completos en reposo, con apoyo y `Grounded` | 1.833 de 1.833 fotogramas | 3.714 de 3.714 | 7.422 de 7.422 |
| Caminata durante el ascenso | 0,740 m | 0,742 m | 0,726 m |
| Giro y desplazamiento lateral durante el descenso | 0,851 m | 0,853 m | 0,839 m |
| Salto desde P07 y aterrizaje en P08 | Pasó | Pasó | Pasó |
| Salto lateral voluntario, pérdida de apoyo y caída por gravedad | Pasó | Pasó | Pasó |

La altura relativa entre el jugador y el elevador se mantuvo constante a cuatro decimales en los ciclos en reposo. En una muestra ascendente a 60 FPS, el jugador estaba en **(36,81; 3,71; 19,13)** y el collider en **Y = 3,715 m**. En una muestra descendente del mismo ensayo, el jugador estaba en **(36,86; 3,22; 19,15)** y el collider en **Y = 3,232 m**. Ambas muestras tuvieron `Grounded = true` y apoyo P07. El editor registró un desplazamiento horizontal residual aproximado de **0,12 m** durante los cinco ciclos con el límite de 120 FPS, sin pérdida de apoyo. Se restauraron los ajustes temporales de FPS y se eliminó la instrumentación del editor.

## Regresión y pendientes

P04, P10 y P14 conservaron el transporte sobre sus colliders. En la prueba de apoyo se desplazaron **1,60 m**, **1,61 m** y **1,68 m**, respectivamente, con deriva relativa máxima por debajo de 4 mm. Sus cubiertas presentan desfases visuales preexistentes en X de **2,76 m**, **3,01 m** y **3,01 m**. La prueba confirma el transporte sobre la superficie física. La alineación visible queda pendiente y está fuera del alcance de esta corrección.

Unity MCP devolvió **0 errores** y una advertencia del servicio de cuenta del editor. Los hashes de Level1 y de su NavMesh permanecieron idénticos. La comparación con el respaldo de Level2 mostró que los únicos cambios de escena son las seis posiciones de los hijos de P07. Los scripts de transporte conservan su contenido original.
