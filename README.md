# Tic-Tac-Toe (Unity Multiplayer)

A 2-player online Tic-Tac-Toe built in Unity, using Unity Netcode for GameObjects for host/client networking.

## How It Works

- One player starts a **Host**, the other joins as a **Client**.
- The host is always **Cross** (connects first, client ID 0) and the client is always **Circle**.
- Players take turns clicking a grid cell to place their symbol. Turns and win detection are validated server-side (the host is authoritative), so both players always see a consistent board.
- When a line of three is completed, a line is drawn through it and both players see a "You Win!" / "You Lose!" screen.

## Requirements

- Unity **6000.3.18f1** (Unity 6)
- Key packages (see `Packages/manifest.json`):
  - `com.unity.netcode.gameobjects` — multiplayer networking
  - `com.unity.multiplayer.playmode` — testing multiple players from the Editor
  - `com.unity.render-pipelines.universal` — URP
  - TextMesh Pro (UI text)

## Running the Game

1. Open the project in Unity 6000.3.18f1 (or newer compatible 6000.3.x).
2. Open `Assets/Scenes/GameScene.unity`.
3. Enter Play Mode.
4. To test locally with two players, use **Multiplayer Play Mode** (Window > Multiplayer Play Mode) to run a second virtual player, or make two separate builds:
   - Instance 1: click **Host** to start hosting.
   - Instance 2: click **Client** to connect.
5. Once both players are connected, the game starts automatically and Cross (host) takes the first turn.

## Project Structure

```
Assets/
  Scenes/
    GameScene.unity        Main gameplay scene
  Scripts/
    GameManager.cs          Server-authoritative game state, turn order, win detection
    GameVisualManager.cs    Spawns X/O pieces and the win-line visual
    GameOverUI.cs            "You Win!" / "You Lose!" result screen
    PlayerUI.cs              Turn indicator arrows and "You" labels
    NetworkManagerUI.cs      Host/Client start buttons
    GridPosition.cs          Per-cell click handling
```

## Networking Notes

- `GameManager` is a `NetworkBehaviour` that owns the 3x3 board state and current turn as a `NetworkVariable`.
- Grid clicks are sent to the server via `ClickedOnGridPositionRpc` (`Rpc(SendTo.Server)`), validated there, then broadcast results (game start, win/loss) back to all clients via `Rpc(SendTo.ClientsAndHost)` RPCs so both players' UIs stay in sync.
- The win-line visual object is only spawned by the server (`IsServer` check) and replicated to clients automatically via `NetworkObject.Spawn()`.
