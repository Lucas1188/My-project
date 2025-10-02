using UnityEngine;
#nullable enable
public class MainCamera : MonoBehaviour
{
    private Camera? _camera;
    public BoxCollider2D? boundsAsset;
    void Awake()
    {   //Ensure MainCamera is executing in default time
        Debug.Log("Camera Awake");
        if (!GameManager.Instance) return;
        GameManager.Instance.OnControllableCharacterChanged += ChangedControllable;
    }
    void OnDestroy()
    {
        Debug.Log("Camera destroyed");
        if (!GameManager.Instance) return;
        GameManager.Instance.OnControllableCharacterChanged -= ChangedControllable;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetCamera();
    }
    // Update is called once per frame
    void LateUpdate()
    {
        if (mainControllable == null) return;
        if (_camera == null)
        {
            //Praying now
            Debug.Log("Praying");
            if (!GetCamera()) return;
        }
        //Keeping it simple and blindly polling the controllable
        Vector2 screenRatioTarget = mainControllable.TargetCharacterPosition();
        screenRatioTarget = new()
        {
            x = Mathf.Clamp01(screenRatioTarget.x),
            y = Mathf.Clamp01(screenRatioTarget.y),
        };
        Vector3 screenPixelPt = new Vector3(
            screenRatioTarget.x * Screen.width,
            screenRatioTarget.y * Screen.height,
            0
        );
        Vector3 camera_pos = _camera!.transform.position;
        Vector3 screenWorldPt = _camera!.ScreenToWorldPoint(screenPixelPt);
        screenWorldPt.z = camera_pos.z;
        Vector3 offset_req = screenWorldPt - camera_pos;
        //compute target world point
        Vector3 charPt = mainControllable.WorldPosition();
        Vector3 charVelLookahead = mainControllable.TargetLookAhead();
        Vector3 worldTargetPt = charPt + charVelLookahead;
        worldTargetPt.z = camera_pos.z;

        Vector3 new_campt = worldTargetPt + offset_req;
        //lerp camera
        float lerpAmt = Mathf.Clamp(mainControllable.Aggression() * Time.deltaTime, 0.0f, 1f);
        //Debug.Log($"CHR:{screenWorldPt} SCR:{offset_req} TGT:{new_campt} LERP:{lerpAmt} SPT:{screenPixelPt}");

        _camera.transform.position += (new_campt - camera_pos) * lerpAmt;
        ClampToCollider();
    }
    bool GetCamera()
    {
        _camera = this.gameObject.GetComponent<Camera>();
        boundsAsset = GameManager.Instance!.cameraBounds;
        return _camera != null;
    }
    private IControllable? mainControllable;
    void ChangedControllable(IControllable controllable)
    {
        mainControllable = controllable;
    }
     void ClampToCollider()
    {
        if (!boundsAsset)
        {
            boundsAsset = GameManager.Instance!.cameraBounds;
            Debug.Log("Grabbing bounds");
            return;
        }
        if (_camera == null)
        {
            Debug.LogError("No Camera!");
            return;
        }
        float camHeight = _camera.orthographicSize * 2;
        float camWidth = camHeight * _camera.aspect;

        Vector3 pos = transform.position;

        // This only clamps to the collider's AABB:
        Bounds b = boundsAsset.bounds;

        float minX = b.min.x + camWidth / 2;
        float maxX = b.max.x - camWidth / 2;
        float minY = b.min.y + camHeight / 2;
        float maxY = b.max.y - camHeight / 2;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}
