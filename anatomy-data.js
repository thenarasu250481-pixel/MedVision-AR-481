export const ORGANS = [
  {
    id: "FullBody",
    name: "Complete Human Body",
    latin: "Corpus Humanum",
    system: "Complete Body",
    color: "#00d2ff",
    tagline: "Integrated multi-system anatomical overview",
    functionSummary:
      "Coordinates cardiovascular, nervous, respiratory, digestive, renal, and musculoskeletal systems to maintain homeostasis, movement, cognition, and survival.",
    structureDetails:
      "Composed of a translucent anatomical body envelope housing the axial & appendicular skeleton, cranial brain, thoracic heart & lungs, and abdominal liver, stomach, and kidneys.",
    description:
      "The Complete Human Body model integrates all seven core anatomical modules in accurate spatial relationships. Toggle the X-Ray body shell or Exploded View, and click any internal organ directly to isolate and study it.",
    facts: [
      "Contains 206 bones in the adult skeletal framework",
      "Houses 11 major interdependent physiological systems",
      "Maintains core body temperature near 37 degrees Celsius",
      "Click any internal organ inside the 3D body to inspect it"
    ],
    voiceScript:
      "Welcome to the Complete Human Body model. Here you can observe how major internal organs sit inside the cranial, thoracic, and abdominal cavities. Click directly on the brain, heart, lungs, liver, stomach, kidneys, or skeleton to study each organ in detail."
  },
  {
    id: "Heart",
    name: "Heart",
    latin: "Cor",
    system: "Cardiovascular",
    color: "#ff4d6d",
    tagline: "Four-chambered muscular blood pump",
    functionSummary:
      "Pumps oxygenated blood through systemic circulation and returns deoxygenated blood to the lungs via pulmonary circulation at roughly 60 to 100 beats per minute.",
    structureDetails:
      "Four muscular chambers (left and right atria, left and right ventricles), four one-way valves, myocardium wall, coronary vessels, and great vessels including the aortic arch, superior vena cava, and pulmonary trunk.",
    description:
      "Located slightly left of the midline in the mediastinum between the lungs, the human heart is a fist-sized involuntary muscle. Its left ventricle has the thickest myocardial wall to generate high pressure needed to propel blood throughout the body.",
    facts: [
      "Beats approximately 100,000 times every day",
      "Pumps about 7,200 liters of blood daily",
      "Left ventricle wall is ~3x thicker than the right ventricle",
      "Electrical impulse begins at the sinoatrial (SA) node"
    ],
    voiceScript:
      "The human heart is the central pump of the cardiovascular system. Divided into four chambers, the right side sends deoxygenated blood to the lungs, while the thicker left side pumps oxygen-rich blood through the aorta to the entire body."
  },
  {
    id: "Brain",
    name: "Brain",
    latin: "Encephalon",
    system: "Nervous",
    color: "#f497b6",
    tagline: "Command center of the central nervous system",
    functionSummary:
      "Processes sensory inputs, coordinates voluntary and involuntary motor actions, regulates vital autonomic functions, and enables memory, language, emotion, and reasoning.",
    structureDetails:
      "Comprises the folded left and right cerebral hemispheres (frontal, parietal, temporal, occipital lobes), posterior cerebellum for balance and motor precision, and brainstem (pons and medulla oblongata).",
    description:
      "Protected inside the cranial vault and cushioned by cerebrospinal fluid, the brain contains roughly 86 billion neurons connected by trillions of synapses. Its folded cortical gyri and sulci dramatically increase surface area for higher cognition.",
    facts: [
      "Contains approximately 86 billion neurons",
      "Consumes ~20% of the body's total oxygen and glucose",
      "Weighs about 1.3 to 1.4 kilograms in adults",
      "Cerebellum coordinates fine motor control and posture"
    ],
    voiceScript:
      "The brain is the control center of the central nervous system. Its folded cerebral hemispheres govern thought, sensation, and voluntary movement, the cerebellum refines balance and coordination, and the brainstem regulates breathing and heart rate."
  },
  {
    id: "Lungs",
    name: "Lungs",
    latin: "Pulmones",
    system: "Respiratory",
    color: "#fb7185",
    tagline: "Paired organs of gas exchange",
    functionSummary:
      "Facilitate external respiration by absorbing inhaled oxygen into pulmonary capillaries and expelling carbon dioxide waste from venous blood.",
    structureDetails:
      "Paired spongy thoracic organs connected to the cartilaginous trachea and primary bronchi. The right lung has three lobes, while the left lung has two lobes and a cardiac notch accommodating the heart.",
    description:
      "Resting above the diaphragm inside the protective ribcage, the lungs branch from bronchi into millions of microscopic alveoli. Each alveolus is wrapped in a capillary network providing an immense surface area for rapid gas diffusion.",
    facts: [
      "Right lung has 3 lobes; left lung has 2 lobes for the heart",
      "Contain roughly 300 to 500 million alveoli",
      "Total gas-exchange surface area is about 70 square meters",
      "Driven mechanically by diaphragm and intercostal muscles"
    ],
    voiceScript:
      "The lungs are the primary organs of the respiratory system. Air travels down the trachea and bronchi into millions of tiny alveoli, where oxygen diffuses into the bloodstream and carbon dioxide is exhaled."
  },
  {
    id: "Liver",
    name: "Liver",
    latin: "Hepar",
    system: "Digestive",
    color: "#a83232",
    tagline: "Metabolic powerhouse and bile producer",
    functionSummary:
      "Performs over 500 vital functions including detoxifying blood, metabolizing nutrients, synthesizing plasma proteins and clotting factors, storing glycogen, and producing bile.",
    structureDetails:
      "Wedge-shaped reddish-brown gland divided into a large right lobe and smaller left lobe separated by the falciform ligament, with the pear-shaped green gallbladder tucked beneath its inferior surface.",
    description:
      "Positioned in the upper right quadrant of the abdomen beneath the diaphragm, the liver receives dual blood supply from the hepatic artery and portal vein. It is the largest internal solid organ and the only visceral organ capable of significant regeneration.",
    facts: [
      "Largest internal solid organ, weighing ~1.5 kilograms",
      "Receives dual blood supply from hepatic artery and portal vein",
      "Produces 800 to 1000 ml of bile daily to emulsify fats",
      "Capable of regenerating functional tissue after partial loss"
    ],
    voiceScript:
      "The liver sits in the upper right abdomen beneath the diaphragm. It filters blood arriving from the digestive tract, regulates glucose and plasma proteins, neutralizes toxins, and produces bile stored in the gallbladder."
  },
  {
    id: "Kidneys",
    name: "Kidneys",
    latin: "Renes",
    system: "Renal",
    color: "#c24148",
    tagline: "Paired blood-filtering and fluid regulators",
    functionSummary:
      "Filter metabolic wastes and excess water from blood to form urine, while maintaining electrolyte balance, acid-base pH, and blood pressure via renin secretion.",
    structureDetails:
      "Two bean-shaped retroperitoneal organs featuring an outer renal cortex, inner renal medulla, adrenal glands perched on top, renal arteries and veins branching from the aorta/vena cava, and descending ureters.",
    description:
      "Located on either side of the vertebral column in the posterior abdomen, the right kidney sits slightly lower than the left due to the liver. Each kidney houses around one million nephrons that filter plasma continuously.",
    facts: [
      "Filter approximately 180 liters of blood plasma per day",
      "Each kidney contains roughly 1 million functional nephrons",
      "Right kidney sits slightly lower beneath the liver",
      "Stimulate red blood cell production via erythropoietin"
    ],
    voiceScript:
      "The kidneys are paired bean-shaped organs located behind the abdominal cavity. Using millions of microscopic nephrons, they filter waste products from the blood, regulate water and electrolytes, and help control blood pressure."
  },
  {
    id: "Stomach",
    name: "Stomach",
    latin: "Gaster / Ventriculus",
    system: "Digestive",
    color: "#e07a5f",
    tagline: "J-shaped muscular acid digestion chamber",
    functionSummary:
      "Mechanically churns swallowed food and chemically breaks down proteins using hydrochloric acid and pepsin enzyme to form semi-liquid chyme.",
    structureDetails:
      "Divided into four anatomical regions: cardia, dome-shaped fundus, central body, and pyloric antrum leading to the duodenum. Lined internally with expandable mucosal folds called rugae.",
    description:
      "Situated in the upper left abdomen between the esophagus and duodenum, the stomach expands significantly after meals. A protective bicarbonate-rich mucus layer prevents acidic gastric juice from digesting the stomach wall itself.",
    facts: [
      "Gastric acid maintains an acidic pH between 1.5 and 2.5",
      "Expands from ~50 ml empty up to 1.5 to 2 liters full",
      "Internal mucosal folds called rugae allow rapid expansion",
      "Pyloric sphincter controls release into the small intestine"
    ],
    voiceScript:
      "The stomach is a J-shaped muscular organ in the upper left abdomen. It mixes food with acidic gastric juice and digestive enzymes, turning solid meals into chyme before releasing it gradually into the small intestine."
  },
  {
    id: "Skeleton",
    name: "Human Skeleton",
    latin: "Systema Skeletale",
    system: "Skeletal",
    color: "#ebe3ce",
    tagline: "Rigid structural framework and organ shield",
    functionSummary:
      "Provides mechanical support and posture, enables leverage for muscles during movement, shields delicate organs, stores calcium and phosphorus, and produces blood cells in bone marrow.",
    structureDetails:
      "Divided into the axial skeleton (80 bones: skull, vertebral column, sternum, ribcage) and appendicular skeleton (126 bones: shoulder girdle, upper limbs, pelvic girdle, lower limbs).",
    description:
      "The adult human skeleton consists of 206 living, dynamically remodeling bones connected by ligaments, cartilage, and joints. The skull protects the brain, while the ribcage shields the heart, lungs, and upper liver.",
    facts: [
      "Adult human skeleton contains 206 individual bones",
      "Femur is the longest and strongest bone in the human body",
      "Red bone marrow produces red blood cells, white blood cells, and platelets",
      "Ribcage has 12 pairs of ribs protecting thoracic organs"
    ],
    voiceScript:
      "The human skeleton forms the structural framework of the body with 206 bones. It supports upright posture, protects vital organs like the brain, heart, and lungs, enables movement through joints, and generates blood cells inside bone marrow."
  }
];

