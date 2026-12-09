using UnityEngine;
using ARMedicalAnatomy.Data;

namespace ARMedicalAnatomy.Viewer3D
{
    public class OrganSelectable : MonoBehaviour
    {
        public OrganType organType;
        public string partLabel;

        private Renderer[] _renderers;
        private Color[] _originalColors;
        private bool _isHighlighted;

        private void Awake()
        {
            CacheRenderers();
        }

        public void CacheRenderers()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
            _originalColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null && _renderers[i].material != null)
                {
                    _originalColors[i] = _renderers[i].material.color;
                }
            }
        }

        public void SetHighlighted(bool highlighted)
        {
            if (_isHighlighted == highlighted)
            {
                return;
            }
            _isHighlighted = highlighted;

            if (_renderers == null || _renderers.Length == 0)
            {
                CacheRenderers();
            }

            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] == null || _renderers[i].material == null)
                {
                    continue;
                }

                Material mat = _renderers[i].material;
                if (highlighted)
                {
                    mat.color = Color.Lerp(_originalColors[i], new Color(0.2f, 0.95f, 1f, _originalColors[i].a), 0.42f);
                    if (mat.HasProperty("_EmissionColor"))
                    {
                        mat.EnableKeyword("_EMISSION");
                        mat.SetColor("_EmissionColor", new Color(0f, 0.45f, 0.65f));
                    }
                }
                else
                {
                    mat.color = _originalColors[i];
                    if (mat.HasProperty("_EmissionColor"))
                    {
                        mat.SetColor("_EmissionColor", Color.black);
                    }
                }
            }
        }
    }

    public class OrganMotionAnimator : MonoBehaviour
    {
        public enum MotionType
        {
            None,
            Heartbeat,
            Breathing,
            GentleFloat
        }

        public MotionType motionType = MotionType.None;
        private Vector3 _baseScale;
        private Vector3 _baseLocalPos;

        private void Start()
        {
            _baseScale = transform.localScale;
            _baseLocalPos = transform.localPosition;
        }

        private void Update()
        {
            switch (motionType)
            {
                case MotionType.Heartbeat:
                {
                    // Realistic double-peak lub-dub cardiac pulse at ~72 BPM
                    float t = (Time.time * 1.2f) % 1f;
                    float pulse = Mathf.Exp(-Mathf.Pow((t - 0.15f) * 14f, 2f)) * 0.06f
                                + Mathf.Exp(-Mathf.Pow((t - 0.34f) * 16f, 2f)) * 0.035f;
                    transform.localScale = _baseScale * (1f + pulse);
                    break;
                }
                case MotionType.Breathing:
                {
                    float breath = (Mathf.Sin(Time.time * 1.8f) * 0.5f + 0.5f) * 0.045f;
                    transform.localScale = new Vector3(
                        _baseScale.x * (1f + breath),
                        _baseScale.y * (1f + breath * 0.6f),
                        _baseScale.z * (1f + breath)
                    );
                    break;
                }
                case MotionType.GentleFloat:
                {
                    float offset = Mathf.Sin(Time.time * 1.4f) * 0.01f;
                    transform.localPosition = _baseLocalPos + new Vector3(0f, offset, 0f);
                    break;
                }
            }
        }
    }
}
