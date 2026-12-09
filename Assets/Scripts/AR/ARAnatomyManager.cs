using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ARMedicalAnatomy.Data;
using ARMedicalAnatomy.Viewer3D;

namespace ARMedicalAnatomy.AR
{
    public class ARAnatomyManager : MonoBehaviour
    {
        [Header("AR Foundation References")]
        public ARRaycastManager raycastManager;
        public ARPlaneManager planeManager;
        public Camera arCamera;

        [Header("Placement Visuals")]
        public GameObject placementReticle;

        [Header("Manipulation Limits")]
        public float minScale = 0.25f;
        public float maxScale = 2.8f;

        public event Action<string> OnARStatusChanged;
        public event Action<bool> OnModelPlacedChanged;

        private readonly List<ARRaycastHit> _raycastHits = new List<ARRaycastHit>();
        private GameObject _placedRoot;
        private GameObject _currentOrganObject;
        private OrganType _selectedOrgan = OrganType.Heart;
        private bool _isPlaced;
        private bool _planesVisible = true;
        private float _currentScale = 0.65f;
        private float _verticalOffset;
        private Vector3 _basePlacementPos;

        public bool IsPlaced => _isPlaced;
        public OrganType SelectedOrgan => _selectedOrgan;

        private void Awake()
        {
            // Read organ chosen in MainApp before scene switch
            if (PlayerPrefs.HasKey("SelectedAROrgan"))
            {
                int raw = PlayerPrefs.GetInt("SelectedAROrgan", (int)OrganType.Heart);
                _selectedOrgan = (OrganType)raw;
            }
        }

        private void Start()
        {
            if (placementReticle == null)
            {
                placementReticle = BuildDefaultReticle();
            }

            if (arCamera == null)
            {
                arCamera = Camera.main;
            }

            UpdateStatus("Move your phone slowly to scan a flat surface, then tap to place the 3D organ.");
        }

        private void Update()
        {
            if (raycastManager == null)
            {
                HandleEditorSimulationPlacement();
                return;
            }

            UpdatePlacementReticle();
            HandleARTouchInput();
        }

        public void SelectOrgan(OrganType organType)
        {
            _selectedOrgan = organType;
            PlayerPrefs.SetInt("SelectedAROrgan", (int)organType);

            if (_isPlaced)
            {
                SpawnOrReplaceOrganModel();
            }
        }

        public void ResetPlacement()
        {
            _isPlaced = false;
            _verticalOffset = 0f;
            if (_placedRoot != null)
            {
                Destroy(_placedRoot);
                _placedRoot = null;
                _currentOrganObject = null;
            }

            SetPlaneVisualization(true);
            OnModelPlacedChanged?.Invoke(false);
            UpdateStatus("Placement cleared. Point camera at a surface and tap to place.");
        }

        public void TogglePlaneDetection()
        {
            _planesVisible = !_planesVisible;
            SetPlaneVisualization(_planesVisible);
        }

        public void AdjustScale(float newScale)
        {
            _currentScale = Mathf.Clamp(newScale, minScale, maxScale);
            if (_placedRoot != null)
            {
                _placedRoot.transform.localScale = Vector3.one * _currentScale;
            }
        }

        public void RotateModel(float yawDelta)
        {
            if (_placedRoot != null)
            {
                _placedRoot.transform.Rotate(Vector3.up, yawDelta, Space.World);
            }
        }

        public void SetVerticalElevation(float offset)
        {
            _verticalOffset = Mathf.Clamp(offset, -0.3f, 0.8f);
            if (_placedRoot != null)
            {
                _placedRoot.transform.position = _basePlacementPos + Vector3.up * _verticalOffset;
            }
        }

        private void UpdatePlacementReticle()
        {
            if (placementReticle == null)
            {
                return;
            }

            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            if (raycastManager.Raycast(screenCenter, _raycastHits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = _raycastHits[0].pose;
                placementReticle.SetActive(!_isPlaced);
                placementReticle.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                if (!_isPlaced)
                {
                    UpdateStatus("Surface detected! Tap anywhere on screen to place the 3D anatomy model.");
                }
            }
            else
            {
                placementReticle.SetActive(false);
            }
        }

        private void HandleARTouchInput()
        {
            if (Input.touchCount == 0)
            {
                return;
            }

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (IsPointerOverUI(touch.fingerId))
                {
                    return;
                }

                if (touch.phase == TouchPhase.Began && !_isPlaced)
                {
                    if (raycastManager.Raycast(touch.position, _raycastHits, TrackableType.PlaneWithinPolygon))
                    {
                        PlaceModelAtPose(_raycastHits[0].pose);
                    }
                }
                else if (touch.phase == TouchPhase.Moved && _isPlaced && _placedRoot != null)
                {
                    // Single-finger horizontal drag moves along detected AR plane; vertical drags rotate smoothly
                    if (raycastManager.Raycast(touch.position, _raycastHits, TrackableType.PlaneWithinPolygon))
                    {
                        _basePlacementPos = _raycastHits[0].pose.position;
                        _placedRoot.transform.position = _basePlacementPos + Vector3.up * _verticalOffset;
                    }
                    else
                    {
                        _placedRoot.transform.Rotate(Vector3.up, -touch.deltaPosition.x * 0.4f, Space.World);
                    }
                }
            }
            else if (Input.touchCount == 2 && _isPlaced && _placedRoot != null)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);

