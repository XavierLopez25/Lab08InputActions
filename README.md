# Lab08 Input Actions

Escena principal: `Assets/Scenes/Lab08_CustomMap.unity`.

## Entorno agregado
- Mapa nuevo desde cero para el laboratorio (plataformas, muros laterales y zona de caída).
- `RespawnPoint` para reinicio del jugador.
- `DamageZone` (piso rojo) con respawn y vibración.
- `GoalPlatform` como plataforma final del recorrido.
- Iluminación básica con `Directional Light`.

## Controles - Xbox One (Gamepad)
- Mover: `Left Stick`
- Cámara: `Right Stick`
- Saltar: `A`
- Sprint: `LT`
- Interactuar: `X`

### Haptics (Xbox One)
- Salto: vibración corta.
- Interacción (`X`): vibración media.
- Caída en `DamageZone`: vibración fuerte + respawn.

## Controles - Keyboard/Mouse (WASD)
- Mover: `W A S D` (también flechas)
- Cámara: movimiento del mouse
- Saltar: `Space`
- Sprint: `Left Shift`
- Interactuar: `E`

## Input System
- Asset custom: `Assets/Input/Lab08PlayerControls.inputactions`
- El `PlayerInput` del jugador usa ese asset.
- El proyecto está configurado para usar únicamente el New Input System.
