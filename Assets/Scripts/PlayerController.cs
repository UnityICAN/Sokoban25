using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField] private Transform playerTransform;

    private BoardManager boardManager;
    private Vector2Int playerPosition;

    public void Init(Vector2Int playerPosition,
        BoardManager boardManager) { // initialized by board
        this.playerPosition = playerPosition;
        this.boardManager = boardManager;
        UpdateTransformPosition();
    }

    private void UpdateTransformPosition() { // Update visual position
        playerTransform.position = new Vector3(
            playerPosition.x,
            -playerPosition.y,
            0f);
    }

    void Update() {
        Vector2Int desiredPosition = playerPosition;

        // Calculate desired position based on inputs
        if (Input.GetKeyDown(KeyCode.D)) { // Right
            desiredPosition += new Vector2Int(1, 0);
        } else if (Input.GetKeyDown(KeyCode.W)) { // Up
            desiredPosition += new Vector2Int(0, -1);
        } else if (Input.GetKeyDown(KeyCode.A)) { // Left
            desiredPosition += new Vector2Int(-1, 0);
        } else if (Input.GetKeyDown(KeyCode.S)) { // Down
            desiredPosition += new Vector2Int(0, 1);
        }

        // Check if player in bounds and not moving in wall
        if (desiredPosition.x < 0
            || desiredPosition.x >= BoardManager.SIZE
            || desiredPosition.y < 0
            || desiredPosition.y >= BoardManager.SIZE
            || boardManager.Board[desiredPosition.y, desiredPosition.x] == TileType.Wall)
            return;

        // Check if player is trying to move on box
        if (boardManager.Board[desiredPosition.y, desiredPosition.x] == TileType.Box)
        {
            // Calculate box desired position
            Vector2Int boxDesiredPosition = desiredPosition + (desiredPosition - playerPosition);

            // Check if box is trying to move on another box or wall
            if (boardManager.Board[boxDesiredPosition.y, boxDesiredPosition.x] == TileType.Wall
                || boardManager.Board[boxDesiredPosition.y, boxDesiredPosition.x] == TileType.Box)
                return;

            // Update box on board
            boardManager.Board[desiredPosition.y, desiredPosition.x] = TileType.Floor;
            boardManager.Board[boxDesiredPosition.y, boxDesiredPosition.x] = TileType.Box;
            boardManager.RedrawBoard();
        }

        // Update player
        playerPosition = desiredPosition;
        UpdateTransformPosition();
    }
}
