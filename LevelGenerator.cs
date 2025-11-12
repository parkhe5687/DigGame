using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelGenerator : MonoBehaviour
{
    [Header("설정")]
    public Tilemap tilemap;       // 블록을 깔아둘 타일맵
    public float riseSpeed = 1.0f; // 바닥이 올라오는 속도
    public int width = 6;         // 가로 타일 개수 (이미지상 6~7칸 정도로 보임)
    public int startHeight = 10;  // 처음에 미리 만들어둘 높이

    [Header("블록 종류 (타일 에셋을 여기에 드래그)")]
    public TileBase normalTile;
    public TileBase giftTile;
    public TileBase monsterTile;
    public TileBase crystalTile;

    private int currentBottomY = 0; // 현재 생성해야 할 가장 아래 줄의 Y 좌표

    void Start()
    {
        // 게임 시작 시 초기 바닥 생성
        for (int i = 0; i < startHeight; i++)
        {
            GenerateRow(currentBottomY);
            currentBottomY--; // 아래로 한 칸씩 내려가며 생성
        }
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return; // 게임오버면 정지

        // 1. 바닥 전체(Grid)를 위로 올리기
        transform.Translate(Vector3.up * riseSpeed * Time.deltaTime);

        // 2. 바닥이 일정 높이만큼 올라갔는지 체크하여 새 줄 생성
        // Grid의 Y 위치가 올라간 만큼, 아래쪽에 빈 공간이 생김
        // 여기서는 간단하게 Grid의 위치를 기준으로 계산합니다.

        // 팁: 월드 좌표상에서 특정 위치(화면 아래)가 비었는지 확인하는 로직이 필요합니다.
        // 가장 쉬운 방법: Grid 오브젝트가 1칸(1.0f) 올라갈 때마다 줄 생성
        if (transform.position.y > -currentBottomY * 1.0f - startHeight)
        {
            // (이 조건문은 단순화된 예시이며, 실제로는 화면 아래 좌표를 체크하는 게 더 정확합니다)
            // 여기서는 "계속 생성"의 개념을 보여드리기 위해 매 프레임 체크 대신
            // Grid가 위로 올라감에 따라 아래에 계속 붙이는 방식을 사용합니다.

            GenerateRow(currentBottomY);
            currentBottomY--;
        }
    }

    // 한 줄을 랜덤하게 채우는 함수
    void GenerateRow(int y)
    {
        for (int x = -width / 2; x <= width / 2; x++) // 중앙을 0으로 잡고 좌우로 배치
        {
            Vector3Int pos = new Vector3Int(x, y, 0);
            TileBase selectedTile = SelectRandomTile();
            tilemap.SetTile(pos, selectedTile);
        }
    }

    // 확률에 따라 타일 선택
    TileBase SelectRandomTile()
    {
        int rand = Random.Range(0, 100);

        if (rand < 70) return normalTile;       // 70% 확률로 일반 블록
        else if (rand < 80) return giftTile;    // 10% 확률로 선물
        else if (rand < 90) return crystalTile; // 10% 확률로 크리스탈
        else return monsterTile;                // 10% 확률로 몬스터
    }
}