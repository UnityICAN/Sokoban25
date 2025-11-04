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

        // Check validity of desired position
        if (desiredPosition.x > 0
            && desiredPosition.x < BoardManager.SIZE
            && desiredPosition.y > 0
            && desiredPosition.y < BoardManager.SIZE
            && boardManager.Board[desiredPosition.x, desiredPosition.y] == false)
        {
            playerPosition = desiredPosition;
            UpdateTransformPosition();
        }
    }
}
