using System;
using UnityEngine;
using UnityEngine.EventSystems;
using ARMedicalAnatomy.Data;

namespace ARMedicalAnatomy.Viewer3D
{
    public class Anatomy3DViewerController : MonoBehaviour
    {
        [Header("Stage & Camera")]
        public Camera viewerCamera;
        public Transform modelAnchor;

        [Header("Interaction Limits")]
        public float rotationSpeed = 0.35f;
        public float panSpeed = 0.003f;
        public float zoomSpeedMouse = 1.6f;
        public float zoomSpeedPinch = 0.008f;
        public float minDistance = 0.8f;
        public float maxDistance = 4.2f;
        public float autoRotateSpeed = 18f;

        public event Action<OrganType> OnEmbeddedOrganSelected;

        private GameObject _currentModel;
        private OrganType _currentOrganType;
        private OrganSelectable _highlightedPart;

        private float _yaw = 18f;
        private float _pitch = 10f;
        private float _distance = 2.2f;
        private Vector3 _panOffset = Vector3.zero;
        private bool _autoRotate = true;
        private bool _shellVisible = true;
        private bool _interactionEnabled = true;

        private Vector2 _pointerDownPos;
        private Vector2 _lastPointerPos;
        private bool _isDragging;
        private bool _movedBeyondTapThreshold;

        public bool AutoRotate => _autoRotate;
        public bool ShellVisible => _shellVisible;
        public OrganType CurrentOrganType => _currentOrganType;

        private void Awake()
        {
            if (modelAnchor == null)
            {
                GameObject anchor = new GameObject("AnatomyModelAnchor");
                anchor.transform.SetParent(transform, false);
                modelAnchor = anchor.transform;
            }
        }

        public void SetInteractionEnabled(bool enabled)
        {
            _interactionEnabled = enabled;
            if (modelAnchor != null)
            {
                modelAnchor.gameObject.SetActive(enabled);
            }
        }

        public void DisplayOrgan(OrganType organType)
        {
            _currentOrganType = organType;
            _highlightedPart = null;

            if (_currentModel != null)
            {
                Destroy(_currentModel);
            }

            _currentModel = ProceduralAnatomyFactory.CreateOrganModel(organType, modelAnchor);

            // Normalize scale so FullBody / Skeleton fit cleanly alongside individual organs
            if (organType == OrganType.FullBody || organType == OrganType.Skeleton)
            {
                _currentModel.transform.localScale = Vector3.one * 0.88f;
                _distance = 2.45f;
            }
            else
            {
                _currentModel.transform.localScale = Vector3.one * 1.45f;
                _distance = 1.65f;
            }

            _panOffset = Vector3.zero;
            _yaw = 16f;
            _pitch = 8f;
            ApplyShellVisibility();
            UpdateCameraTransform();
        }

        public void ResetView()
        {
            _panOffset = Vector3.zero;
            _yaw = 16f;
            _pitch = 8f;
            _distance = (_currentOrganType == OrganType.FullBody || _currentOrganType == OrganType.Skeleton) ? 2.45f : 1.65f;
            UpdateCameraTransform();
        }

        public void ToggleAutoRotate()
        {
            _autoRotate = !_autoRotate;
        }

        public void SetAutoRotate(bool enabled)
        {
            _autoRotate = enabled;
        }

        public void ToggleBodyShell()
        {
            _shellVisible = !_shellVisible;
            ApplyShellVisibility();
        }

        public void ZoomStep(float delta)
        {
            _distance = Mathf.Clamp(_distance + delta, minDistance, maxDistance);
            UpdateCameraTransform();
        }

        public void MoveModelOffset(Vector3 delta)
        {
            _panOffset += delta;
            _panOffset.x = Mathf.Clamp(_panOffset.x, -0.8f, 0.8f);
            _panOffset.y = Mathf.Clamp(_panOffset.y, -0.8f, 0.8f);
            UpdateCameraTransform();
        }

        public void RotateStep(float deltaYaw, float deltaPitch)
        {
            _yaw += deltaYaw;
            _pitch = Mathf.Clamp(_pitch + deltaPitch, -65f, 65f);
            UpdateCameraTransform();
        }

        private void ApplyShellVisibility()
        {
            if (_currentModel == null)
            {
                return;
            }

            Transform shell = _currentModel.transform.Find("BodyOuterShell");
            if (shell != null)
            {
                shell.gameObject.SetActive(_shellVisible);
            }
        }

        private void Update()
        {
            if (!_interactionEnabled || viewerCamera == null)
            {
                return;
            }

            if (_autoRotate && Input.touchCount == 0 && !Input.GetMouseButton(0) && !Input.GetMouseButton(1))
            {
                _yaw += autoRotateSpeed * Time.deltaTime;
            }

            HandleTouchInput();
            HandleMouseInput();
            UpdateCameraTransform();
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 0)
            {
                return;
            }

