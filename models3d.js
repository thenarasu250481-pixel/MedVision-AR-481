import * as THREE from "three";

function makeMat(hex, opts = {}) {
  return new THREE.MeshPhysicalMaterial({
    color: new THREE.Color(hex),
    roughness: opts.roughness ?? 0.42,
    metalness: opts.metalness ?? 0.04,
    clearcoat: opts.clearcoat ?? 0.28,
    clearcoatRoughness: opts.clearcoatRoughness ?? 0.35,
    transparent: opts.transparent ?? false,
    opacity: opts.opacity ?? 1.0,
    depthWrite: opts.depthWrite ?? true,
    side: opts.doubleSided ? THREE.DoubleSide : THREE.FrontSide
  });
}

function addMesh(parent, geo, mat, pos = [0, 0, 0], rot = [0, 0, 0], scale = [1, 1, 1]) {
  const mesh = new THREE.Mesh(geo, mat);
  mesh.position.set(...pos);
  mesh.rotation.set(...rot);
  mesh.scale.set(...scale);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

function tagOrganTree(group, organId) {
  group.userData.organId = organId;
  group.traverse((child) => {
    if (child.isMesh) {
      child.userData.organId = organId;
    }
  });
}

export function buildHeart() {
  const group = new THREE.Group();
  const muscle = makeMat(0xd62839, { roughness: 0.34, clearcoat: 0.55 });
  const atrium = makeMat(0xa61c2e, { roughness: 0.38, clearcoat: 0.45 });
  const artery = makeMat(0xef3e4a, { roughness: 0.36, clearcoat: 0.4 });
  const vein = makeMat(0x3a6fd8, { roughness: 0.38, clearcoat: 0.4 });

  // Ventricles & Apex
  addMesh(group, new THREE.SphereGeometry(0.24, 32, 24), muscle, [0.06, -0.06, 0.02], [0, 0, -0.32], [0.95, 1.35, 0.85]);
  addMesh(group, new THREE.SphereGeometry(0.20, 28, 22), muscle, [-0.10, -0.03, 0.06], [0, 0, -0.18], [0.92, 1.20, 0.85]);
  addMesh(group, new THREE.SphereGeometry(0.11, 24, 18), muscle, [0.14, -0.28, 0.03], [0, 0, -0.45], [0.95, 1.25, 0.85]);

  // Atria
  addMesh(group, new THREE.SphereGeometry(0.14, 24, 20), atrium, [-0.16, 0.16, 0.0]);
  addMesh(group, new THREE.SphereGeometry(0.13, 24, 20), atrium, [0.13, 0.17, -0.04]);

  // Aortic Arch (curved tube!)
  const aortaCurve = new THREE.CatmullRomCurve3([
    new THREE.Vector3(0.02, 0.15, 0.02),
    new THREE.Vector3(0.05, 0.36, 0.02),
    new THREE.Vector3(0.0, 0.46, -0.04),
    new THREE.Vector3(-0.08, 0.38, -0.14),
    new THREE.Vector3(-0.08, -0.12, -0.16)
  ]);
  addMesh(group, new THREE.TubeGeometry(aortaCurve, 28, 0.055, 14, false), artery);

  // Aortic branches
  addMesh(group, new THREE.CylinderGeometry(0.022, 0.025, 0.15, 14), artery, [-0.03, 0.50, -0.02], [0, 0, 0.2]);
  addMesh(group, new THREE.CylinderGeometry(0.020, 0.022, 0.15, 14), artery, [0.03, 0.52, -0.03], [0, 0, -0.08]);
  addMesh(group, new THREE.CylinderGeometry(0.020, 0.022, 0.14, 14), artery, [0.09, 0.49, -0.05], [0, 0, -0.28]);

  // Superior Vena Cava & Pulmonary Trunk
  addMesh(group, new THREE.CylinderGeometry(0.05, 0.052, 0.28, 16), vein, [-0.17, 0.30, -0.02], [0, 0, 0.08]);
  const pulmCurve = new THREE.CatmullRomCurve3([
    new THREE.Vector3(-0.05, 0.14, 0.08),
    new THREE.Vector3(0.0, 0.28, 0.09),
    new THREE.Vector3(0.16, 0.30, 0.03)
  ]);
  addMesh(group, new THREE.TubeGeometry(pulmCurve, 18, 0.044, 12, false), vein);

  // Coronary artery accent
  const coroCurve = new THREE.CatmullRomCurve3([
    new THREE.Vector3(0.02, 0.10, 0.20),
    new THREE.Vector3(0.04, -0.02, 0.22),
    new THREE.Vector3(0.10, -0.18, 0.16)
  ]);
  addMesh(group, new THREE.TubeGeometry(coroCurve, 16, 0.013, 8, false), artery);

  group.userData.motion = "heartbeat";
  tagOrganTree(group, "Heart");
  return group;
}

export function buildBrain() {
  const group = new THREE.Group();
  const cortex = makeMat(0xee9ca7, { roughness: 0.48, clearcoat: 0.22 });
  const sulcus = makeMat(0xc76d7e, { roughness: 0.52 });
  const cerebellum = makeMat(0xd47d89, { roughness: 0.54 });
  const stem = makeMat(0xe5d3c5, { roughness: 0.42 });

  // Left & Right Hemispheres
  addMesh(group, new THREE.SphereGeometry(0.24, 32, 24), cortex, [0.14, 0.10, 0], [0, 0, -0.08], [0.76, 0.92, 1.24]);
  addMesh(group, new THREE.SphereGeometry(0.24, 32, 24), cortex, [-0.14, 0.10, 0], [0, 0, 0.08], [0.76, 0.92, 1.24]);

  // Gyri cortical folds across both hemispheres
  for (let side of [-1, 1]) {
    for (let i = 0; i < 4; i++) {
      const z = -0.16 + i * 0.11;
      const foldCurve = new THREE.CatmullRomCurve3([
        new THREE.Vector3(side * 0.05, 0.26, z),
        new THREE.Vector3(side * 0.18, 0.23, z + 0.03),
        new THREE.Vector3(side * 0.26, 0.10, z - 0.02),
        new THREE.Vector3(side * 0.21, -0.02, z + 0.02)
      ]);
      addMesh(group, new THREE.TubeGeometry(foldCurve, 16, 0.032, 10, false), i % 2 === 0 ? cortex : sulcus);
    }
  }

  // Cerebellum
  addMesh(group, new THREE.SphereGeometry(0.11, 24, 18), cerebellum, [0.10, -0.14, -0.17], [0, 0, 0], [1.0, 0.85, 0.95]);
  addMesh(group, new THREE.SphereGeometry(0.11, 24, 18), cerebellum, [-0.10, -0.14, -0.17], [0, 0, 0], [1.0, 0.85, 0.95]);

  // Pons & Brainstem
  addMesh(group, new THREE.SphereGeometry(0.085, 20, 16), stem, [0, -0.14, -0.02]);
  addMesh(group, new THREE.CylinderGeometry(0.048, 0.042, 0.24, 16), stem, [0, -0.27, -0.05], [-0.22, 0, 0]);

  group.userData.motion = "float";
  tagOrganTree(group, "Brain");
  return group;
}

export function buildLungs() {
  const group = new THREE.Group();
  const lungMat = makeMat(0xf48491, { roughness: 0.50, clearcoat: 0.25 });
  const fissureMat = makeMat(0xd96272, { roughness: 0.52 });
  const tracheaMat = makeMat(0xdbe7f3, { roughness: 0.42 });

  // Trachea & Cartilage rings
  addMesh(group, new THREE.CylinderGeometry(0.044, 0.044, 0.34, 18), tracheaMat, [0, 0.28, 0]);
  for (let i = 0; i < 6; i++) {
    addMesh(group, new THREE.TorusGeometry(0.047, 0.009, 10, 22), tracheaMat, [0, 0.16 + i * 0.05, 0], [Math.PI / 2, 0, 0]);
  }

  // Bronchi
  addMesh(group, new THREE.CylinderGeometry(0.03, 0.032, 0.18, 14), tracheaMat, [-0.09, 0.09, 0], [0, 0, 0.92]);
  addMesh(group, new THREE.CylinderGeometry(0.03, 0.032, 0.18, 14), tracheaMat, [0.09, 0.09, 0], [0, 0, -0.92]);

  // Right Lung (3 lobes)
  addMesh(group, new THREE.SphereGeometry(0.16, 28, 22), lungMat, [-0.22, 0.11, 0], [0, 0, 0.18], [0.92, 1.0, 0.92]);
  addMesh(group, new THREE.SphereGeometry(0.16, 28, 22), fissureMat, [-0.24, -0.05, 0.02], [0, 0, 0], [0.98, 0.78, 0.95]);
  addMesh(group, new THREE.SphereGeometry(0.17, 28, 22), lungMat, [-0.23, -0.20, -0.01], [0, 0, -0.1], [1.0, 0.80, 0.98]);

  // Left Lung (2 lobes + cardiac notch)
  addMesh(group, new THREE.SphereGeometry(0.16, 28, 22), lungMat, [0.23, 0.09, 0], [0, 0, -0.2], [0.88, 1.05, 0.92]);
  addMesh(group, new THREE.SphereGeometry(0.165, 28, 22), fissureMat, [0.25, -0.16, -0.01], [0, 0, 0.1], [0.92, 0.92, 0.95]);

  group.userData.motion = "breathing";
  tagOrganTree(group, "Lungs");
  return group;
}

export function buildLiver() {
  const group = new THREE.Group();
  const liverMat = makeMat(0x932d2d, { roughness: 0.30, clearcoat: 0.62 });
  const ligMat = makeMat(0xe8d9d2, { roughness: 0.45 });
  const gbMat = makeMat(0x2d9447, { roughness: 0.28, clearcoat: 0.68 });

  // Right & Left lobes
  addMesh(group, new THREE.SphereGeometry(0.24, 30, 22), liverMat, [-0.14, 0.02, 0], [0, 0, 0.3], [1.15, 0.85, 0.82]);
  addMesh(group, new THREE.SphereGeometry(0.15, 24, 18), liverMat, [-0.23, -0.10, 0.03], [0, 0, 0.42], [1.0, 0.78, 0.85]);
  addMesh(group, new THREE.SphereGeometry(0.20, 28, 20), liverMat, [0.16, 0.07, 0.03], [0, 0, -0.38], [1.1, 0.56, 0.68]);

  // Falciform ligament
  addMesh(group, new THREE.BoxGeometry(0.022, 0.22, 0.08), ligMat, [0.02, 0.05, 0.14], [0, 0, -0.12]);

  // Gallbladder & cystic duct
  addMesh(group, new THREE.SphereGeometry(0.06, 20, 16), gbMat, [-0.10, -0.14, 0.10], [0.65, 0, 0.4], [0.85, 1.45, 0.85]);
  addMesh(group, new THREE.CylinderGeometry(0.014, 0.014, 0.14, 12), gbMat, [-0.03, -0.13, 0.05], [0, 0, -0.95]);

  tagOrganTree(group, "Liver");
  return group;
}

export function buildKidneys() {
  const group = new THREE.Group();
  const kidneyMat = makeMat(0x9e3639, { roughness: 0.34, clearcoat: 0.55 });
  const adrenalMat = makeMat(0xe8bf4f, { roughness: 0.46 });
  const ureterMat = makeMat(0xe6d7b8, { roughness: 0.42 });
  const arteryMat = makeMat(0xdc3545, { roughness: 0.38 });
  const veinMat = makeMat(0x3a6fd8, { roughness: 0.38 });

  // Central Abdominal Aorta & Inferior Vena Cava
  addMesh(group, new THREE.CylinderGeometry(0.034, 0.034, 0.64, 16), arteryMat, [0.035, 0, -0.02]);
  addMesh(group, new THREE.CylinderGeometry(0.038, 0.038, 0.64, 16), veinMat, [-0.04, 0, 0.015]);

  for (const [sign, yOff] of [[-1, -0.04], [1, 0.04]]) {
    const x = sign * 0.24;
    addMesh(group, new THREE.SphereGeometry(0.11, 24, 18), kidneyMat, [x + sign * 0.02, yOff + 0.10, 0], [0, 0, -sign * 0.25], [0.95, 1.05, 0.72]);
    addMesh(group, new THREE.SphereGeometry(0.115, 24, 18), kidneyMat, [x + sign * 0.04, yOff, 0], [0, 0, 0], [0.88, 1.25, 0.72]);
    addMesh(group, new THREE.SphereGeometry(0.11, 24, 18), kidneyMat, [x + sign * 0.02, yOff - 0.10, 0], [0, 0, sign * 0.25], [0.95, 1.05, 0.72]);

    // Adrenal cap
    addMesh(group, new THREE.SphereGeometry(0.065, 18, 14), adrenalMat, [x, yOff + 0.22, 0], [0, 0, 0], [1.0, 0.65, 0.75]);

    // Renal vessels
    addMesh(group, new THREE.CylinderGeometry(0.016, 0.016, 0.19, 12), arteryMat, [x * 0.52, yOff + 0.02, -0.01], [0, 0, Math.PI / 2]);
    addMesh(group, new THREE.CylinderGeometry(0.018, 0.018, 0.19, 12), veinMat, [x * 0.52, yOff - 0.02, 0.02], [0, 0, Math.PI / 2]);

    // Curved Ureter
    const uCurve = new THREE.CatmullRomCurve3([
      new THREE.Vector3(x - sign * 0.06, yOff - 0.02, 0),
      new THREE.Vector3(x - sign * 0.10, yOff - 0.18, 0.01),
      new THREE.Vector3(x - sign * 0.12, yOff - 0.36, 0.02)
    ]);
    addMesh(group, new THREE.TubeGeometry(uCurve, 16, 0.013, 8, false), ureterMat);
  }

  tagOrganTree(group, "Kidneys");
  return group;
}

export function buildStomach() {
  const group = new THREE.Group();
  const wallMat = makeMat(0xdf726a, { roughness: 0.38, clearcoat: 0.45 });
  const mucosaMat = makeMat(0xbe4f52, { roughness: 0.44 });

  // J-shaped curved Stomach tube with variable profile built from overlapping smooth lobes
  addMesh(group, new THREE.CylinderGeometry(0.044, 0.044, 0.24, 16), mucosaMat, [-0.04, 0.28, 0], [0, 0, -0.18]);
  addMesh(group, new THREE.SphereGeometry(0.15, 28, 22), wallMat, [0.11, 0.18, 0], [0, 0, 0], [1.0, 0.95, 0.85]);
  addMesh(group, new THREE.SphereGeometry(0.18, 28, 22), wallMat, [0.08, 0.02, 0.01], [0, 0, 0.38], [0.95, 1.15, 0.82]);
  addMesh(group, new THREE.SphereGeometry(0.15, 28, 22), wallMat, [0.01, -0.12, 0.01], [0, 0, 0.85], [1.0, 0.95, 0.80]);

  const pylorusCurve = new THREE.CatmullRomCurve3([
    new THREE.Vector3(0.0, -0.13, 0.01),
    new THREE.Vector3(-0.14, -0.17, 0.01),
    new THREE.Vector3(-0.26, -0.10, -0.01)
  ]);
  addMesh(group, new THREE.TubeGeometry(pylorusCurve, 20, 0.068, 14, false), wallMat);

  tagOrganTree(group, "Stomach");
  return group;
}

export function buildSkeleton(compact = false) {
  const group = new THREE.Group();
  const boneMat = makeMat(0xebe3ce, { roughness: 0.56, clearcoat: 0.12 });
  const cartMat = makeMat(0xbfd4de, { roughness: 0.45 });

  // Cranium & Mandible
  addMesh(group, new THREE.SphereGeometry(0.11, 24, 18), boneMat, [0, 0.79, -0.01], [0, 0, 0], [0.92, 1.05, 1.02]);
  addMesh(group, new THREE.BoxGeometry(0.11, 0.065, 0.10), boneMat, [0, 0.68, 0.04], [0.18, 0, 0]);

  // Spine vertebrae
  const count = compact ? 12 : 16;
  for (let i = 0; i < count; i++) {
    const t = i / (count - 1);
    const y = 0.60 - t * 0.65;
    const z = Math.sin(t * Math.PI * 2) * 0.018 - 0.065;
    addMesh(group, new THREE.CylinderGeometry(0.032, 0.032, 0.028, 14), boneMat, [0, y, z]);
  }

  // Clavicles & Sternum
  addMesh(group, new THREE.CylinderGeometry(0.013, 0.013, 0.21, 10), boneMat, [-0.11, 0.53, 0.04], [0, 0, 1.43]);
  addMesh(group, new THREE.CylinderGeometry(0.013, 0.013, 0.21, 10), boneMat, [0.11, 0.53, 0.04], [0, 0, -1.43]);
  addMesh(group, new THREE.BoxGeometry(0.044, 0.24, 0.022), cartMat, [0, 0.39, 0.11]);

  // Curved Ribcage pairs
  for (let r = 0; r < 6; r++) {
    const y = 0.49 - r * 0.05;
    const rx = 0.14 + Math.sin((r / 5) * Math.PI) * 0.045;
    for (const s of [-1, 1]) {
      const ribCurve = new THREE.CatmullRomCurve3([
        new THREE.Vector3(s * 0.03, y, -0.06),
        new THREE.Vector3(s * rx, y - 0.01, 0.01),
        new THREE.Vector3(s * 0.03, y - 0.025, 0.10)
      ]);
      addMesh(group, new THREE.TubeGeometry(ribCurve, 14, 0.011, 8, false), boneMat);
    }
  }

  // Pelvis
  addMesh(group, new THREE.SphereGeometry(0.08, 18, 14), boneMat, [-0.10, -0.09, 0], [0, 0, 0.35], [1.0, 0.95, 0.7]);
  addMesh(group, new THREE.SphereGeometry(0.08, 18, 14), boneMat, [0.10, -0.09, 0], [0, 0, -0.35], [1.0, 0.95, 0.7]);
  addMesh(group, new THREE.BoxGeometry(0.09, 0.11, 0.045), boneMat, [0, -0.10, -0.05]);

  // Arms
  addMesh(group, new THREE.CylinderGeometry(0.02, 0.018, 0.31, 12), boneMat, [-0.26, 0.37, 0], [0, 0, -0.21]);
  addMesh(group, new THREE.CylinderGeometry(0.016, 0.014, 0.29, 12), boneMat, [-0.31, 0.10, 0.02], [0.14, 0, -0.14]);
  addMesh(group, new THREE.CylinderGeometry(0.02, 0.018, 0.31, 12), boneMat, [0.26, 0.37, 0], [0, 0, 0.21]);
  addMesh(group, new THREE.CylinderGeometry(0.016, 0.014, 0.29, 12), boneMat, [0.31, 0.10, 0.02], [0.14, 0, 0.14]);

  // Legs
  addMesh(group, new THREE.CylinderGeometry(0.028, 0.024, 0.40, 14), boneMat, [-0.11, -0.34, 0]);
  addMesh(group, new THREE.CylinderGeometry(0.022, 0.018, 0.36, 14), boneMat, [-0.11, -0.68, 0]);
  addMesh(group, new THREE.CylinderGeometry(0.028, 0.024, 0.40, 14), boneMat, [0.11, -0.34, 0]);
  addMesh(group, new THREE.CylinderGeometry(0.022, 0.018, 0.36, 14), boneMat, [0.11, -0.68, 0]);

  tagOrganTree(group, "Skeleton");
  return group;
}

export function buildFullHumanBody() {
  const root = new THREE.Group();

  // Translucent outer anatomical shell
  const shellGroup = new THREE.Group();
  shellGroup.name = "BodyOuterShell";
  const shellMat = makeMat(0x38bdf8, {
    roughness: 0.25,
    clearcoat: 0.7,
    transparent: true,
    opacity: 0.18,
    depthWrite: false
  });

  addMesh(shellGroup, new THREE.SphereGeometry(0.125, 24, 20), shellMat, [0, 0.78, 0], [0, 0, 0], [0.95, 1.15, 1.02]);
  addMesh(shellGroup, new THREE.CylinderGeometry(0.055, 0.06, 0.14, 16), shellMat, [0, 0.61, 0]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.18, 0.22, 12, 24), shellMat, [0, 0.34, 0], [0, 0, 0], [1.18, 1.0, 0.72]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.155, 0.16, 10, 22), shellMat, [0, 0.08, 0], [0, 0, 0], [1.12, 1.0, 0.72]);
  addMesh(shellGroup, new THREE.SphereGeometry(0.17, 22, 18), shellMat, [0, -0.10, 0], [0, 0, 0], [1.12, 0.62, 0.72]);

  // Arms & Legs shell
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.05, 0.22, 8, 14), shellMat, [-0.28, 0.36, 0], [0, 0, -0.21]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.042, 0.22, 8, 14), shellMat, [-0.33, 0.09, 0.03], [0.14, 0, -0.14]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.05, 0.22, 8, 14), shellMat, [0.28, 0.36, 0], [0, 0, 0.21]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.042, 0.22, 8, 14), shellMat, [0.33, 0.09, 0.03], [0.14, 0, 0.14]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.072, 0.26, 10, 16), shellMat, [-0.11, -0.34, 0]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.055, 0.26, 10, 16), shellMat, [-0.11, -0.68, 0]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.072, 0.26, 10, 16), shellMat, [0.11, -0.34, 0]);
  addMesh(shellGroup, new THREE.CapsuleGeometry(0.055, 0.26, 10, 16), shellMat, [0.11, -0.68, 0]);

  root.add(shellGroup);

  // Embedded Skeleton
  const skel = buildSkeleton(true);
  skel.userData.basePos = new THREE.Vector3(0, 0, 0);
  skel.userData.explodeOffset = new THREE.Vector3(0, 0, -0.38);
  root.add(skel);

  // Embedded Brain
  const brain = buildBrain();
  brain.position.set(0, 0.79, 0.01);
  brain.scale.setScalar(0.22);
  brain.userData.basePos = brain.position.clone();
  brain.userData.explodeOffset = new THREE.Vector3(0, 0.24, 0.18);
  root.add(brain);

  // Embedded Lungs
  const lungs = buildLungs();
  lungs.position.set(0, 0.36, 0.01);
  lungs.scale.setScalar(0.32);
  lungs.userData.basePos = lungs.position.clone();
  lungs.userData.explodeOffset = new THREE.Vector3(0, 0.08, 0.26);
  root.add(lungs);

  // Embedded Heart
  const heart = buildHeart();
  heart.position.set(0.038, 0.34, 0.058);
  heart.scale.setScalar(0.17);
  heart.userData.basePos = heart.position.clone();
  heart.userData.explodeOffset = new THREE.Vector3(0.14, 0.06, 0.45);
  root.add(heart);

  // Embedded Liver
  const liver = buildLiver();
  liver.position.set(-0.065, 0.17, 0.045);
  liver.scale.setScalar(0.22);
  liver.userData.basePos = liver.position.clone();
  liver.userData.explodeOffset = new THREE.Vector3(-0.28, 0, 0.32);
  root.add(liver);

  // Embedded Stomach
  const stomach = buildStomach();
  stomach.position.set(0.068, 0.15, 0.055);
  stomach.scale.setScalar(0.19);
  stomach.userData.basePos = stomach.position.clone();
  stomach.userData.explodeOffset = new THREE.Vector3(0.28, -0.02, 0.32);
  root.add(stomach);

  // Embedded Kidneys
  const kidneys = buildKidneys();
  kidneys.position.set(0, 0.08, -0.045);
  kidneys.scale.setScalar(0.20);
  kidneys.userData.basePos = kidneys.position.clone();
  kidneys.userData.explodeOffset = new THREE.Vector3(0, -0.10, -0.25);
  root.add(kidneys);

  root.userData.embeddedOrgans = [skel, brain, lungs, heart, liver, stomach, kidneys];
  return root;
}

export function createAnatomyModel(organId) {
  switch (organId) {
    case "FullBody":
      return buildFullHumanBody();
    case "Heart":
      return buildHeart();
    case "Brain":
      return buildBrain();
    case "Lungs":
      return buildLungs();
    case "Liver":
      return buildLiver();
    case "Kidneys":
      return buildKidneys();
    case "Stomach":
      return buildStomach();
    case "Skeleton":
      return buildSkeleton(false);
    default:
      return buildHeart();
  }
}