export const QUIZ_QUESTIONS = [
  {
    id: "heart_1",
    organId: "Heart",
    difficulty: "Easy",
    question: "Which heart chamber has the thickest muscular wall to pump blood throughout the systemic circulation?",
    options: ["Right Atrium", "Right Ventricle", "Left Atrium", "Left Ventricle"],
    correctIndex: 3,
    explanation: "The left ventricle pumps oxygenated blood through the aorta to the entire body, requiring roughly three times the wall thickness of the right ventricle."
  },
  {
    id: "heart_2",
    organId: "Heart",
    difficulty: "Medium",
    question: "Where does the natural electrical pacemaker impulse of the heart originate?",
    options: ["Purkinje Fibers", "Sinoatrial (SA) Node", "Mitral Valve", "Coronary Sinus"],
    correctIndex: 1,
    explanation: "The sinoatrial (SA) node in the upper right atrium initiates each cardiac cycle."
  },
  {
    id: "brain_1",
    organId: "Brain",
    difficulty: "Easy",
    question: "Which part of the brain is primarily responsible for balance, posture, and fine motor coordination?",
    options: ["Cerebellum", "Medulla Oblongata", "Corpus Callosum", "Olfactory Bulb"],
    correctIndex: 0,
    explanation: "The cerebellum coordinates smooth, balanced muscular activity and posture."
  },
  {
    id: "brain_2",
    organId: "Brain",
    difficulty: "Medium",
    question: "Approximately what percentage of the body's total oxygen and energy does the adult brain consume?",
    options: ["About 2%", "About 8%", "About 20%", "About 45%"],
    correctIndex: 2,
    explanation: "Despite weighing only ~2% of body mass, the brain consumes roughly 20% of the body's oxygen and glucose."
  },
  {
    id: "lungs_1",
    organId: "Lungs",
    difficulty: "Easy",
    question: "Why does the left lung have two lobes instead of three like the right lung?",
    options: [
      "To leave space for the stomach",
      "To accommodate the heart in the cardiac notch",
      "Because it receives no bronchial air",
      "To protect the right kidney"
    ],
    correctIndex: 1,
    explanation: "The left lung has two lobes and a cardiac notch to accommodate the apex of the heart."
  },
  {
    id: "lungs_2",
    organId: "Lungs",
    difficulty: "Medium",
    question: "In which microscopic structures of the lungs does oxygen and carbon dioxide gas exchange occur?",
    options: ["Tracheal rings", "Pleural membranes", "Alveoli", "Epiglottis"],
    correctIndex: 2,
    explanation: "Millions of thin-walled alveoli surrounded by pulmonary capillaries perform rapid gas diffusion."
  },
  {
    id: "liver_1",
    organId: "Liver",
    difficulty: "Easy",
    question: "Which digestive fluid is produced by the liver and stored in the gallbladder to emulsify fats?",
    options: ["Pepsin", "Bile", "Insulin", "Amylase"],
    correctIndex: 1,
    explanation: "Hepatocytes produce bile, which is concentrated in the gallbladder to break down dietary fats."
  },
  {
    id: "liver_2",
    organId: "Liver",
    difficulty: "Hard",
    question: "Which unique capability distinguishes the liver among human internal solid organs?",
    options: [
      "It pumps blood without valves",
      "It can regenerate functional tissue after partial loss",
      "It produces cerebrospinal fluid",
      "It contains 206 calcified plates"
    ],
    correctIndex: 1,
    explanation: "The liver is the only human visceral organ capable of regenerating lost functional mass."
  },
  {
    id: "kidneys_1",
    organId: "Kidneys",
    difficulty: "Easy",
    question: "What is the microscopic functional filtration unit inside each kidney?",
    options: ["Nephron", "Neuron", "Alveolus", "Osteon"],
    correctIndex: 0,
    explanation: "Each kidney contains roughly one million nephrons that filter plasma and regulate water and electrolytes."
  },
  {
    id: "kidneys_2",
    organId: "Kidneys",
    difficulty: "Medium",
    question: "Why does the right kidney normally sit slightly lower than the left kidney?",
    options: [
      "Due to the position of the heart",
      "Due to the large right lobe of the liver above it",
      "Because of the stomach fundus",
      "Due to pelvic tilt"
    ],
    correctIndex: 1,
    explanation: "The large right lobe of the liver occupies the upper right abdomen, pushing the right kidney slightly lower."
  },
  {
    id: "stomach_1",
    organId: "Stomach",
    difficulty: "Easy",
    question: "What are the expandable internal folds of the stomach lining called?",
    options: ["Villi", "Rugae", "Sulci", "Trabeculae"],
    correctIndex: 1,
    explanation: "Gastric rugae flatten as the stomach fills, allowing it to expand comfortably after meals."
  },
  {
    id: "stomach_2",
    organId: "Stomach",
    difficulty: "Medium",
    question: "Which enzyme activated by stomach hydrochloric acid initiates protein digestion?",
    options: ["Pepsin", "Lipase", "Trypsinogen", "Lactase"],
    correctIndex: 0,
    explanation: "Stomach acid converts pepsinogen into active pepsin, which cleaves dietary proteins."
  },
  {
    id: "skeleton_1",
    organId: "Skeleton",
    difficulty: "Easy",
    question: "How many individual bones make up a typical adult human skeleton?",
    options: ["186", "206", "242", "300"],
    correctIndex: 1,
    explanation: "An adult human skeleton has 206 bones divided into axial (80) and appendicular (126) divisions."
  },
  {
    id: "skeleton_2",
    organId: "Skeleton",
    difficulty: "Medium",
    question: "Which bone is the longest and strongest bone in the human body?",
    options: ["Humerus", "Tibia", "Femur", "Sternum"],
    correctIndex: 2,
    explanation: "The femur (thigh bone) supports body weight during standing, walking, and running."
  }
];

export function getOrganById(id) {
  return ORGANS.find((o) => o.id === id) || ORGANS[0];
}
