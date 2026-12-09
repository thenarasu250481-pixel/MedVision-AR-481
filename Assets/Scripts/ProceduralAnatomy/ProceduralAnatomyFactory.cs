using System.Collections.Generic;
using UnityEngine;
using ARMedicalAnatomy.Data;

namespace ARMedicalAnatomy.Viewer3D
{
    public static class ProceduralAnatomyFactory
    {
        private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

        public static GameObject CreateOrganModel(OrganType organType, Transform parent = null)
        {
            OrganRuntimeInfo info = AnatomyCatalog.GetOrgan(organType);

            // Prefer user-imported Blender FBX prefab if assigned in OrganData or Resources/Models/<OrganType>
            if (info.customModelPrefab != null)
            {
                GameObject instance = Object.Instantiate(info.customModelPrefab, parent);
                instance.name = $"{organType}_BlenderModel";
                EnsureSelectableCollider(instance, organType, info.organName);
                return instance;
            }

            GameObject resourcePrefab = Resources.Load<GameObject>($"Models/{organType}");
            if (resourcePrefab != null)
            {
                GameObject instance = Object.Instantiate(resourcePrefab, parent);
                instance.name = $"{organType}_Model";
                EnsureSelectableCollider(instance, organType, info.organName);
                return instance;
            }

            GameObject root = new GameObject($"{organType}_Procedural");
            if (parent != null)
            {
                root.transform.SetParent(parent, false);
            }

            switch (organType)
            {
                case OrganType.FullBody:
                    BuildFullHumanBody(root);
                    break;
                case OrganType.Heart:
                    BuildHeart(root);
                    break;
                case OrganType.Brain:
                    BuildBrain(root);
                    break;
                case OrganType.Lungs:
                    BuildLungs(root);
                    break;
                case OrganType.Liver:
                    BuildLiver(root);
                    break;
                case OrganType.Kidneys:
                    BuildKidneys(root);
                    break;
                case OrganType.Stomach:
                    BuildStomach(root);
                    break;
                case OrganType.Skeleton:
                    BuildSkeleton(root);
                    break;
            }

            return root;
        }

        private static void EnsureSelectableCollider(GameObject obj, OrganType type, string label)
        {
            if (obj.GetComponentInChildren<Collider>() == null)
            {
                BoxCollider col = obj.AddComponent<BoxCollider>();
                col.size = Vector3.one * 0.6f;
            }

            OrganSelectable sel = obj.GetComponent<OrganSelectable>();
            if (sel == null)
            {
                sel = obj.AddComponent<OrganSelectable>();
            }
            sel.organType = type;
            sel.partLabel = label;
        }

        private static Material GetLitMaterial(Color color, float smoothness = 0.55f, float metallic = 0.05f, bool transparent = false)
        {
            string key = $"{color.r:F2}_{color.g:F2}_{color.b:F2}_{color.a:F2}_{smoothness:F2}_{transparent}";
            if (MaterialCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", smoothness);
            }
            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", smoothness);
            }
            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", metallic);
            }

            if (transparent)
            {
                if (mat.HasProperty("_Surface"))
                {
                    mat.SetFloat("_Surface", 1f);
                }
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }

