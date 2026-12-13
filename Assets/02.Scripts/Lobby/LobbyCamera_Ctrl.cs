using UnityEngine;
using UnityEngine.EventSystems;

// 로비 카메라 드래그 이동 및 마우스 휠 줌을 처리하는 컨트롤러
public class LobbyCamera_Ctrl : MonoBehaviour
{
    #region 필드

    [Header("줌")]
    // 줌 속도
    public float zoomSpeed = 2f;
    // 최소 줌 크기
    public float minZoom = 3f;
    // 최대 줌 크기
    public float maxZoom = 12f;

    [Header("이동 경계 (지면 XZ 월드 좌표)")]
    // 카메라 이동 최소 경계 (X, Z)
    public Vector2 minBounds = new Vector2(-40f, -46f);
    // 카메라 이동 최대 경계 (X, Z)
    public Vector2 maxBounds = new Vector2(40f, 51f);

    // 카메라 컴포넌트 참조
    Camera cam;
    // 드래그 중 여부
    bool isDragging;
    // 이전 프레임 마우스의 지면 좌표
    Vector3 prevGroundPos;

    // Y=0 지면 평면 (정적 공유)
    static readonly Plane ground = new Plane(Vector3.up, Vector3.zero);

    #endregion

    #region 초기화

    // 카메라 컴포넌트 참조 획득
    void Awake() => cam = GetComponent<Camera>();

    #endregion

    #region 입력 처리

    // 매 프레임 드래그 이동과 줌 입력을 처리
    void Update()
    {
        HandleDrag();
        HandleZoom();
    }

    #endregion

    #region 드래그 이동

    // 마우스 드래그로 카메라를 XZ 평면에서 이동 (UI 위 클릭 무시)
    void HandleDrag()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            isDragging = true;
            prevGroundPos = RayToGround(Input.mousePosition);
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector3 currGroundPos = RayToGround(Input.mousePosition);
            Vector3 delta = prevGroundPos - currGroundPos;

            // Y(높이)는 건드리지 않고 XZ만 이동
            Vector3 pos = transform.position;
            pos.x += delta.x;
            pos.z += delta.z;

            transform.position = Clamp(pos);

            // 다음 프레임 기준점 갱신
            prevGroundPos = RayToGround(Input.mousePosition);
        }

        if (Input.GetMouseButtonUp(0))
            isDragging = false;
    }

    // 카메라가 바라보는 지면 포커스를 경계 안으로 클램프
    Vector3 Clamp(Vector3 camPos)
    {
        Ray ray = new Ray(camPos, transform.forward);
        if (ground.Raycast(ray, out float dist))
        {
            Vector3 focus = ray.GetPoint(dist);
            camPos.x += Mathf.Clamp(focus.x, minBounds.x, maxBounds.x) - focus.x;
            camPos.z += Mathf.Clamp(focus.z, minBounds.y, maxBounds.y) - focus.z;
        }
        return camPos;
    }

    #endregion

    #region 줌

    // 마우스 휠로 카메라 orthographicSize를 조정하여 줌
    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll == 0f) return;
        cam.orthographicSize = Mathf.Clamp(
            cam.orthographicSize - scroll * zoomSpeed, minZoom, maxZoom);
    }

    #endregion

    #region 유틸리티

    // 스크린 좌표를 Y=0 지면 월드 좌표로 레이캐스트하여 반환
    Vector3 RayToGround(Vector2 screenPos)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        return ground.Raycast(ray, out float dist) ? ray.GetPoint(dist) : transform.position;
    }

    #endregion
}
