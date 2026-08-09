using UnityEngine;
using Unity.Netcode;
using System;
public class GameManager : NetworkBehaviour
{

    public static GameManager Instance { get; private set; }
    public event EventHandler<OnClickedOnGridPositionEventArgs> OnClickedOnGridPosition;
    public event EventHandler OnGameStarted;
    public event EventHandler OnCurrentPlayablePlayerTypeChanged;
    public event EventHandler<OnGameWinEventArgs> OnGameWin;
    public class OnGameWinEventArgs : EventArgs
    {
        public Vector2Int centerGridPosition;
        public WinLineDirection lineDirection;
        public PlayerType winningPlayerType;
    }
    public enum WinLineDirection
    {
        Horizontal,
        Vertical,
        DiagonalDescending,
        DiagonalAscending
    }
    public enum PlayerType
    {
        None,
        Cross,
        Circle
    }
    public class OnClickedOnGridPositionEventArgs : EventArgs
    {
        public int x;
        public int y;
        public PlayerType playerType;
    }


    private NetworkVariable<PlayerType> currentPlayablePlayerType = new NetworkVariable<PlayerType>();
    private PlayerType localPlayerType;
    private PlayerType[,] PlayerTypeArray;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
        }
        Instance = this;
        PlayerTypeArray = new PlayerType[3, 3];
    }

    public override void OnNetworkSpawn()
    {
        if (NetworkManager.Singleton.LocalClientId == 0)
        {
            localPlayerType = PlayerType.Cross;
        }
        else
        {
            localPlayerType = PlayerType.Circle;
        }
        if (IsServer)
        {
            currentPlayablePlayerType.Value = PlayerType.Cross;
            NetworkManager.Singleton.OnClientConnectedCallback += NetworkManager_OnClientConnectedCallback;
        }

        currentPlayablePlayerType.OnValueChanged += (PlayerType oldPlayerType, PlayerType newPlayerType) =>
        {
            OnCurrentPlayablePlayerTypeChanged?.Invoke(this, EventArgs.Empty);
        };
    }

    private void NetworkManager_OnClientConnectedCallback(ulong obj)
    {
        if (NetworkManager.Singleton.ConnectedClients.Count == 2)
        {
            currentPlayablePlayerType.Value = PlayerType.Cross;
            TriggerOnGameStartedRpc();
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameStartedRpc()
    {
        OnGameStarted?.Invoke(this, EventArgs.Empty);
    }

    [Rpc(SendTo.Server)]
    public void ClickedOnGridPositionRpc(int x, int y, PlayerType playerType){
        Debug.Log("Clicked on grid position: X: " + x + " Y: " + y);
        if (playerType != currentPlayablePlayerType.Value)
        {
            return;
        }

        if (PlayerTypeArray[x, y] != PlayerType.None)
        {
            // The grid position is already occupied, ignore the click
            return;
        }
        PlayerTypeArray[x, y] = playerType;
        OnClickedOnGridPosition?.Invoke(this, new OnClickedOnGridPositionEventArgs { x = x, y = y, playerType = playerType });

        // Switch to the other player's turn
        switch (currentPlayablePlayerType.Value)
        {
            default:
            case PlayerType.Cross:
                currentPlayablePlayerType.Value = PlayerType.Circle;
                break;
            case PlayerType.Circle:
                currentPlayablePlayerType.Value = PlayerType.Cross;
                break;
        }
        TestWinner();
    }

    private bool TestWinnerLine(PlayerType a, PlayerType b, PlayerType c)
    {
        return a != PlayerType.None && a == b && b == c;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameWinRpc(int centerGridPositionX, int centerGridPositionY, WinLineDirection lineDirection, PlayerType winningPlayerType)
    {
        Debug.Log($"TriggerOnGameWinRpc received. IsServer={IsServer} IsHost={IsHost} IsClient={IsClient} localPlayerType={localPlayerType} winningPlayerType={winningPlayerType} hasSubscribers={OnGameWin != null}");
        OnGameWin?.Invoke(this, new OnGameWinEventArgs { centerGridPosition = new Vector2Int(centerGridPositionX, centerGridPositionY), lineDirection = lineDirection, winningPlayerType = winningPlayerType });
    }

    private void TestWinner()
    {
        if (TestWinnerLine(PlayerTypeArray[0, 0], PlayerTypeArray[1, 1], PlayerTypeArray[2, 2]))
        {
            Debug.Log("Winner: " + PlayerTypeArray[0, 0]);
            currentPlayablePlayerType.Value = PlayerType.None; // Stop the game after a winner is found
            TriggerOnGameWinRpc(1, 1, WinLineDirection.DiagonalDescending, PlayerTypeArray[0, 0]);
        }
        else if (TestWinnerLine(PlayerTypeArray[0, 2], PlayerTypeArray[1, 1], PlayerTypeArray[2, 0]))
        {
            Debug.Log("Winner: " + PlayerTypeArray[0, 2]);
            currentPlayablePlayerType.Value = PlayerType.None; // Stop the game after a winner is found
            TriggerOnGameWinRpc(1, 1, WinLineDirection.DiagonalAscending, PlayerTypeArray[0, 2]);
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                if (TestWinnerLine(PlayerTypeArray[i, 0], PlayerTypeArray[i, 1], PlayerTypeArray[i, 2]))
                {
                    Debug.Log("Winner: " + PlayerTypeArray[i, 0]);
                    currentPlayablePlayerType.Value = PlayerType.None; // Stop the game after a winner is found
                    TriggerOnGameWinRpc(i, 1, WinLineDirection.Vertical, PlayerTypeArray[i, 0]);
                    return;
                }
                if (TestWinnerLine(PlayerTypeArray[0, i], PlayerTypeArray[1, i], PlayerTypeArray[2, i]))
                {
                    Debug.Log("Winner: " + PlayerTypeArray[0, i]);
                    currentPlayablePlayerType.Value = PlayerType.None; // Stop the game after a winner is found
                    TriggerOnGameWinRpc(1, i, WinLineDirection.Horizontal, PlayerTypeArray[0, i]);
                    return;
                }
            }
        }
    }

    public PlayerType GetLocalPlayerType()
    {
        return localPlayerType;
    }

    public PlayerType GetCurrentPlayablePlayerType()
    {
        return currentPlayablePlayerType.Value;
    }
}
