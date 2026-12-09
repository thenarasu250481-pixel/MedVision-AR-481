using System;
using UnityEngine;

namespace ARMedicalAnatomy.Data
{
    public enum OrganType
    {
        FullBody,
        Heart,
        Brain,
        Lungs,
        Liver,
        Kidneys,
        Stomach,
        Skeleton
    }

    public enum BodySystem
    {
        CompleteBody,
        Cardiovascular,
        Nervous,
        Respiratory,
        Digestive,
        Renal,
        Skeletal
    }

    [CreateAssetMenu(fileName = "OrganData", menuName = "AR Anatomy/Organ Data", order = 1)]
    public class OrganData : ScriptableObject
    {
        [Header("Identity")]
        public OrganType organType;
        public string organName;
        public string latinName;
        public BodySystem bodySystem;
        public string shortTagline;

        [Header("Visuals")]
        public Color primaryColor = new Color(0.85f, 0.25f, 0.35f);
        public Color secondaryColor = new Color(0.25f, 0.75f, 0.95f);
        public GameObject customModelPrefab; // Optional Blender FBX prefab
        public Vector3 bodyLocalPosition;
        public Vector3 bodyLocalScale = Vector3.one;

        [Header("Medical Details")]
        [TextArea(3, 6)]
        public string functionSummary;

        [TextArea(3, 6)]
        public string structureDetails;

        [TextArea(4, 8)]
        public string description;

        public string[] keyFacts;

        [Header("Voice Explanation")]
        [TextArea(4, 10)]
        public string voiceExplanationScript;
        public AudioClip preRecordedVoiceClip;
    }

    [Serializable]
    public class OrganRuntimeInfo
    {
        public OrganType organType;
        public string organName;
        public string latinName;
        public BodySystem bodySystem;
        public string shortTagline;
        public Color primaryColor;
        public Color secondaryColor;
        public Vector3 bodyLocalPosition;
        public Vector3 bodyLocalScale;
        public string functionSummary;
        public string structureDetails;
        public string description;
        public string[] keyFacts;
        public string voiceExplanationScript;
        public GameObject customModelPrefab;
        public AudioClip preRecordedVoiceClip;

        public static OrganRuntimeInfo FromScriptableObject(OrganData data)
        {
            return new OrganRuntimeInfo
            {
                organType = data.organType,
                organName = data.organName,
                latinName = data.latinName,
                bodySystem = data.bodySystem,
                shortTagline = data.shortTagline,
                primaryColor = data.primaryColor,
                secondaryColor = data.secondaryColor,
                bodyLocalPosition = data.bodyLocalPosition,
                bodyLocalScale = data.bodyLocalScale,
                functionSummary = data.functionSummary,
                structureDetails = data.structureDetails,
                description = data.description,
                keyFacts = data.keyFacts ?? Array.Empty<string>(),
                voiceExplanationScript = data.voiceExplanationScript,
                customModelPrefab = data.customModelPrefab,
                preRecordedVoiceClip = data.preRecordedVoiceClip
            };
        }
    }
}