            MaterialCache[key] = mat;
            return mat;
        }

        private static GameObject AddPart(
            Transform parent,
            string name,
            PrimitiveType primitive,
            Vector3 localPos,
            Vector3 localRotEuler,
            Vector3 localScale,
            Material material,
            bool keepCollider = false)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localRotation = Quaternion.Euler(localRotEuler);
            part.transform.localScale = localScale;

            Renderer r = part.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = material;
            }

            if (!keepCollider)
            {
                Collider col = part.GetComponent<Collider>();
                if (col != null)
                {
                    Object.Destroy(col);
                }
            }

            return part;
        }

        private static void AddSelectionProxy(GameObject target, OrganType type, string label, Vector3 colliderCenter, Vector3 colliderSize)
        {
            BoxCollider col = target.AddComponent<BoxCollider>();
            col.center = colliderCenter;
            col.size = colliderSize;

            OrganSelectable selectable = target.AddComponent<OrganSelectable>();
            selectable.organType = type;
            selectable.partLabel = label;
        }

        private static void BuildFullHumanBody(GameObject root)
        {
            // Outer semi-transparent anatomical shell
            GameObject shellGroup = new GameObject("BodyOuterShell");
            shellGroup.transform.SetParent(root.transform, false);

            Material shellMat = GetLitMaterial(new Color(0.24f, 0.78f, 0.98f, 0.18f), 0.75f, 0.1f, true);

            // Head & Neck
            AddPart(shellGroup.transform, "HeadShell", PrimitiveType.Sphere, new Vector3(0f, 0.77f, 0f), Vector3.zero, new Vector3(0.23f, 0.28f, 0.25f), shellMat);
            AddPart(shellGroup.transform, "NeckShell", PrimitiveType.Cylinder, new Vector3(0f, 0.61f, 0f), Vector3.zero, new Vector3(0.11f, 0.08f, 0.11f), shellMat);

            // Torso & Pelvis
            AddPart(shellGroup.transform, "ChestShell", PrimitiveType.Capsule, new Vector3(0f, 0.34f, 0f), Vector3.zero, new Vector3(0.42f, 0.24f, 0.26f), shellMat);
            AddPart(shellGroup.transform, "AbdomenShell", PrimitiveType.Capsule, new Vector3(0f, 0.09f, 0f), Vector3.zero, new Vector3(0.36f, 0.19f, 0.23f), shellMat);
            AddPart(shellGroup.transform, "PelvisShell", PrimitiveType.Sphere, new Vector3(0f, -0.09f, 0f), Vector3.zero, new Vector3(0.37f, 0.18f, 0.24f), shellMat);

            // Arms
            AddPart(shellGroup.transform, "LeftUpperArmShell", PrimitiveType.Capsule, new Vector3(-0.29f, 0.36f, 0f), new Vector3(0f, 0f, -12f), new Vector3(0.10f, 0.17f, 0.10f), shellMat);
            AddPart(shellGroup.transform, "LeftForearmShell", PrimitiveType.Capsule, new Vector3(-0.34f, 0.09f, 0.03f), new Vector3(8f, 0f, -8f), new Vector3(0.085f, 0.16f, 0.085f), shellMat);
            AddPart(shellGroup.transform, "RightUpperArmShell", PrimitiveType.Capsule, new Vector3(0.29f, 0.36f, 0f), new Vector3(0f, 0f, 12f), new Vector3(0.10f, 0.17f, 0.10f), shellMat);
            AddPart(shellGroup.transform, "RightForearmShell", PrimitiveType.Capsule, new Vector3(0.34f, 0.09f, 0.03f), new Vector3(8f, 0f, 8f), new Vector3(0.085f, 0.16f, 0.085f), shellMat);

            // Legs
            AddPart(shellGroup.transform, "LeftThighShell", PrimitiveType.Capsule, new Vector3(-0.11f, -0.34f, 0f), Vector3.zero, new Vector3(0.15f, 0.22f, 0.15f), shellMat);
            AddPart(shellGroup.transform, "LeftShinShell", PrimitiveType.Capsule, new Vector3(-0.11f, -0.68f, 0f), Vector3.zero, new Vector3(0.11f, 0.20f, 0.11f), shellMat);
            AddPart(shellGroup.transform, "RightThighShell", PrimitiveType.Capsule, new Vector3(0.11f, -0.34f, 0f), Vector3.zero, new Vector3(0.15f, 0.22f, 0.15f), shellMat);
            AddPart(shellGroup.transform, "RightShinShell", PrimitiveType.Capsule, new Vector3(0.11f, -0.68f, 0f), Vector3.zero, new Vector3(0.11f, 0.20f, 0.11f), shellMat);

            // Embedded Skeleton
            GameObject skel = new GameObject("Embedded_Skeleton");
            skel.transform.SetParent(root.transform, false);
            BuildSkeleton(skel, compactForFullBody: true);
            AddSelectionProxy(skel, OrganType.Skeleton, "Human Skeleton", new Vector3(0f, -0.2f, -0.04f), new Vector3(0.28f, 1.3f, 0.16f));

            // Embedded Brain
            GameObject brain = new GameObject("Embedded_Brain");
            brain.transform.SetParent(root.transform, false);
            brain.transform.localPosition = new Vector3(0f, 0.79f, 0.01f);
            brain.transform.localScale = Vector3.one * 0.20f;
            BuildBrain(brain);
            AddSelectionProxy(brain, OrganType.Brain, "Brain", Vector3.zero, Vector3.one * 0.85f);

            // Embedded Lungs
            GameObject lungs = new GameObject("Embedded_Lungs");
            lungs.transform.SetParent(root.transform, false);
            lungs.transform.localPosition = new Vector3(0f, 0.36f, 0.01f);
            lungs.transform.localScale = Vector3.one * 0.30f;
            BuildLungs(lungs);
            AddSelectionProxy(lungs, OrganType.Lungs, "Lungs", Vector3.zero, new Vector3(1.1f, 0.9f, 0.65f));

            // Embedded Heart
            GameObject heart = new GameObject("Embedded_Heart");
            heart.transform.SetParent(root.transform, false);
            heart.transform.localPosition = new Vector3(0.035f, 0.34f, 0.055f);
            heart.transform.localScale = Vector3.one * 0.16f;
            BuildHeart(heart);
            AddSelectionProxy(heart, OrganType.Heart, "Heart", Vector3.zero, Vector3.one * 0.9f);

            // Embedded Liver
            GameObject liver = new GameObject("Embedded_Liver");
            liver.transform.SetParent(root.transform, false);
            liver.transform.localPosition = new Vector3(-0.065f, 0.17f, 0.045f);
            liver.transform.localScale = Vector3.one * 0.20f;
            BuildLiver(liver);
            AddSelectionProxy(liver, OrganType.Liver, "Liver", Vector3.zero, new Vector3(1.0f, 0.65f, 0.7f));

            // Embedded Stomach
            GameObject stomach = new GameObject("Embedded_Stomach");
            stomach.transform.SetParent(root.transform, false);
            stomach.transform.localPosition = new Vector3(0.065f, 0.15f, 0.055f);
            stomach.transform.localScale = Vector3.one * 0.18f;
            BuildStomach(stomach);
            AddSelectionProxy(stomach, OrganType.Stomach, "Stomach", Vector3.zero, new Vector3(0.85f, 0.85f, 0.65f));

            // Embedded Kidneys
            GameObject kidneys = new GameObject("Embedded_Kidneys");
            kidneys.transform.SetParent(root.transform, false);
            kidneys.transform.localPosition = new Vector3(0f, 0.08f, -0.05f);
            kidneys.transform.localScale = Vector3.one * 0.19f;
            BuildKidneys(kidneys);
            AddSelectionProxy(kidneys, OrganType.Kidneys, "Kidneys", Vector3.zero, new Vector3(1.2f, 0.65f, 0.55f));
        }

        private static void BuildHeart(GameObject root)
        {
            Material muscleMat = GetLitMaterial(new Color(0.84f, 0.18f, 0.26f), 0.65f);
            Material atriumMat = GetLitMaterial(new Color(0.70f, 0.14f, 0.22f), 0.6f);
            Material arteryMat = GetLitMaterial(new Color(0.92f, 0.24f, 0.28f), 0.55f);
            Material veinMat = GetLitMaterial(new Color(0.24f, 0.45f, 0.85f), 0.55f);

            // Ventricular cone (tilted toward left apex)
            AddPart(root.transform, "LeftVentricle", PrimitiveType.Sphere, new Vector3(0.06f, -0.05f, 0.02f), new Vector3(0f, 0f, -18f), new Vector3(0.38f, 0.52f, 0.34f), muscleMat);
            AddPart(root.transform, "RightVentricle", PrimitiveType.Sphere, new Vector3(-0.08f, -0.03f, 0.05f), new Vector3(0f, 0f, -10f), new Vector3(0.32f, 0.44f, 0.30f), muscleMat);
            AddPart(root.transform, "ApexTip", PrimitiveType.Sphere, new Vector3(0.13f, -0.22f, 0.03f), new Vector3(0f, 0f, -25f), new Vector3(0.20f, 0.24f, 0.18f), muscleMat);

            // Atria
            AddPart(root.transform, "RightAtrium", PrimitiveType.Sphere, new Vector3(-0.15f, 0.14f, 0.0f), Vector3.zero, new Vector3(0.24f, 0.22f, 0.22f), atriumMat);
            AddPart(root.transform, "LeftAtrium", PrimitiveType.Sphere, new Vector3(0.12f, 0.15f, -0.04f), Vector3.zero, new Vector3(0.23f, 0.21f, 0.22f), atriumMat);

            // Aortic Arch
            AddPart(root.transform, "AscendingAorta", PrimitiveType.Cylinder, new Vector3(0.02f, 0.24f, 0.02f), new Vector3(0f, 0f, -12f), new Vector3(0.11f, 0.14f, 0.11f), arteryMat);
            AddPart(root.transform, "AorticArch", PrimitiveType.Capsule, new Vector3(0.04f, 0.35f, -0.02f), new Vector3(0f, 0f, 75f), new Vector3(0.11f, 0.13f, 0.11f), arteryMat);
            AddPart(root.transform, "Brachiocephalic", PrimitiveType.Cylinder, new Vector3(-0.04f, 0.42f, -0.01f), new Vector3(0f, 0f, 12f), new Vector3(0.045f, 0.08f, 0.045f), arteryMat);
            AddPart(root.transform, "LeftCarotid", PrimitiveType.Cylinder, new Vector3(0.04f, 0.43f, -0.02f), new Vector3(0f, 0f, -5f), new Vector3(0.04f, 0.08f, 0.04f), arteryMat);
            AddPart(root.transform, "LeftSubclavian", PrimitiveType.Cylinder, new Vector3(0.11f, 0.41f, -0.03f), new Vector3(0f, 0f, -18f), new Vector3(0.04f, 0.08f, 0.04f), arteryMat);

            // Superior Vena Cava & Pulmonary Trunk
            AddPart(root.transform, "SuperiorVenaCava", PrimitiveType.Cylinder, new Vector3(-0.16f, 0.28f, -0.02f), new Vector3(0f, 0f, 4f), new Vector3(0.095f, 0.15f, 0.095f), veinMat);
            AddPart(root.transform, "PulmonaryTrunk", PrimitiveType.Cylinder, new Vector3(-0.03f, 0.21f, 0.09f), new Vector3(22f, 0f, 18f), new Vector3(0.095f, 0.12f, 0.095f), veinMat);
            AddPart(root.transform, "LeftPulmonaryArtery", PrimitiveType.Cylinder, new Vector3(0.09f, 0.26f, 0.06f), new Vector3(0f, 0f, 80f), new Vector3(0.065f, 0.10f, 0.065f), veinMat);

            // Coronary Vessels
            AddPart(root.transform, "CoronaryArtery", PrimitiveType.Capsule, new Vector3(0.01f, 0.01f, 0.18f), new Vector3(0f, 0f, -20f), new Vector3(0.03f, 0.16f, 0.03f), arteryMat);

            OrganMotionAnimator anim = root.AddComponent<OrganMotionAnimator>();
            anim.motionType = OrganMotionAnimator.MotionType.Heartbeat;
        }

        private static void BuildBrain(GameObject root)
        {
            Material cortexMat = GetLitMaterial(new Color(0.92f, 0.67f, 0.72f), 0.48f);
            Material sulcusMat = GetLitMaterial(new Color(0.80f, 0.52f, 0.59f), 0.42f);
            Material cerebellumMat = GetLitMaterial(new Color(0.79f, 0.54f, 0.58f), 0.45f);
            Material stemMat = GetLitMaterial(new Color(0.89f, 0.80f, 0.75f), 0.4f);

            // Left & Right Cerebral Hemispheres
            AddPart(root.transform, "LeftHemisphere", PrimitiveType.Sphere, new Vector3(0.14f, 0.10f, 0f), new Vector3(0f, 0f, -4f), new Vector3(0.32f, 0.40f, 0.54f), cortexMat);
            AddPart(root.transform, "RightHemisphere", PrimitiveType.Sphere, new Vector3(-0.14f, 0.10f, 0f), new Vector3(0f, 0f, 4f), new Vector3(0.32f, 0.40f, 0.54f), cortexMat);

            // Frontal, Parietal, Occipital, Temporal lobes & gyri accents
            AddPart(root.transform, "LeftFrontalGyrus", PrimitiveType.Capsule, new Vector3(0.13f, 0.16f, 0.17f), new Vector3(30f, 10f, 0f), new Vector3(0.20f, 0.14f, 0.20f), cortexMat);
            AddPart(root.transform, "RightFrontalGyrus", PrimitiveType.Capsule, new Vector3(-0.13f, 0.16f, 0.17f), new Vector3(30f, -10f, 0f), new Vector3(0.20f, 0.14f, 0.20f), cortexMat);
            AddPart(root.transform, "LeftTemporalLobe", PrimitiveType.Capsule, new Vector3(0.22f, -0.02f, 0.03f), new Vector3(85f, 15f, 0f), new Vector3(0.16f, 0.16f, 0.16f), sulcusMat);
            AddPart(root.transform, "RightTemporalLobe", PrimitiveType.Capsule, new Vector3(-0.22f, -0.02f, 0.03f), new Vector3(85f, -15f, 0f), new Vector3(0.16f, 0.16f, 0.16f), sulcusMat);

            // Longitudinal fissure / corpus callosum bridge
            AddPart(root.transform, "CorpusCallosum", PrimitiveType.Capsule, new Vector3(0f, 0.06f, 0.01f), new Vector3(90f, 0f, 0f), new Vector3(0.12f, 0.18f, 0.12f), sulcusMat);

            // Cerebellum (posterior inferior)
            AddPart(root.transform, "CerebellumLeft", PrimitiveType.Sphere, new Vector3(0.10f, -0.14f, -0.17f), Vector3.zero, new Vector3(0.20f, 0.17f, 0.20f), cerebellumMat);
            AddPart(root.transform, "CerebellumRight", PrimitiveType.Sphere, new Vector3(-0.10f, -0.14f, -0.17f), Vector3.zero, new Vector3(0.20f, 0.17f, 0.20f), cerebellumMat);

            // Pons & Brainstem
            AddPart(root.transform, "Pons", PrimitiveType.Sphere, new Vector3(0f, -0.13f, -0.02f), Vector3.zero, new Vector3(0.14f, 0.12f, 0.14f), stemMat);
            AddPart(root.transform, "MedullaStem", PrimitiveType.Cylinder, new Vector3(0f, -0.26f, -0.05f), new Vector3(-12f, 0f, 0f), new Vector3(0.09f, 0.13f, 0.09f), stemMat);

            OrganMotionAnimator anim = root.AddComponent<OrganMotionAnimator>();
            anim.motionType = OrganMotionAnimator.MotionType.GentleFloat;
        }

        private static void BuildLungs(GameObject root)
        {
            Material lungMat = GetLitMaterial(new Color(0.92f, 0.54f, 0.59f), 0.45f);
            Material lobeSplitMat = GetLitMaterial(new Color(0.84f, 0.43f, 0.49f), 0.42f);
            Material tracheaMat = GetLitMaterial(new Color(0.84f, 0.89f, 0.94f), 0.5f);

            // Trachea & Cartilage rings
            AddPart(root.transform, "Trachea", PrimitiveType.Cylinder, new Vector3(0f, 0.27f, 0f), Vector3.zero, new Vector3(0.075f, 0.18f, 0.075f), tracheaMat);
            for (int i = 0; i < 5; i++)
            {
                AddPart(root.transform, $"TrachealRing_{i}", PrimitiveType.Cylinder, new Vector3(0f, 0.16f + i * 0.055f, 0f), Vector3.zero, new Vector3(0.088f, 0.012f, 0.088f), tracheaMat);
            }

            // Primary Bronchi
            AddPart(root.transform, "RightBronchus", PrimitiveType.Cylinder, new Vector3(-0.09f, 0.09f, 0f), new Vector3(0f, 0f, 52f), new Vector3(0.055f, 0.10f, 0.055f), tracheaMat);
            AddPart(root.transform, "LeftBronchus", PrimitiveType.Cylinder, new Vector3(0.09f, 0.09f, 0f), new Vector3(0f, 0f, -52f), new Vector3(0.055f, 0.10f, 0.055f), tracheaMat);

            // Right Lung (anatomical right = -X in anterior view, 3 lobes)
            AddPart(root.transform, "RightUpperLobe", PrimitiveType.Sphere, new Vector3(-0.22f, 0.10f, 0f), new Vector3(0f, 0f, 10f), new Vector3(0.28f, 0.28f, 0.28f), lungMat);
            AddPart(root.transform, "RightMiddleLobe", PrimitiveType.Sphere, new Vector3(-0.24f, -0.06f, 0.02f), Vector3.zero, new Vector3(0.30f, 0.22f, 0.30f), lobeSplitMat);
            AddPart(root.transform, "RightLowerLobe", PrimitiveType.Sphere, new Vector3(-0.23f, -0.19f, -0.01f), new Vector3(0f, 0f, -5f), new Vector3(0.32f, 0.22f, 0.32f), lungMat);

            // Left Lung (anatomical left = +X in anterior view, 2 lobes + cardiac notch)
            AddPart(root.transform, "LeftUpperLobe", PrimitiveType.Sphere, new Vector3(0.23f, 0.08f, 0f), new Vector3(0f, 0f, -12f), new Vector3(0.27f, 0.30f, 0.28f), lungMat);
            AddPart(root.transform, "LeftLowerLobe", PrimitiveType.Sphere, new Vector3(0.25f, -0.16f, -0.01f), new Vector3(0f, 0f, 5f), new Vector3(0.29f, 0.26f, 0.30f), lobeSplitMat);

            OrganMotionAnimator anim = root.AddComponent<OrganMotionAnimator>();
            anim.motionType = OrganMotionAnimator.MotionType.Breathing;
        }

        private static void BuildLiver(GameObject root)
        {
            Material liverMat = GetLitMaterial(new Color(0.56f, 0.18f, 0.18f), 0.65f);
            Material ligamentMat = GetLitMaterial(new Color(0.86f, 0.78f, 0.74f), 0.45f);
            Material gallbladderMat = GetLitMaterial(new Color(0.18f, 0.58f, 0.28f), 0.72f);

            // Large Right Lobe (-X)
            AddPart(root.transform, "RightLobe", PrimitiveType.Sphere, new Vector3(-0.14f, 0.02f, 0f), new Vector3(0f, 0f, 18f), new Vector3(0.46f, 0.36f, 0.34f), liverMat);
            AddPart(root.transform, "RightInferiorEdge", PrimitiveType.Sphere, new Vector3(-0.22f, -0.11f, 0.03f), new Vector3(0f, 0f, 25f), new Vector3(0.26f, 0.22f, 0.25f), liverMat);

            // Tapered Left Lobe (+X)
            AddPart(root.transform, "LeftLobe", PrimitiveType.Sphere, new Vector3(0.16f, 0.07f, 0.03f), new Vector3(0f, 0f, -22f), new Vector3(0.40f, 0.20f, 0.26f), liverMat);

            // Falciform ligament
            AddPart(root.transform, "FalciformLigament", PrimitiveType.Cube, new Vector3(0.02f, 0.05f, 0.14f), new Vector3(0f, 0f, -8f), new Vector3(0.02f, 0.22f, 0.08f), ligamentMat);

            // Gallbladder tucked inferiorly
            AddPart(root.transform, "Gallbladder", PrimitiveType.Capsule, new Vector3(-0.10f, -0.13f, 0.09f), new Vector3(42f, 0f, 24f), new Vector3(0.09f, 0.11f, 0.09f), gallbladderMat);
            AddPart(root.transform, "BileDuct", PrimitiveType.Cylinder, new Vector3(-0.02f, -0.13f, 0.04f), new Vector3(0f, 0f, -55f), new Vector3(0.025f, 0.09f, 0.025f), gallbladderMat);
        }

        private static void BuildKidneys(GameObject root)
        {
            Material kidneyMat = GetLitMaterial(new Color(0.60f, 0.22f, 0.23f), 0.62f);
            Material adrenalMat = GetLitMaterial(new Color(0.91f, 0.75f, 0.31f), 0.5f);
            Material ureterMat = GetLitMaterial(new Color(0.90f, 0.84f, 0.72f), 0.45f);
            Material aortaMat = GetLitMaterial(new Color(0.86f, 0.21f, 0.26f), 0.55f);
            Material cavaMat = GetLitMaterial(new Color(0.25f, 0.46f, 0.86f), 0.55f);

            // Central Abdominal Aorta & Inferior Vena Cava
            AddPart(root.transform, "AbdominalAorta", PrimitiveType.Cylinder, new Vector3(0.03f, 0f, -0.02f), Vector3.zero, new Vector3(0.06f, 0.34f, 0.06f), aortaMat);
            AddPart(root.transform, "InferiorVenaCava", PrimitiveType.Cylinder, new Vector3(-0.04f, 0f, 0.01f), Vector3.zero, new Vector3(0.065f, 0.34f, 0.065f), cavaMat);

            // Build both kidneys (right slightly lower)
            BuildSingleKidney(root.transform, "RightKidney", new Vector3(-0.24f, -0.03f, 0f), 1f, kidneyMat, adrenalMat, ureterMat, aortaMat, cavaMat);
            BuildSingleKidney(root.transform, "LeftKidney", new Vector3(0.24f, 0.03f, 0f), -1f, kidneyMat, adrenalMat, ureterMat, aortaMat, cavaMat);
        }

        private static void BuildSingleKidney(
            Transform parent,
            string prefix,
            Vector3 pos,
            float sideSign,
            Material kidneyMat,
            Material adrenalMat,
            Material ureterMat,
            Material arteryMat,
            Material veinMat)
        {
            GameObject k = new GameObject(prefix);
            k.transform.SetParent(parent, false);
            k.transform.localPosition = pos;

            // Bean-shaped profile composed of upper/lower poles and convex lateral curve
            AddPart(k.transform, "UpperPole", PrimitiveType.Sphere, new Vector3(-0.02f * sideSign, 0.11f, 0f), new Vector3(0f, 0f, -15f * sideSign), new Vector3(0.20f, 0.22f, 0.15f), kidneyMat);
            AddPart(k.transform, "LateralBody", PrimitiveType.Sphere, new Vector3(-0.04f * sideSign, 0f, 0f), Vector3.zero, new Vector3(0.19f, 0.28f, 0.15f), kidneyMat);
            AddPart(k.transform, "LowerPole", PrimitiveType.Sphere, new Vector3(-0.02f * sideSign, -0.11f, 0f), new Vector3(0f, 0f, 15f * sideSign), new Vector3(0.20f, 0.22f, 0.15f), kidneyMat);

            // Adrenal gland cap
            AddPart(k.transform, "AdrenalGland", PrimitiveType.Sphere, new Vector3(0.01f * sideSign, 0.23f, 0f), Vector3.zero, new Vector3(0.12f, 0.08f, 0.09f), adrenalMat);

            // Renal vessels to central trunk
            AddPart(k.transform, "RenalArtery", PrimitiveType.Cylinder, new Vector3(0.11f * sideSign, 0.02f, -0.01f), new Vector3(0f, 0f, 90f), new Vector3(0.03f, 0.10f, 0.03f), arteryMat);
            AddPart(k.transform, "RenalVein", PrimitiveType.Cylinder, new Vector3(0.11f * sideSign, -0.02f, 0.02f), new Vector3(0f, 0f, 90f), new Vector3(0.035f, 0.10f, 0.035f), veinMat);

            // Descending Ureter
            AddPart(k.transform, "Ureter", PrimitiveType.Cylinder, new Vector3(0.09f * sideSign, -0.19f, 0f), new Vector3(0f, 0f, 12f * sideSign), new Vector3(0.024f, 0.18f, 0.024f), ureterMat);
        }

        private static void BuildStomach(GameObject root)
        {
            Material stomachMat = GetLitMaterial(new Color(0.86f, 0.45f, 0.42f), 0.58f);
            Material mucosaMat = GetLitMaterial(new Color(0.75f, 0.34f, 0.35f), 0.52f);

            // Esophagus entry
            AddPart(root.transform, "Esophagus", PrimitiveType.Cylinder, new Vector3(-0.04f, 0.30f, 0f), new Vector3(0f, 0f, -10f), new Vector3(0.08f, 0.14f, 0.08f), mucosaMat);

            // Dome-shaped Fundus (+X upper left of abdomen)
            AddPart(root.transform, "Fundus", PrimitiveType.Sphere, new Vector3(0.11f, 0.20f, 0f), Vector3.zero, new Vector3(0.28f, 0.26f, 0.24f), stomachMat);

            // Main Body curve
            AddPart(root.transform, "BodyUpper", PrimitiveType.Sphere, new Vector3(0.08f, 0.04f, 0.01f), new Vector3(0f, 0f, 22f), new Vector3(0.32f, 0.34f, 0.26f), stomachMat);
            AddPart(root.transform, "GreaterCurvature", PrimitiveType.Sphere, new Vector3(0.03f, -0.11f, 0.01f), new Vector3(0f, 0f, 48f), new Vector3(0.30f, 0.28f, 0.24f), stomachMat);

            // Pyloric Antrum & Duodenum exit
            AddPart(root.transform, "PyloricAntrum", PrimitiveType.Capsule, new Vector3(-0.12f, -0.16f, 0.01f), new Vector3(0f, 0f, 74f), new Vector3(0.18f, 0.16f, 0.18f), stomachMat);
            AddPart(root.transform, "Duodenum", PrimitiveType.Cylinder, new Vector3(-0.25f, -0.13f, -0.01f), new Vector3(0f, 0f, 45f), new Vector3(0.085f, 0.10f, 0.085f), mucosaMat);
        }

        private static void BuildSkeleton(GameObject root, bool compactForFullBody = false)
        {
            Material boneMat = GetLitMaterial(new Color(0.92f, 0.89f, 0.80f), 0.38f);
            Material cartilageMat = GetLitMaterial(new Color(0.76f, 0.82f, 0.86f), 0.5f);

            // Cranium & Jaw
            AddPart(root.transform, "Cranium", PrimitiveType.Sphere, new Vector3(0f, 0.78f, -0.01f), Vector3.zero, new Vector3(0.20f, 0.22f, 0.22f), boneMat);
            AddPart(root.transform, "Mandible", PrimitiveType.Cube, new Vector3(0f, 0.67f, 0.04f), new Vector3(10f, 0f, 0f), new Vector3(0.12f, 0.07f, 0.11f), boneMat);

            // Vertebral Column (Cervical, Thoracic, Lumbar)
            int vertebraeCount = compactForFullBody ? 12 : 16;
            for (int i = 0; i < vertebraeCount; i++)
            {
                float y = Mathf.Lerp(0.60f, -0.05f, i / (float)(vertebraeCount - 1));
                float zOffset = Mathf.Sin((i / (float)vertebraeCount) * Mathf.PI * 2f) * 0.018f - 0.07f;
                AddPart(root.transform, $"Vertebra_{i}", PrimitiveType.Cylinder, new Vector3(0f, y, zOffset), Vector3.zero, new Vector3(0.065f, 0.016f, 0.065f), boneMat);
            }

            // Clavicles & Sternum
            AddPart(root.transform, "LeftClavicle", PrimitiveType.Cylinder, new Vector3(-0.11f, 0.53f, 0.04f), new Vector3(0f, 0f, 82f), new Vector3(0.025f, 0.10f, 0.025f), boneMat);
            AddPart(root.transform, "RightClavicle", PrimitiveType.Cylinder, new Vector3(0.11f, 0.53f, 0.04f), new Vector3(0f, 0f, -82f), new Vector3(0.025f, 0.10f, 0.025f), boneMat);
            AddPart(root.transform, "Sternum", PrimitiveType.Cube, new Vector3(0f, 0.39f, 0.11f), Vector3.zero, new Vector3(0.045f, 0.24f, 0.025f), cartilageMat);

            // Ribcage (6 representative paired rib arches)
            for (int r = 0; r < 6; r++)
            {
                float y = 0.49f - r * 0.05f;
                float width = 0.14f + Mathf.Sin((r / 5f) * Mathf.PI) * 0.045f;
                AddPart(root.transform, $"Rib_L_{r}", PrimitiveType.Capsule, new Vector3(-width * 0.6f, y, 0.02f), new Vector3(82f, 20f, 0f), new Vector3(0.025f, width * 0.65f, 0.025f), boneMat);
                AddPart(root.transform, $"Rib_R_{r}", PrimitiveType.Capsule, new Vector3(width * 0.6f, y, 0.02f), new Vector3(82f, -20f, 0f), new Vector3(0.025f, width * 0.65f, 0.025f), boneMat);
            }

            // Pelvic Girdle
            AddPart(root.transform, "PelvisLeft", PrimitiveType.Sphere, new Vector3(-0.10f, -0.09f, 0f), new Vector3(0f, 0f, 20f), new Vector3(0.15f, 0.15f, 0.11f), boneMat);
            AddPart(root.transform, "PelvisRight", PrimitiveType.Sphere, new Vector3(0.10f, -0.09f, 0f), new Vector3(0f, 0f, -20f), new Vector3(0.15f, 0.15f, 0.11f), boneMat);
            AddPart(root.transform, "Sacrum", PrimitiveType.Cube, new Vector3(0f, -0.10f, -0.05f), Vector3.zero, new Vector3(0.09f, 0.11f, 0.05f), boneMat);

            // Upper Limb Bones (Humerus, Radius/Ulna)
            AddPart(root.transform, "Humerus_L", PrimitiveType.Cylinder, new Vector3(-0.26f, 0.37f, 0f), new Vector3(0f, 0f, -12f), new Vector3(0.04f, 0.16f, 0.04f), boneMat);
            AddPart(root.transform, "Forearm_L", PrimitiveType.Cylinder, new Vector3(-0.31f, 0.10f, 0.02f), new Vector3(8f, 0f, -8f), new Vector3(0.032f, 0.15f, 0.032f), boneMat);
            AddPart(root.transform, "Humerus_R", PrimitiveType.Cylinder, new Vector3(0.26f, 0.37f, 0f), new Vector3(0f, 0f, 12f), new Vector3(0.04f, 0.16f, 0.04f), boneMat);
            AddPart(root.transform, "Forearm_R", PrimitiveType.Cylinder, new Vector3(0.31f, 0.10f, 0.02f), new Vector3(8f, 0f, 8f), new Vector3(0.032f, 0.15f, 0.032f), boneMat);

            // Lower Limb Bones (Femur, Tibia)
            AddPart(root.transform, "Femur_L", PrimitiveType.Cylinder, new Vector3(-0.11f, -0.34f, 0f), Vector3.zero, new Vector3(0.055f, 0.21f, 0.055f), boneMat);
            AddPart(root.transform, "Tibia_L", PrimitiveType.Cylinder, new Vector3(-0.11f, -0.68f, 0f), Vector3.zero, new Vector3(0.042f, 0.19f, 0.042f), boneMat);
            AddPart(root.transform, "Femur_R", PrimitiveType.Cylinder, new Vector3(0.11f, -0.34f, 0f), Vector3.zero, new Vector3(0.055f, 0.21f, 0.055f), boneMat);
            AddPart(root.transform, "Tibia_R", PrimitiveType.Cylinder, new Vector3(0.11f, -0.68f, 0f), Vector3.zero, new Vector3(0.042f, 0.19f, 0.042f), boneMat);
        }
    }
}