                Vector2 prev0 = t0.position - t0.deltaPosition;
                Vector2 prev1 = t1.position - t1.deltaPosition;

                float prevDist = (prev0 - prev1).magnitude;
                float currDist = (t0.position - t1.position).magnitude;
                float scaleFactor = currDist / Mathf.Max(prevDist, 1f);
                AdjustScale(_currentScale * scaleFactor);

                // Two-finger twist rotation
                float prevAngle = Mathf.Atan2(prev1.y - prev0.y, prev1.x - prev0.x) * Mathf.Rad2Deg;
                float currAngle = Mathf.Atan2(t1.y - t0.y, t1.x - t0.x) * Mathf.Rad2Deg;
                float deltaAngle = Mathf.DeltaAngle(prevAngle, currAngle);
                RotateModel(-deltaAngle);
            }
        }

        private void HandleEditorSimulationPlacement()
        {
            // Allows testing AR placement directly in Unity Editor without a physical ARCore phone
            if (Input.GetMouseButtonDown(0) && !IsPointerOverUI(-1))
            {
                if (!_isPlaced && arCamera != null)
                {
                    Ray ray = arCamera.ScreenPointToRay(Input.mousePosition);
                    Plane ground = new Plane(Vector3.up, Vector3.zero);
                    if (ground.Raycast(ray, out float enter))
                    {
                        Vector3 hitPoint = ray.GetPoint(enter);
                        Pose simulatedPose = new Pose(hitPoint, Quaternion.identity);
                        PlaceModelAtPose(simulatedPose);
                    }
                }
            }
            else if (Input.GetMouseButton(0) && _isPlaced && _placedRoot != null && !IsPointerOverUI(-1))
            {
                float dx = Input.GetAxis("Mouse X");
                RotateModel(-dx * 4.5f);
            }
        }

        private void PlaceModelAtPose(Pose pose)
        {
            _basePlacementPos = pose.position;
            if (_placedRoot == null)
            {
                _placedRoot = new GameObject("PlacedARAnatomyRoot");
            }

            _placedRoot.transform.position = _basePlacementPos + Vector3.up * _verticalOffset;
            if (arCamera != null)
            {
                Vector3 lookDir = arCamera.transform.position - _placedRoot.transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.001f)
                {
                    _placedRoot.transform.rotation = Quaternion.LookRotation(lookDir);
                }
            }

            _currentScale = (_selectedOrgan == OrganType.FullBody || _selectedOrgan == OrganType.Skeleton) ? 0.55f : 0.75f;
            _placedRoot.transform.localScale = Vector3.one * _currentScale;

            SpawnOrReplaceOrganModel();
            _isPlaced = true;
            if (placementReticle != null)
            {
                placementReticle.SetActive(false);
            }

            OnModelPlacedChanged?.Invoke(true);
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(_selectedOrgan);
            UpdateStatus($"{info.organName} placed! Drag to move/rotate, pinch to resize.");
        }

        private void SpawnOrReplaceOrganModel()
        {
            if (_placedRoot == null)
            {
                return;
            }

            if (_currentOrganObject != null)
            {
                Destroy(_currentOrganObject);
            }

            _currentOrganObject = ProceduralAnatomyFactory.CreateOrganModel(_selectedOrgan, _placedRoot.transform);
            if (_selectedOrgan == OrganType.FullBody || _selectedOrgan == OrganType.Skeleton)
            {
                _currentOrganObject.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            }
            else
            {
                _currentOrganObject.transform.localPosition = new Vector3(0f, 0.30f, 0f);
            }
        }

        private void SetPlaneVisualization(bool visible)
        {
            if (planeManager == null)
            {
                return;
            }

            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(visible);
            }
        }

        private void UpdateStatus(string msg)
        {
            OnARStatusChanged?.Invoke(msg);
        }

        private GameObject BuildDefaultReticle()
        {
            GameObject reticle = new GameObject("ARPlacementReticle");
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.transform.SetParent(reticle.transform, false);
            ring.transform.localScale = new Vector3(0.28f, 0.003f, 0.28f);
            Destroy(ring.GetComponent<Collider>());

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = new Color(0f, 0.85f, 1f, 0.75f);
            ring.GetComponent<Renderer>().sharedMaterial = mat;

            reticle.SetActive(false);
            return reticle;
        }

        private static bool IsPointerOverUI(int fingerId)
        {
            if (EventSystem.current == null)
            {
                return false;
            }
            return fingerId >= 0
                ? EventSystem.current.IsPointerOverGameObject(fingerId)
                : EventSystem.current.IsPointerOverGameObject();
        }
    }
}
