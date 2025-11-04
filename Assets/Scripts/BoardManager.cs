using UnityEngine;

public class BoardManager : MonoBehaviour {
    [SerializeField] private Transform boardTransform;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject wallPrefab;
    public const int SIZE = 6;

    public bool[,] Board { get; private set; } = new bool[SIZE, SIZE];
    private Vector2Int initialPlayerPosition;

    void Start() {
        // Fake player position
        initialPlayerPosition = new Vector2Int(2, 2);

        // Fake board (TODO: Replace with level loading)
        for (int row = 0; row < SIZE; row++) {
            for (int col = 0; col < SIZE; col++) {
                if (row == 0 || row == SIZE - 1 || col == 0 || col == SIZE - 1)
                    Board[row, col] = true; // On met des murs sur les bords
                else Board[row, col] = false;
            }
        }

        // Player generation
        GameObject player = Instantiate(playerPrefab,
            new Vector3(initialPlayerPosition.x, -initialPlayerPosition.y, 0f),
            Quaternion.identity);
        // Give initial position
        player.GetComponent<PlayerController>().Init(initialPlayerPosition, this);

        // Tile generation
        for (int row = 0; row < SIZE; row++) {
            for (int col = 0; col < SIZE; col++) {
                if (Board[row, col] == true) {
                    GameObject tileInstance = Instantiate(wallPrefab,
                        new Vector3(col, -row, 0f),
                        Quaternion.identity,
                        boardTransform);
                    tileInstance.name = $"Wall {row}x{col}";
                } else {
                    GameObject tileInstance = Instantiate(floorPrefab,
                        new Vector3(col, -row, 0f),
                        Quaternion.identity,
                        boardTransform);
                    tileInstance.name = $"Floor {row}x{col}";
                }
            }
        }
    }
}
