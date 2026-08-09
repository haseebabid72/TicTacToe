using UnityEngine;
using Unity.Netcode;

public class GameVisualManager : NetworkBehaviour
{

    private const float GRID_SIZE = 3.1f;
    [SerializeField] private Transform crossPrefab;
    [SerializeField] private Transform circlePrefab;
    [SerializeField] private Transform lineCompletePrefab;

    private void Start()
    {
        GameManager.Instance.OnClickedOnGridPosition += GameManager_OnClickedOnGridPosition;
        GameManager.Instance.OnGameWin += GameManager_OnGameWin;
    }

    private void GameManager_OnClickedOnGridPosition(object sender, GameManager.OnClickedOnGridPositionEventArgs e)
    {
        Debug.Log($"Clicked on grid position: {e.x}, {e.y}");
        SpawnObjectRpc(e.x, e.y, e.playerType);
    }

    private void GameManager_OnGameWin(object sender, GameManager.OnGameWinEventArgs e)
    {
        if (!IsServer)
        {
            return;
        }

        Quaternion rotation = Quaternion.identity;
        switch (e.lineDirection)
        {
            case GameManager.WinLineDirection.Vertical:
                rotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            case GameManager.WinLineDirection.DiagonalDescending:
                rotation = Quaternion.Euler(0f, 0f, 45f);
                break;
            case GameManager.WinLineDirection.DiagonalAscending:
                rotation = Quaternion.Euler(0f, 0f, -45f);
                break;
            case GameManager.WinLineDirection.Horizontal:
            default:
                rotation = Quaternion.identity;
                break;
        }

        Transform lineCompleteTransform = Instantiate(lineCompletePrefab, GetGridWorldPosition(e.centerGridPosition.x, e.centerGridPosition.y), rotation);
        lineCompleteTransform.GetComponent<NetworkObject>().Spawn(true);
    }

    [Rpc(SendTo.Server)]
    private void SpawnObjectRpc(int x, int y, GameManager.PlayerType playerType)
    {
        Debug.Log($"Spawning object at {x}, {y}");
        Transform prefab;
        switch (playerType)
        {
            default:
            case GameManager.PlayerType.Cross:
                prefab = crossPrefab;
                break;
            case GameManager.PlayerType.Circle:
                prefab = circlePrefab;
                break;
        }
        Transform spawnedCrossTransform = Instantiate(prefab, GetGridWorldPosition(x, y), Quaternion.identity);
        spawnedCrossTransform.GetComponent<NetworkObject>().Spawn(true);
    }

    private Vector2 GetGridWorldPosition(int x, int y)
    {
        return new Vector2(-GRID_SIZE + x * GRID_SIZE, -GRID_SIZE + y * GRID_SIZE);
    }

}
