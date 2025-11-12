using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    // 'GameManager'에 접근하기 위해 필요
    private GameManager gameManager;
    private Tilemap tilemap;

    public float moveDistance = 1.0f; // 한 번에 이동할 거리 (타일 1칸 크기)

    void Start()
    {
        // GameManager 인스턴스를 찾아옴
        gameManager = GameManager.Instance;
        // GameManager가 관리하는 타일맵을 가져옴
        tilemap = gameManager.tilemap;
    }

    // --- 버튼 연결용 함수 ---

    // 왼쪽 이동
    public void MoveLeft()
    {
        // transform.position을 직접 조작하여 한 칸씩 이동
        transform.position += new Vector3(-moveDistance, 0, 0);
    }

    // 오른쪽 이동
    public void MoveRight()
    {
        transform.position += new Vector3(moveDistance, 0, 0);
    }

    // 아래 파기 (핵심 로직)
    public void Dig()
    {
        // 1. 게임 매니저에게 "파도 돼?"라고 물어봄
        if (!gameManager.CanDig())
        {
            // 횟수 없으면 아무것도 안 함
            return;
        }

        // 2. 플레이어의 현재 위치(World)를 타일맵 좌표(Cell)로 변환
        // transform.position은 (0.5, 1.2) 같은 실수지만, 
        // Cell 좌표는 (0, 1), (1, 2) 같은 정수입니다.
        Vector3Int playerCellPos = tilemap.WorldToCell(transform.position);

        // 3. 목표 타겟: 플레이어 바로 아래 칸
        // (주의: 이미지에서는 '발밑'을 파괴하는 버튼이 2개였습니다. 
        // 만약 왼쪽 아래, 오른쪽 아래를 구분해야 한다면 로직이 복잡해집니다.)
        // 여기서는 '캐릭터 정중앙 아래'를 파는 것으로 구현합니다.
        Vector3Int targetCell = playerCellPos + Vector3Int.down;

        // 4. 해당 위치에 타일이 있는지 확인
        if (tilemap.HasTile(targetCell))
        {
            // 5. 타일 제거 (null로 설정하면 타일이 사라짐)
            tilemap.SetTile(targetCell, null);

            // 6. 게임 매니저에게 "블록 팠어!"라고 알림
            gameManager.OnBlockDug();
        }

        // (참고) 만약 이미지처럼 '왼쪽 아래', '오른쪽 아래' 버튼을 구현하려면:
        // public void DigLeftDown() { ... targetCell = playerCellPos + new Vector3Int(-1, -1, 0); ... }
        // public void DigRightDown() { ... targetCell = playerCellPos + new Vector3Int(1, -1, 0); ... }
        // 이미지의 버튼은 '발밑'을 파괴하는 아래 버튼 2개라고 하셨는데,
        // 이것이 '왼쪽 발밑', '오른쪽 발밑'을 의미한다면 위처럼 함수를 2개 만드셔야 합니다.
        // 지금은 '아래 버튼 2개'가 모두 '정중앙 아래'를 파는 것으로 가정했습니다.
    }
}