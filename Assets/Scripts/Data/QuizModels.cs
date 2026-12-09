using System;
using System.Collections.Generic;
using UnityEngine;

namespace ARMedicalAnatomy.Data
{
    public enum QuizDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    [Serializable]
    public class QuizQuestion
    {
        public string id;
        public OrganType relatedOrgan;
        public QuizDifficulty difficulty;
        public string questionText;
        public string[] options;
        public int correctOptionIndex;
        public string explanation;
    }

    [Serializable]
    public class QuizQuestionCollection
    {
        public List<QuizQuestion> questions = new List<QuizQuestion>();
    }

    public static class QuizBank
    {
        public static List<QuizQuestion> GetQuestions(OrganType? filterOrgan = null)
        {
            List<QuizQuestion> all = LoadAllQuestions();
            if (!filterOrgan.HasValue || filterOrgan.Value == OrganType.FullBody)
            {
                return all;
            }

            List<QuizQuestion> filtered = new List<QuizQuestion>();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].relatedOrgan == filterOrgan.Value)
                {
                    filtered.Add(all[i]);
                }
            }
            return filtered.Count > 0 ? filtered : all;
        }

        private static List<QuizQuestion> LoadAllQuestions()
        {
            TextAsset jsonAsset = Resources.Load<TextAsset>("QuizData");
            if (jsonAsset != null && !string.IsNullOrEmpty(jsonAsset.text))
            {
                QuizQuestionCollection parsed = JsonUtility.FromJson<QuizQuestionCollection>(jsonAsset.text);
                if (parsed != null && parsed.questions != null && parsed.questions.Count > 0)
                {
                    return parsed.questions;
                }
            }

            return BuildDefaultQuestions();
        }

        public static List<QuizQuestion> BuildDefaultQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    id = "heart_1",
                    relatedOrgan = OrganType.Heart,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "Which heart chamber has the thickest muscular wall to pump blood throughout the systemic circulation?",
                    options = new[] { "Right Atrium", "Right Ventricle", "Left Atrium", "Left Ventricle" },
                    correctOptionIndex = 3,
                    explanation = "The left ventricle pumps oxygenated blood through the aorta to the entire body, requiring roughly three times the wall thickness of the right ventricle."
                },
                new QuizQuestion
                {
                    id = "heart_2",
                    relatedOrgan = OrganType.Heart,
                    difficulty = QuizDifficulty.Medium,
                    questionText = "Where does the natural electrical pacemaker impulse of the heart originate?",
                    options = new[] { "Purkinje Fibers", "Sinoatrial (SA) Node", "Mitral Valve", "Coronary Sinus" },
                    correctOptionIndex = 1,
                    explanation = "The sinoatrial (SA) node in the upper right atrium initiates each cardiac cycle."
                },
                new QuizQuestion
                {
                    id = "brain_1",
                    relatedOrgan = OrganType.Brain,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "Which part of the brain is primarily responsible for balance, posture, and fine motor coordination?",
                    options = new[] { "Cerebellum", "Medulla Oblongata", "Corpus Callosum", "Olfactory Bulb" },
                    correctOptionIndex = 0,
                    explanation = "The cerebellum coordinates smooth, balanced muscular activity and posture."
                },
                new QuizQuestion
                {
                    id = "brain_2",
                    relatedOrgan = OrganType.Brain,
                    difficulty = QuizDifficulty.Medium,
                    questionText = "Approximately what percentage of the body's total oxygen and energy does the adult brain consume?",
                    options = new[] { "About 2%", "About 8%", "About 20%", "About 45%" },
                    correctOptionIndex = 2,
                    explanation = "Despite weighing only ~2% of body mass, the brain uses roughly 20% of the body's oxygen and glucose."
                },
                new QuizQuestion
                {
                    id = "lungs_1",
                    relatedOrgan = OrganType.Lungs,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "Why does the left lung have two lobes instead of three like the right lung?",
                    options = new[]
                    {
                        "To leave space for the stomach",
                        "To accommodate the heart in the cardiac notch",
                        "Because it receives no bronchial air",
                        "To protect the right kidney"
                    },
                    correctOptionIndex = 1,
                    explanation = "The left lung has two lobes and a cardiac notch to accommodate the apex of the heart."
                },
                new QuizQuestion
                {
                    id = "lungs_2",
                    relatedOrgan = OrganType.Lungs,
                    difficulty = QuizDifficulty.Medium,
                    questionText = "In which microscopic structures of the lungs does oxygen and carbon dioxide gas exchange occur?",
                    options = new[] { "Tracheal rings", "Pleural membranes", "Alveoli", "Epiglottis" },
                    correctOptionIndex = 2,
                    explanation = "Millions of thin-walled alveoli surrounded by pulmonary capillaries perform rapid gas diffusion."
                },
                new QuizQuestion
                {
                    id = "liver_1",
                    relatedOrgan = OrganType.Liver,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "Which digestive fluid is produced by the liver and stored in the gallbladder to emulsify fats?",
                    options = new[] { "Pepsin", "Bile", "Insulin", "Amylase" },
                    correctOptionIndex = 1,
                    explanation = "Hepatocytes produce bile, which is concentrated in the gallbladder to break down dietary fats."
                },
                new QuizQuestion
                {
                    id = "liver_2",
                    relatedOrgan = OrganType.Liver,
                    difficulty = QuizDifficulty.Hard,
                    questionText = "Which unique capability distinguishes the liver among human internal solid organs?",
                    options = new[]
                    {
                        "It pumps blood without valves",
                        "It can regenerate functional tissue after partial loss",
                        "It produces cerebrospinal fluid",
                        "It contains 206 calcified plates"
                    },
                    correctOptionIndex = 1,
                    explanation = "The liver is the only human visceral organ capable of regenerating lost functional mass."
                },
                new QuizQuestion
                {
                    id = "kidneys_1",
                    relatedOrgan = OrganType.Kidneys,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "What is the microscopic functional filtration unit inside each kidney?",
                    options = new[] { "Nephron", "Neuron", "Alveolus", "Osteon" },
                    correctOptionIndex = 0,
                    explanation = "Each kidney contains roughly one million nephrons that filter plasma and regulate water/electrolytes."
                },
                new QuizQuestion
                {
                    id = "kidneys_2",
                    relatedOrgan = OrganType.Kidneys,
                    difficulty = QuizDifficulty.Medium,
                    questionText = "Why does the right kidney normally sit slightly lower than the left kidney?",
                    options = new[]
                    {
                        "Due to the position of the heart",
                        "Due to the large right lobe of the liver above it",
                        "Because of the stomach fundus",
                        "Due to pelvic tilt"
                    },
                    correctOptionIndex = 1,
                    explanation = "The large right lobe of the liver occupies the upper right abdomen, pushing the right kidney slightly lower."
                },
                new QuizQuestion
                {
                    id = "stomach_1",
                    relatedOrgan = OrganType.Stomach,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "What are the expandable internal folds of the stomach lining called?",
                    options = new[] { "Villi", "Rugae", "Sulci", "Trabeculae" },
                    correctOptionIndex = 1,
                    explanation = "Gastric rugae flatten as the stomach fills, allowing it to expand comfortably after meals."
                },
                new QuizQuestion
                {
                    id = "stomach_2",
                    relatedOrgan = OrganType.Stomach,
                    difficulty = QuizDifficulty.Medium,
                    questionText = "Which enzyme activated by stomach hydrochloric acid initiates protein digestion?",
                    options = new[] { "Pepsin", "Lipase", "Trypsinogen", "Lactase" },
                    correctOptionIndex = 0,
                    explanation = "Stomach acid converts pepsinogen into active pepsin, which cleaves dietary proteins."
                },
                new QuizQuestion
                {
                    id = "skeleton_1",
                    relatedOrgan = OrganType.Skeleton,
                    difficulty = QuizDifficulty.Easy,
                    questionText = "How many individual bones make up a typical adult human skeleton?",
                    options = new[] { "186", "206", "242", "300" },
                    correctOptionIndex = 1,
                    explanation = "An adult human skeleton has 206 bones divided into axial (80) and appendicular (126) divisions."
                },
                new QuizQuestion
                {
                    id = "skeleton_2",
                    relatedOrgan = OrganType.Skeleton,
                    difficulty = QuizDifficulty.Medium,
                    questionText = "Which bone is the longest and strongest bone in the human body?",
                    options = new[] { "Humerus", "Tibia", "Femur", "Sternum" },
                    correctOptionIndex = 2,
                    explanation = "The femur (thigh bone) supports body weight during standing, walking, and running."
                }
            };
        }
    }
}
