using UnityEngine;

public class BoardManager : MonoBehaviour {
    [SerializeField] private Transform boardTransform;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject boxPrefab;

    [SerializeField] private LevelObject level;

    public const int SIZE = 6;

    public TileType[,] Board { get; private set; } = new TileType[SIZE, SIZE];
    private GameObject playerInstance;

    void Start() {
        LoadLevel(level);
    }

    public void LoadLevel(LevelObject levelObject)
    {
        string[] levelLines = levelObject.LevelContent.Split(new char[] { '\n' });
        char[,] levelCharacters = new char[SIZE, SIZE];

        // Build characters matrix
        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
                levelCharacters[row, col] = levelLines[row][col];
        }

        // Interpret characters matrix
        Vector2Int initialPlayerPosition = Vector2Int.zero;
        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
            {
                switch (levelCharacters[row, col])
                {
                    case 'P':
                        Board[row, col] = TileType.Floor;
                        initialPlayerPosition = new Vector2Int(col, row);
                        break;
                    case 'F':
                        Board[row, col] = TileType.Floor;
                        break;
                    case 'W':
                        Board[row, col] = TileType.Wall;
                        break;
                    case 'B':
                        Board[row, col] = TileType.Box;
                        break;
                }
            }
        }

        if (playerInstance != null)
            Destroy(playerInstance);

        // Player generation
        playerInstance = Instantiate(playerPrefab,
            new Vector3(initialPlayerPosition.x, -initialPlayerPosition.y, 0f),
            Quaternion.identity);
        // Give initial position
        playerInstance.GetComponent<PlayerController>().Init(initialPlayerPosition, this);

        // Tile generation
        RedrawBoard();
    }

    public void RedrawBoard()
    {
        foreach (Transform child in boardTransform)
        {
            Destroy(child.gameObject);
        }

        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
            {
                switch (Board[row, col])
                {
                    case TileType.Wall:
                        {
                            GameObject tileInstance = Instantiate(wallPrefab,
                                new Vector3(col, -row, 0f),
                                Quaternion.identity,
                                boardTransform);
                            tileInstance.name = $"Wall {row}x{col}";
                            break;
                        }
                    case TileType.Floor:
                        {
                            GameObject tileInstance = Instantiate(floorPrefab,
                                new Vector3(col, -row, 0f),
                                Quaternion.identity,
                                boardTransform);
                            tileInstance.name = $"Floor {row}x{col}";
                            break;
                        }
                    case TileType.Box:
                        {
                            GameObject tileInstance = Instantiate(boxPrefab,
                                new Vector3(col, -row, 0f),
                                Quaternion.identity,
                                boardTransform);
                            tileInstance.name = $"Box {row}x{col}";
                            break;
                        }
                }
            }
        }
    }
}