            if (Input.touchCount == 1)
            {
                Touch t = Input.GetTouch(0);
                if (IsPointerOverUI(t.fingerId))
                {
                    return;
                }

                if (t.phase == TouchPhase.Began)
                {
                    _pointerDownPos = t.position;
                    _movedBeyondTapThreshold = false;
                }
                else if (t.phase == TouchPhase.Moved)
                {
                    if ((t.position - _pointerDownPos).magnitude > 14f)
                    {
                        _movedBeyondTapThreshold = true;
                    }
                    _yaw += t.deltaPosition.x * rotationSpeed;
                    _pitch = Mathf.Clamp(_pitch - t.deltaPosition.y * rotationSpeed, -65f, 65f);
                }
                else if (t.phase == TouchPhase.Ended && !_movedBeyondTapThreshold)
                {
                    TrySelectOrganAtScreenPos(t.position);
                }
            }
            else if (Input.touchCount == 2)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);

                Vector2 prevPos0 = t0.position - t0.deltaPosition;
                Vector2 prevPos1 = t1.position - t1.deltaPosition;

                float prevDist = (prevPos0 - prevPos1).magnitude;
                float currDist = (t0.position - t1.position).magnitude;
                float deltaDist = currDist - prevDist;

                _distance = Mathf.Clamp(_distance - deltaDist * zoomSpeedPinch, minDistance, maxDistance);

                // Two-finger pan
                Vector2 avgDelta = (t0.deltaPosition + t1.deltaPosition) * 0.5f;
                Vector3 right = viewerCamera.transform.right;
                Vector3 up = viewerCamera.transform.up;
                _panOffset -= (right * avgDelta.x + up * avgDelta.y) * panSpeed;
                _panOffset.x = Mathf.Clamp(_panOffset.x, -0.8f, 0.8f);
                _panOffset.y = Mathf.Clamp(_panOffset.y, -0.8f, 0.8f);
            }
        }

        private void HandleMouseInput()
        {
            if (Input.touchCount > 0)
            {
                return;
            }

            // Mouse wheel zoom
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f && !IsPointerOverUI(-1))
            {
                _distance = Mathf.Clamp(_distance - scroll * zoomSpeedMouse * 0.15f, minDistance, maxDistance);
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (!IsPointerOverUI(-1))
                {
                    _isDragging = true;
                    _pointerDownPos = Input.mousePosition;
                    _lastPointerPos = Input.mousePosition;
                    _movedBeyondTapThreshold = false;
                }
            }
            else if (Input.GetMouseButton(0) && _isDragging)
            {
                Vector2 curr = Input.mousePosition;
                Vector2 delta = curr - _lastPointerPos;
                _lastPointerPos = curr;

                if ((curr - _pointerDownPos).magnitude > 8f)
                {
                    _movedBeyondTapThreshold = true;
                }

                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    Vector3 right = viewerCamera.transform.right;
                    Vector3 up = viewerCamera.transform.up;
                    _panOffset -= (right * delta.x + up * delta.y) * panSpeed;
                }
                else
                {
                    _yaw += delta.x * rotationSpeed * 1.15f;
                    _pitch = Mathf.Clamp(_pitch - delta.y * rotationSpeed * 1.15f, -65f, 65f);
                }
            }
            else if (Input.GetMouseButtonUp(0) && _isDragging)
            {
                _isDragging = false;
                if (!_movedBeyondTapThreshold)
                {
                    TrySelectOrganAtScreenPos(Input.mousePosition);
                }
            }

            // Right mouse button drag for pan/move
            if (Input.GetMouseButtonDown(1) && !IsPointerOverUI(-1))
            {
                _lastPointerPos = Input.mousePosition;
            }
            else if (Input.GetMouseButton(1) && !IsPointerOverUI(-1))
            {
                Vector2 curr = Input.mousePosition;
                Vector2 delta = curr - _lastPointerPos;
                _lastPointerPos = curr;

                Vector3 right = viewerCamera.transform.right;
                Vector3 up = viewerCamera.transform.up;
                _panOffset -= (right * delta.x + up * delta.y) * panSpeed;
                _panOffset.x = Mathf.Clamp(_panOffset.x, -0.8f, 0.8f);
                _panOffset.y = Mathf.Clamp(_panOffset.y, -0.8f, 0.8f);
            }
        }

        private void TrySelectOrganAtScreenPos(Vector2 screenPos)
        {
            if (viewerCamera == null)
            {
                return;
            }

            Ray ray = viewerCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 20f))
            {
                OrganSelectable selectable = hit.collider.GetComponentInParent<OrganSelectable>();
                if (selectable != null)
                {
                    if (_highlightedPart != null && _highlightedPart != selectable)
                    {
                        _highlightedPart.SetHighlighted(false);
                    }
                    _highlightedPart = selectable;
                    _highlightedPart.SetHighlighted(true);
                    OnEmbeddedOrganSelected?.Invoke(selectable.organType);
                }
            }
        }

        private void UpdateCameraTransform()
        {
            if (viewerCamera == null || modelAnchor == null)
            {
                return;
            }

            Vector3 target = modelAnchor.position + _panOffset;
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 camPos = target - (rot * Vector3.forward * _distance);

            viewerCamera.transform.position = camPos;
            viewerCamera.transform.LookAt(target);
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
