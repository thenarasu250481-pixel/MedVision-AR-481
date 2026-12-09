import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import { ORGANS, QUIZ_QUESTIONS, getOrganById } from "./anatomy-data.js";
import { createAnatomyModel } from "./models3d.js";

/* ============================================================================
 * 1. VOICE NARRATION ENGINE (Web Speech API)
 * ========================================================================== */
class VoiceEngine {
  constructor() {
    this.isSpeaking = false;
    this.rate = 1.0;
    this.listeners = new Set();
  }

  onChange(cb) {
    this.listeners.add(cb);
  }

  emit() {
    this.listeners.forEach((cb) => cb(this.isSpeaking));
  }

  setRate(rate) {
    this.rate = Number(rate) || 1.0;
  }

  speak(text) {
    if (!("speechSynthesis" in window)) {
      alert("Web Speech API is not supported in this browser.");
      return;
    }
    this.stop();

    const utterance = new SpeechSynthesisUtterance(text);
    utterance.rate = this.rate;
    utterance.pitch = 1.0;

    const voices = window.speechSynthesis.getVoices();
    const preferred = voices.find((v) => /en/i.test(v.lang) && /natural|google|microsoft|aria|david|zira/i.test(v.name))
      || voices.find((v) => /en/i.test(v.lang));
    if (preferred) {
      utterance.voice = preferred;
    }

    utterance.onstart = () => {
      this.isSpeaking = true;
      this.emit();
    };
    utterance.onend = () => {
      this.isSpeaking = false;
      this.emit();
    };
    utterance.onerror = () => {
      this.isSpeaking = false;
      this.emit();
    };

    this.isSpeaking = true;
    this.emit();
    window.speechSynthesis.speak(utterance);
  }

  stop() {
    if ("speechSynthesis" in window) {
      window.speechSynthesis.cancel();
    }
    if (this.isSpeaking) {
      this.isSpeaking = false;
      this.emit();
    }
  }
}

/* ============================================================================
 * 2. THREE.JS INTERACTIVE ANATOMY STAGE
 * ========================================================================== */
class AnatomyStage {
  constructor(containerEl, options = {}) {
    this.container = containerEl;
    this.options = options;
    this.scene = new THREE.Scene();

    const width = containerEl.clientWidth || 640;
    const height = containerEl.clientHeight || 420;

    this.camera = new THREE.PerspectiveCamera(42, width / height, 0.05, 50);
    this.camera.position.set(0.35, 0.25, options.defaultDistance ?? 1.8);

    this.renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true, preserveDrawingBuffer: true });
    this.renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    this.renderer.setSize(width, height);
    this.renderer.toneMapping = THREE.ACESFilmicToneMapping;
    this.renderer.toneMappingExposure = 1.15;
    containerEl.appendChild(this.renderer.domElement);

    // 3-Point Medical Studio Lighting
    const ambient = new THREE.HemisphereLight(0xdbeafe, 0x0f172a, 0.9);
    this.scene.add(ambient);

    const keyLight = new THREE.DirectionalLight(0xffffff, 1.8);
    keyLight.position.set(2.4, 3.2, 3.0);
    this.scene.add(keyLight);

    const rimLight = new THREE.DirectionalLight(0x38bdf8, 0.95);
    rimLight.position.set(-2.6, 1.0, -2.4);
    this.scene.add(rimLight);

    const fillLight = new THREE.DirectionalLight(0x14f195, 0.45);
    fillLight.position.set(1.5, -2.0, 1.5);
    this.scene.add(fillLight);

    // OrbitControls
    this.controls = new OrbitControls(this.camera, this.renderer.domElement);
    this.controls.enableDamping = true;
    this.controls.dampingFactor = 0.07;
    this.controls.autoRotate = options.autoRotate ?? true;
    this.controls.autoRotateSpeed = 1.4;
    this.controls.minDistance = 0.7;
    this.controls.maxDistance = 4.6;

    this.modelAnchor = new THREE.Group();
    this.scene.add(this.modelAnchor);

    this.currentModel = null;
    this.currentOrganId = null;
    this.shellVisible = true;
    this.exploded = false;
    this.explodeProgress = 0;
    this.wireframe = false;
    this.highlightedOrganId = null;

    this.raycaster = new THREE.Raycaster();
    this.pointerDownPos = { x: 0, y: 0 };

    if (options.onOrganClick) {
      this.renderer.domElement.addEventListener("pointerdown", (e) => {
        this.pointerDownPos = { x: e.clientX, y: e.clientY };
      });
      this.renderer.domElement.addEventListener("pointerup", (e) => {
        const dist = Math.hypot(e.clientX - this.pointerDownPos.x, e.clientY - this.pointerDownPos.y);
        if (dist < 6) {
          this.handleRaycast(e);
        }
      });
    }

    this.resizeObserver = new ResizeObserver(() => this.resize());
    this.resizeObserver.observe(containerEl);

    this.clock = new THREE.Clock();
    this.animate();
  }

  resize() {
    const w = this.container.clientWidth;
    const h = this.container.clientHeight;
    if (w > 0 && h > 0) {
      this.camera.aspect = w / h;
      this.camera.updateProjectionMatrix();
      this.renderer.setSize(w, h);
    }
  }

  loadOrgan(organId) {
    this.currentOrganId = organId;
    if (this.currentModel) {
      this.modelAnchor.remove(this.currentModel);
    }

    this.currentModel = createAnatomyModel(organId);
    if (organId === "FullBody" || organId === "Skeleton") {
      this.currentModel.scale.setScalar(0.95);
      this.camera.position.set(0.45, 0.25, 2.35);
    } else {
      this.currentModel.scale.setScalar(1.45);
      this.camera.position.set(0.32, 0.20, 1.60);
    }

    this.controls.target.set(0, 0, 0);
    this.controls.update();
    this.modelAnchor.add(this.currentModel);
    this.applyShellVisibility();
    this.applyWireframe();
  }

  resetCamera() {
    this.controls.target.set(0, 0, 0);
    if (this.currentOrganId === "FullBody" || this.currentOrganId === "Skeleton") {
      this.camera.position.set(0.45, 0.25, 2.35);
    } else {
      this.camera.position.set(0.32, 0.20, 1.60);
    }
    this.controls.update();
  }

  setShellVisible(visible) {
    this.shellVisible = visible;
    this.applyShellVisibility();
  }

  applyShellVisibility() {
    if (!this.currentModel) return;
    const shell = this.currentModel.getObjectByName("BodyOuterShell");
    if (shell) shell.visible = this.shellVisible;
  }

  setExploded(exploded) {
    this.exploded = exploded;
  }

  setWireframe(enabled) {
    this.wireframe = enabled;
    this.applyWireframe();
  }

  applyWireframe() {
    if (!this.currentModel) return;
    this.currentModel.traverse((child) => {
      if (child.isMesh && child.material && child.parent?.name !== "BodyOuterShell") {
        child.material.wireframe = this.wireframe;
      }
    });
  }

  highlightOrgan(organId) {
    this.highlightedOrganId = organId;
    if (!this.currentModel) return;
    this.currentModel.traverse((child) => {
      if (child.isMesh && child.material && child.userData.organId) {
        if (!child.userData.origEmissive) {
          child.userData.origEmissive = child.material.emissive.clone();
        }
        const match = organId !== "FullBody" && child.userData.organId === organId;
        child.material.emissive.setHex(match ? 0x006688 : 0x000000);
        child.material.emissiveIntensity = match ? 0.85 : 0.0;
      }
    });
  }

  handleRaycast(event) {
    if (!this.currentModel) return;
    const rect = this.renderer.domElement.getBoundingClientRect();
    const mouse = new THREE.Vector2(
      ((event.clientX - rect.left) / rect.width) * 2 - 1,
      -((event.clientY - rect.top) / rect.height) * 2 + 1
    );
    this.raycaster.setFromCamera(mouse, this.camera);
    const hits = this.raycaster.intersectObjects(this.currentModel.children, true);
    const hit = hits.find((h) => h.object?.userData?.organId);
    if (hit && this.options.onOrganClick) {
      this.options.onOrganClick(hit.object.userData.organId);
    }
  }

  rotateBy(yawDelta, pitchDelta) {
    const offset = this.camera.position.clone().sub(this.controls.target);
    const sph = new THREE.Spherical().setFromVector3(offset);
    sph.theta += yawDelta;
    sph.phi = Math.max(0.25, Math.min(Math.PI - 0.25, sph.phi + pitchDelta));
    offset.setFromSpherical(sph);
    this.camera.position.copy(this.controls.target).add(offset);
    this.controls.update();
  }

  zoomBy(scaleFactor) {
    const offset = this.camera.position.clone().sub(this.controls.target);
    const nextLen = THREE.MathUtils.clamp(offset.length() * scaleFactor, 0.7, 4.6);
    offset.setLength(nextLen);
    this.camera.position.copy(this.controls.target).add(offset);
    this.controls.update();
  }

  panBy(dx, dy) {
    const right = new THREE.Vector3().setFromMatrixColumn(this.camera.matrix, 0).multiplyScalar(dx);
    const up = new THREE.Vector3().setFromMatrixColumn(this.camera.matrix, 1).multiplyScalar(dy);
    const move = right.add(up);
    this.camera.position.add(move);
    this.controls.target.add(move);
    this.controls.update();
  }

  animate() {
    requestAnimationFrame(() => this.animate());
    const t = this.clock.getElapsedTime();

    if (this.currentModel) {
      // Physiological motions for standalone and embedded organs
      this.currentModel.traverse((node) => {
        if (node.userData.motion === "heartbeat") {
          const cycle = (t * 1.2) % 1;
          const beat =
            Math.exp(-Math.pow((cycle - 0.15) * 14, 2)) * 0.065 +
            Math.exp(-Math.pow((cycle - 0.34) * 16, 2)) * 0.038;
          const base = node.userData.baseScale ?? (node.userData.baseScale = node.scale.clone());
          node.scale.copy(base).multiplyScalar(1 + beat);
        } else if (node.userData.motion === "breathing") {
          const breath = (Math.sin(t * 1.8) * 0.5 + 0.5) * 0.05;
          const base = node.userData.baseScale ?? (node.userData.baseScale = node.scale.clone());
          node.scale.set(base.x * (1 + breath), base.y * (1 + breath * 0.5), base.z * (1 + breath));
        }
      });

      // Smooth Exploded View interpolation on FullBody
      if (this.currentModel.userData.embeddedOrgans) {
        const target = this.exploded ? 1 : 0;
        this.explodeProgress += (target - this.explodeProgress) * 0.09;
        for (const org of this.currentModel.userData.embeddedOrgans) {
          if (org.userData.basePos && org.userData.explodeOffset) {
            org.position
              .copy(org.userData.basePos)
              .addScaledVector(org.userData.explodeOffset, this.explodeProgress);
          }
        }
      }
    }

    this.controls.update();
    this.renderer.render(this.scene, this.camera);
  }
}

/* ============================================================================
 * 3. LAPTOP WEBCAM AR STUDIO
 * ========================================================================== */
class ARStudio {
  constructor(canvasContainer, videoEl, simBackdropEl, reticleEl, onStatus) {
    this.container = canvasContainer;
    this.videoEl = videoEl;
    this.simBackdrop = simBackdropEl;
    this.reticleEl = reticleEl;
    this.onStatus = onStatus;

    this.scene = new THREE.Scene();
    const w = canvasContainer.clientWidth || 800;
    const h = canvasContainer.clientHeight || 540;
    this.camera = new THREE.PerspectiveCamera(45, w / h, 0.05, 50);
    this.camera.position.set(0, 0.3, 2.4);

    this.renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true, preserveDrawingBuffer: true });
    this.renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    this.renderer.setSize(w, h);
    canvasContainer.appendChild(this.renderer.domElement);

    this.scene.add(new THREE.HemisphereLight(0xffffff, 0x1e293b, 1.05));
    const dir = new THREE.DirectionalLight(0xffffff, 1.8);
    dir.position.set(2, 3.5, 3);
    this.scene.add(dir);
    const rim = new THREE.DirectionalLight(0x00d2ff, 0.9);
    rim.position.set(-2, 1, -2);
    this.scene.add(rim);

    this.placedRoot = new THREE.Group();
    this.placedRoot.visible = false;
    this.scene.add(this.placedRoot);

    this.currentModel = null;
    this.organId = "Heart";
    this.isPlaced = false;
    this.scale = 1.0;
    this.elevation = 0.0;
    this.camStream = null;
    this.isDragging = false;
    this.lastX = 0;

    this.bindPointerInteractions();
    new ResizeObserver(() => this.resize()).observe(canvasContainer);
    this.clock = new THREE.Clock();
    this.animate();
  }

  resize() {
    const w = this.container.clientWidth;
    const h = this.container.clientHeight;
    if (w > 0 && h > 0) {
      this.camera.aspect = w / h;
      this.camera.updateProjectionMatrix();
      this.renderer.setSize(w, h);
    }
  }

  async startWebcam() {
    try {
      if (!navigator.mediaDevices?.getUserMedia) {
        throw new Error("Webcam API not available in this context.");
      }
      this.camStream = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: "environment", width: { ideal: 1280 }, height: { ideal: 720 } },
        audio: false
      });
      this.videoEl.srcObject = this.camStream;
      this.videoEl.style.display = "block";
      this.simBackdrop.style.display = "none";
      document.getElementById("ar-live-dot").classList.add("cam-on");
      this.onStatus("Webcam AR active! Click anywhere on the camera feed to place the 3D organ.");
    } catch (err) {
      this.enableDeskBackdrop();
      this.onStatus(`Webcam unavailable (${err.message}). Switched to Desk Backdrop AR mode â€” click to place!`);
    }
  }

  stopWebcam() {
    if (this.camStream) {
      this.camStream.getTracks().forEach((t) => t.stop());
      this.camStream = null;
      this.videoEl.srcObject = null;
    }
    document.getElementById("ar-live-dot").classList.remove("cam-on");
  }

  enableDeskBackdrop() {
    this.stopWebcam();
    this.videoEl.style.display = "none";
    this.simBackdrop.style.display = "block";
    this.onStatus("Desk Backdrop AR mode active. Click anywhere on the grid surface to place the 3D organ.");
  }

  setOrgan(organId) {
    this.organId = organId;
    if (this.isPlaced) {
      this.spawnOrganMesh();
    }
    const org = getOrganById(organId);
    document.getElementById("ar-title").textContent = `AR Camera â€” ${org.name}`;
  }

  spawnOrganMesh() {
    if (this.currentModel) {
      this.placedRoot.remove(this.currentModel);
    }
    this.currentModel = createAnatomyModel(this.organId);
    const baseScale = this.organId === "FullBody" || this.organId === "Skeleton" ? 0.82 : 1.22;
    this.currentModel.scale.setScalar(baseScale);
    this.placedRoot.add(this.currentModel);
    this.applyTransform();
  }

  placeAtScreenPoint(clientX, clientY) {
    const rect = this.renderer.domElement.getBoundingClientRect();
    const ndcX = ((clientX - rect.left) / rect.width) * 2 - 1;
    const ndcY = -((clientY - rect.top) / rect.height) * 2 + 1;

    const ray = new THREE.Raycaster();
    ray.setFromCamera(new THREE.Vector2(ndcX, ndcY), this.camera);
    const hitPoint = new THREE.Vector3();
    const virtualPlane = new THREE.Plane(new THREE.Vector3(0, 0, 1), 0);
    ray.ray.intersectPlane(virtualPlane, hitPoint);

    this.basePos = new THREE.Vector3(
      THREE.MathUtils.clamp(hitPoint.x, -1.35, 1.35),
      THREE.MathUtils.clamp(hitPoint.y, -0.65, 0.75),
      0
    );

    if (!this.isPlaced) {
      this.isPlaced = true;
      this.placedRoot.visible = true;
      this.reticleEl.style.display = "none";
      this.spawnOrganMesh();
    } else {
      this.applyTransform();
    }

    const org = getOrganById(this.organId);
    this.onStatus(`${org.name} placed in AR! Drag to rotate, scroll or use sliders to scale and elevate.`);
  }

  resetPlacement() {
    this.isPlaced = false;
    this.placedRoot.visible = false;
    this.reticleEl.style.display = "flex";
    this.onStatus("Placement cleared. Click anywhere on the AR view to place the 3D organ.");
  }

  setScale(val) {
    this.scale = Number(val);
    this.applyTransform();
  }

  setElevation(val) {
    this.elevation = Number(val);
    this.applyTransform();
  }

  rotateBy(deg) {
    this.placedRoot.rotation.y += THREE.MathUtils.degToRad(deg);
  }

  applyTransform() {
    if (!this.basePos) {
      this.basePos = new THREE.Vector3(0, -0.05, 0);
    }
    this.placedRoot.position.set(this.basePos.x, this.basePos.y + this.elevation, this.basePos.z);
    this.placedRoot.scale.setScalar(this.scale);
  }

  bindPointerInteractions() {
    const el = this.renderer.domElement;
    let downPos = { x: 0, y: 0 };

    el.addEventListener("pointerdown", (e) => {
      this.isDragging = true;
      this.lastX = e.clientX;
      downPos = { x: e.clientX, y: e.clientY };
    });

    el.addEventListener("pointermove", (e) => {
      if (!this.isPlaced) {
        const rect = el.getBoundingClientRect();
        this.reticleEl.style.left = `${e.clientX - rect.left}px`;
        this.reticleEl.style.top = `${e.clientY - rect.top}px`;
      } else if (this.isDragging) {
        const dx = e.clientX - this.lastX;
        this.lastX = e.clientX;
        this.placedRoot.rotation.y += dx * 0.012;
      }
    });

    el.addEventListener("pointerup", (e) => {
      this.isDragging = false;
      const moved = Math.hypot(e.clientX - downPos.x, e.clientY - downPos.y);
      if (moved < 6) {
        this.placeAtScreenPoint(e.clientX, e.clientY);
      }
    });

    el.addEventListener(
      "wheel",
      (e) => {
        if (!this.isPlaced) return;
        e.preventDefault();
        this.scale = THREE.MathUtils.clamp(this.scale - e.deltaY * 0.001, 0.4, 2.4);
        document.getElementById("ar-scale-slider").value = this.scale.toFixed(2);
        this.applyTransform();
      },
      { passive: false }
    );
  }

  captureSnapshot() {
    const w = this.renderer.domElement.width;
    const h = this.renderer.domElement.height;
    const out = document.createElement("canvas");
    out.width = w;
    out.height = h;
    const ctx = out.getContext("2d");

    if (this.camStream && this.videoEl.readyState >= 2) {
      ctx.drawImage(this.videoEl, 0, 0, w, h);
    } else {
      ctx.fillStyle = "#091322";
      ctx.fillRect(0, 0, w, h);
    }

    this.renderer.render(this.scene, this.camera);
    ctx.drawImage(this.renderer.domElement, 0, 0, w, h);

    const link = document.createElement("a");
    link.download = `AR-Anatomy-${this.organId}.png`;
    link.href = out.toDataURL("image/png");
    link.click();
  }

  animate() {
    requestAnimationFrame(() => this.animate());
    const t = this.clock.getElapsedTime();

    if (this.currentModel && this.isPlaced) {
      this.currentModel.traverse((node) => {
        if (node.userData.motion === "heartbeat") {
          const cycle = (t * 1.2) % 1;
          const beat = Math.exp(-Math.pow((cycle - 0.15) * 14, 2)) * 0.065;
          const base = node.userData.baseScale ?? (node.userData.baseScale = node.scale.clone());
          node.scale.copy(base).multiplyScalar(1 + beat);
        } else if (node.userData.motion === "breathing") {
          const breath = (Math.sin(t * 1.8) * 0.5 + 0.5) * 0.045;
          const base = node.userData.baseScale ?? (node.userData.baseScale = node.scale.clone());
          node.scale.set(base.x * (1 + breath), base.y * (1 + breath * 0.5), base.z * (1 + breath));
        }
      });
    }

    this.renderer.render(this.scene, this.camera);
  }
}

/* ============================================================================
 * 4. APPLICATION CONTROLLER
 * ========================================================================== */
const voice = new VoiceEngine();
let selectedOrganId = "Heart";
let dashboardOrganId = "FullBody";
let activeScreen = "home";
let activeSystemFilter = "All";

// Stages (lazy-initialized when screen is shown)
let homeStage = null;
let dashStage = null;
let viewerStage = null;
let arStudio = null;

// Quiz State
let quizQuestions = [...QUIZ_QUESTIONS];
let quizIndex = 0;
let quizScore = 0;
let quizStreak = 0;
let quizBestStreak = 0;
let quizAnswered = false;
let quizTopic = "All";

function navigate(screenName) {
  activeScreen = screenName;

  document.querySelectorAll(".screen").forEach((el) => el.classList.remove("active"));
  document.getElementById(`screen-${screenName}`).classList.add("active");

  document.querySelectorAll(".nav-pill").forEach((btn) => {
    btn.classList.toggle("active", btn.dataset.nav === screenName);
  });

  if (screenName !== "ar" && arStudio) {
    arStudio.stopWebcam();
  }

  if (screenName === "home") {
    initHomePreview();
    updateHomeBestScore();
  } else if (screenName === "dashboard") {
    initDashboard();
  } else if (screenName === "viewer") {
    initViewer();
  } else if (screenName === "ar") {
    initAR();
  } else if (screenName === "info") {
    renderInfoPage();
  } else if (screenName === "quiz") {
    renderQuizTopicPills();
    if (!quizQuestions.length) startQuiz("All");
  }
}

function initHomePreview() {
  if (!homeStage) {
    homeStage = new AnatomyStage(document.getElementById("home-preview-canvas"), {
      defaultDistance: 2.35,
      autoRotate: true
    });
    homeStage.loadOrgan("FullBody");
  }
  homeStage.resize();
}

function updateHomeBestScore() {
  const best = localStorage.getItem("anatomy_best_quiz_pct");
  const el = document.getElementById("home-best-quiz");
  el.textContent = best ? `${best}% Best` : "14 Qs";
}

function renderHomeOrganGrid() {
  const grid = document.getElementById("home-organ-grid");
  grid.innerHTML = ORGANS.map(
    (o) => `
    <div class="quick-organ-card" data-open-organ="${o.id}">
      <div class="organ-dot-row">
        <span class="mini-tag">${o.system}</span>
        <span class="organ-swatch" style="background:${o.color}"></span>
      </div>
      <h3>${o.name}</h3>
      <p class="muted-text">${o.tagline}</p>
    </div>
  `
  ).join("");

  grid.querySelectorAll("[data-open-organ]").forEach((card) => {
    card.addEventListener("click", () => {
      selectedOrganId = card.dataset.openOrgan;
      navigate("viewer");
    });
  });
}

/* ---------------- DASHBOARD ---------------- */
function initDashboard() {
  if (!dashStage) {
    dashStage = new AnatomyStage(document.getElementById("dashboard-canvas"), {
      defaultDistance: 2.35,
      autoRotate: false,
      onOrganClick: (organId) => {
        selectDashboardOrgan(organId);
      }
    });
    dashStage.loadOrgan("FullBody");
    renderDashboardPills();
  }
  dashStage.resize();
  selectDashboardOrgan(dashboardOrganId);
}

function renderDashboardPills() {
  const container = document.getElementById("dash-organ-pills");
  container.innerHTML = ORGANS.map(
    (o) => `<button class="btn-chip ${o.id === dashboardOrganId ? "active" : ""}" data-dash-org="${o.id}">${o.name}</button>`
  ).join("");

  container.querySelectorAll("[data-dash-org]").forEach((btn) => {
    btn.addEventListener("click", () => selectDashboardOrgan(btn.dataset.dashOrg));
  });
}

function selectDashboardOrgan(organId) {
  dashboardOrganId = organId;
  selectedOrganId = organId;
  const org = getOrganById(organId);

  document.getElementById("dash-organ-system").textContent = org.system.toUpperCase();
  document.getElementById("dash-organ-name").textContent = org.name;
  document.getElementById("dash-organ-latin").textContent = org.latin;
  document.getElementById("dash-organ-summary").textContent = org.functionSummary;

  document.querySelectorAll("[data-dash-org]").forEach((btn) => {
    btn.classList.toggle("active", btn.dataset.dashOrg === organId);
  });

  if (dashStage) {
    dashStage.highlightOrgan(organId);
  }
}

/* ---------------- ORGAN LIBRARY ---------------- */
function renderOrganLibrary() {
  const systems = ["All", ...new Set(ORGANS.map((o) => o.system))];
  const filterBar = document.getElementById("system-filter-bar");
  filterBar.innerHTML = systems
    .map((sys) => `<button class="btn-chip ${sys === activeSystemFilter ? "active" : ""}" data-sys="${sys}">${sys}</button>`)
    .join("");

  filterBar.querySelectorAll("[data-sys]").forEach((btn) => {
    btn.addEventListener("click", () => {
      activeSystemFilter = btn.dataset.sys;
      renderOrganLibrary();
    });
  });

  const query = (document.getElementById("organ-search-input").value || "").trim().toLowerCase();
  const filtered = ORGANS.filter((o) => {
    const matchesSys = activeSystemFilter === "All" || o.system === activeSystemFilter;
    const matchesSearch =
      !query ||
      o.name.toLowerCase().includes(query) ||
      o.latin.toLowerCase().includes(query) ||
      o.system.toLowerCase().includes(query);
    return matchesSys && matchesSearch;
  });

  const grid = document.getElementById("organ-library-grid");
  grid.innerHTML = filtered
    .map(
      (o) => `
    <article class="glass-card library-card">
      <div class="library-card-head">
        <div class="library-swatch" style="background:${o.color}"></div>
        <div>
          <span class="mini-tag">${o.system}</span>
          <h3>${o.name}</h3>
          <div class="muted-text">${o.latin}</div>
        </div>
      </div>
      <p class="muted-text">${o.tagline}</p>
      <div class="library-card-actions">
        <button class="btn-primary" data-lib-3d="${o.id}">3D View</button>
        <button class="btn-secondary" data-lib-ar="${o.id}">AR</button>
        <button class="btn-outline" data-lib-info="${o.id}">Info</button>
      </div>
    </article>`
    )
    .join("");

  grid.querySelectorAll("[data-lib-3d]").forEach((b) =>
    b.addEventListener("click", () => {
      selectedOrganId = b.dataset.lib3d;
      navigate("viewer");
    })
  );
  grid.querySelectorAll("[data-lib-ar]").forEach((b) =>
    b.addEventListener("click", () => {
      selectedOrganId = b.dataset.libAr;
      navigate("ar");
    })
  );
  grid.querySelectorAll("[data-lib-info]").forEach((b) =>
    b.addEventListener("click", () => {
      selectedOrganId = b.dataset.libInfo;
      navigate("info");
    })
  );
}

/* ---------------- 3D VIEWER ---------------- */
function initViewer() {
  if (!viewerStage) {
    viewerStage = new AnatomyStage(document.getElementById("viewer-canvas"), {
      defaultDistance: 1.65,
      autoRotate: true
    });
  }
  viewerStage.resize();
  loadViewerOrgan(selectedOrganId);
}

function loadViewerOrgan(organId) {
  selectedOrganId = organId;
  const org = getOrganById(organId);
  document.getElementById("viewer-organ-select").value = organId;
  document.getElementById("viewer-system-tag").textContent = org.system.toUpperCase();
  document.getElementById("viewer-title").innerHTML = `${org.name} <span class="latin-inline">(${org.latin})</span>`;
  document.getElementById("viewer-function").textContent = org.functionSummary;
  document.getElementById("viewer-structure").textContent = org.structureDetails;
  document.getElementById("viewer-shell-btn").classList.toggle("hidden", organId !== "FullBody");

  if (viewerStage) {
    viewerStage.loadOrgan(organId);
  }
}

/* ---------------- AR WEBCAM ---------------- */
function initAR() {
  if (!arStudio) {
    arStudio = new ARStudio(
      document.getElementById("ar-canvas"),
      document.getElementById("ar-video"),
      document.getElementById("ar-sim-backdrop"),
      document.getElementById("ar-reticle"),
      (msg) => {
        document.getElementById("ar-status-text").textContent = msg;
      }
    );
    renderAROrganStrip();
  }
  arStudio.resize();
  arStudio.setOrgan(selectedOrganId);
  highlightARStrip();
}

function renderAROrganStrip() {
  const strip = document.getElementById("ar-organ-strip");
  strip.innerHTML = ORGANS.map(
    (o) => `<button class="btn-chip" data-ar-org="${o.id}">${o.name}</button>`
  ).join("");
  strip.querySelectorAll("[data-ar-org]").forEach((btn) => {
    btn.addEventListener("click", () => {
      selectedOrganId = btn.dataset.arOrg;
      arStudio.setOrgan(selectedOrganId);
      highlightARStrip();
    });
  });
}

function highlightARStrip() {
  document.querySelectorAll("[data-ar-org]").forEach((btn) => {
    btn.classList.toggle("active", btn.dataset.arOrg === selectedOrganId);
  });
}

/* ---------------- ORGAN INFO ---------------- */
function renderInfoPage() {
  const org = getOrganById(selectedOrganId);
  document.getElementById("info-organ-select").value = org.id;
  document.getElementById("info-system-badge").textContent = `${org.system.toUpperCase()} SYSTEM`;
  document.getElementById("info-organ-title").textContent = org.name;
  document.getElementById("info-latin-name").textContent = `Anatomical Name: ${org.latin}`;
  document.getElementById("info-voice-script").textContent = org.voiceScript;
  document.getElementById("info-function-text").textContent = org.functionSummary;
  document.getElementById("info-structure-text").textContent = org.structureDetails;
  document.getElementById("info-description-text").textContent = org.description;
  document.getElementById("info-facts-list").innerHTML = org.facts.map((f) => `<li>${f}</li>`).join("");
}

/* ---------------- QUIZ MODULE ---------------- */
function renderQuizTopicPills() {
  const topics = ["All", "Heart", "Brain", "Lungs", "Liver", "Kidneys", "Stomach", "Skeleton"];
  const bar = document.getElementById("quiz-topic-pills");
  bar.innerHTML = topics
    .map((t) => `<button class="btn-chip ${t === quizTopic ? "active" : ""}" data-qtopic="${t}">${t === "All" ? "All Organs" : t}</button>`)
    .join("");
  bar.querySelectorAll("[data-qtopic]").forEach((btn) => {
    btn.addEventListener("click", () => startQuiz(btn.dataset.qtopic));
  });
}

function startQuiz(topic = "All") {
  quizTopic = topic;
  quizQuestions = topic === "All" ? [...QUIZ_QUESTIONS] : QUIZ_QUESTIONS.filter((q) => q.organId === topic);
  quizIndex = 0;
  quizScore = 0;
  quizStreak = 0;
  quizBestStreak = 0;

  document.getElementById("quiz-active-card").classList.remove("hidden");
  document.getElementById("quiz-summary-card").classList.add("hidden");
  renderQuizTopicPills();
  showQuizQuestion();
}

function showQuizQuestion() {
  const q = quizQuestions[quizIndex];
  quizAnswered = false;

  document.getElementById("quiz-progress").textContent = `Question ${quizIndex + 1} / ${quizQuestions.length}`;
  document.getElementById("quiz-score-badge").textContent = `Score: ${quizScore}`;
  document.getElementById("quiz-streak-badge").textContent = `Streak: ${quizStreak}`;
  document.getElementById("quiz-category-label").textContent = `${q.organId.toUpperCase()} â€¢ ${q.difficulty.toUpperCase()}`;
  document.getElementById("quiz-question-text").textContent = q.question;

  const feedback = document.getElementById("quiz-feedback");
  feedback.classList.add("hidden");
  document.getElementById("quiz-next-btn").disabled = true;

  const optsEl = document.getElementById("quiz-options");
  optsEl.innerHTML = q.options
    .map((opt, idx) => `<button class="quiz-option-btn" data-opt="${idx}">${String.fromCharCode(65 + idx)}. ${opt}</button>`)
    .join("");

  optsEl.querySelectorAll("[data-opt]").forEach((btn) => {
    btn.addEventListener("click", () => selectQuizAnswer(Number(btn.dataset.opt)));
  });
}

function selectQuizAnswer(idx) {
  if (quizAnswered) return;
  quizAnswered = true;

  const q = quizQuestions[quizIndex];
  const isCorrect = idx === q.correctIndex;
  if (isCorrect) {
    quizScore++;
    quizStreak++;
    quizBestStreak = Math.max(quizBestStreak, quizStreak);
  } else {
    quizStreak = 0;
  }

  document.querySelectorAll(".quiz-option-btn").forEach((btn, i) => {
    btn.disabled = true;
    if (i === q.correctIndex) btn.classList.add("correct");
    else if (i === idx && !isCorrect) btn.classList.add("wrong");
  });

  document.getElementById("quiz-score-badge").textContent = `Score: ${quizScore}`;
  document.getElementById("quiz-streak-badge").textContent = `Streak: ${quizStreak}`;

  const fb = document.getElementById("quiz-feedback");
  fb.classList.remove("hidden");
  fb.textContent = (isCorrect ? "Correct! " : "Not quite. ") + q.explanation;
  fb.style.color = isCorrect ? "var(--teal)" : "var(--text-primary)";

  document.getElementById("quiz-next-btn").disabled = false;
}

function advanceQuiz() {
  quizIndex++;
  if (quizIndex >= quizQuestions.length) {
    const pct = Math.round((quizScore / quizQuestions.length) * 100);
    const prevBest = Number(localStorage.getItem("anatomy_best_quiz_pct") || 0);
    if (pct > prevBest) localStorage.setItem("anatomy_best_quiz_pct", String(pct));

    document.getElementById("quiz-active-card").classList.add("hidden");
    document.getElementById("quiz-summary-card").classList.remove("hidden");
    document.getElementById("quiz-summary-score").textContent = `${quizScore} / ${quizQuestions.length} (${pct}%)`;
    document.getElementById("quiz-summary-msg").textContent =
      pct >= 80
        ? `Outstanding anatomical mastery! Best streak: ${quizBestStreak}. Ready for engineering project viva!`
        : `Good effort! Best streak: ${quizBestStreak}. Review the 3D models & voice guides to boost your score.`;
    voice.speak(`Quiz complete. You scored ${quizScore} out of ${quizQuestions.length}, or ${pct} percent.`);
  } else {
    showQuizQuestion();
  }
}

/* ============================================================================
 * 5. EVENT WIRING & BOOTSTRAP
 * ========================================================================== */
function populateOrganSelects() {
  const opts = ORGANS.map((o) => `<option value="${o.id}">${o.name} (${o.latin})</option>`).join("");
  document.getElementById("viewer-organ-select").innerHTML = opts;
  document.getElementById("info-organ-select").innerHTML = opts;
}

function bindEvents() {
  // Navigation
  document.querySelectorAll("[data-nav]").forEach((el) => {
    el.addEventListener("click", () => navigate(el.dataset.nav));
  });

  // Search
  document.getElementById("organ-search-input").addEventListener("input", renderOrganLibrary);

  // Dashboard buttons
  document.getElementById("dash-toggle-shell").addEventListener("click", (e) => {
    const next = !dashStage.shellVisible;
    dashStage.setShellVisible(next);
    e.currentTarget.classList.toggle("active", next);
  });
  document.getElementById("dash-toggle-explode").addEventListener("click", (e) => {
    const next = !dashStage.exploded;
    dashStage.setExploded(next);
    e.currentTarget.classList.toggle("active", next);
  });
  document.getElementById("dash-reset-cam").addEventListener("click", () => dashStage.resetCamera());
  document.getElementById("dash-open-3d").addEventListener("click", () => navigate("viewer"));
  document.getElementById("dash-open-ar").addEventListener("click", () => navigate("ar"));
  document.getElementById("dash-info-btn").addEventListener("click", () => navigate("info"));
  document.getElementById("dash-voice-btn").addEventListener("click", () => {
    const org = getOrganById(dashboardOrganId);
    voice.isSpeaking ? voice.stop() : voice.speak(org.voiceScript);
  });

  // 3D Viewer controls
  document.getElementById("viewer-organ-select").addEventListener("change", (e) => loadViewerOrgan(e.target.value));
  document.getElementById("viewer-autospin").addEventListener("click", (e) => {
    const next = !viewerStage.controls.autoRotate;
    viewerStage.controls.autoRotate = next;
    e.currentTarget.classList.toggle("active", next);
    e.currentTarget.textContent = next ? "Auto-Spin: ON" : "Auto-Spin: OFF";
  });
  document.getElementById("viewer-wireframe").addEventListener("click", (e) => {
    const next = !viewerStage.wireframe;
    viewerStage.setWireframe(next);
    e.currentTarget.classList.toggle("active", next);
  });
  document.getElementById("viewer-shell-btn").addEventListener("click", (e) => {
    const next = !viewerStage.shellVisible;
    viewerStage.setShellVisible(next);
    e.currentTarget.classList.toggle("active", next);
  });
  document.getElementById("viewer-reset").addEventListener("click", () => viewerStage.resetCamera());

  document.getElementById("v-rot-left").addEventListener("click", () => viewerStage.rotateBy(-0.4, 0));
  document.getElementById("v-rot-right").addEventListener("click", () => viewerStage.rotateBy(0.4, 0));
  document.getElementById("v-rot-up").addEventListener("click", () => viewerStage.rotateBy(0, -0.25));
  document.getElementById("v-rot-down").addEventListener("click", () => viewerStage.rotateBy(0, 0.25));
  document.getElementById("v-zoom-in").addEventListener("click", () => viewerStage.zoomBy(0.82));
  document.getElementById("v-zoom-out").addEventListener("click", () => viewerStage.zoomBy(1.2));
  document.getElementById("v-pan-left").addEventListener("click", () => viewerStage.panBy(-0.14, 0));
  document.getElementById("v-pan-right").addEventListener("click", () => viewerStage.panBy(0.14, 0));
  document.getElementById("v-pan-up").addEventListener("click", () => viewerStage.panBy(0, 0.14));
  document.getElementById("v-pan-down").addEventListener("click", () => viewerStage.panBy(0, -0.14));

  document.getElementById("viewer-voice-play").addEventListener("click", () => {
    const org = getOrganById(selectedOrganId);
    voice.isSpeaking ? voice.stop() : voice.speak(org.voiceScript);
  });
  document.getElementById("viewer-voice-rate").addEventListener("change", (e) => voice.setRate(e.target.value));
  document.getElementById("viewer-go-ar").addEventListener("click", () => navigate("ar"));
  document.getElementById("viewer-go-info").addEventListener("click", () => navigate("info"));
  document.getElementById("viewer-go-quiz").addEventListener("click", () => {
    navigate("quiz");
    startQuiz(selectedOrganId === "FullBody" ? "All" : selectedOrganId);
  });

  // AR Controls
  document.getElementById("ar-start-cam").addEventListener("click", () => arStudio.startWebcam());
  document.getElementById("ar-sim-mode").addEventListener("click", () => arStudio.enableDeskBackdrop());
  document.getElementById("ar-snapshot").addEventListener("click", () => arStudio.captureSnapshot());
  document.getElementById("ar-scale-slider").addEventListener("input", (e) => arStudio.setScale(e.target.value));
  document.getElementById("ar-elev-slider").addEventListener("input", (e) => arStudio.setElevation(e.target.value));
  document.getElementById("ar-rot-l").addEventListener("click", () => arStudio.rotateBy(-30));
  document.getElementById("ar-rot-r").addEventListener("click", () => arStudio.rotateBy(30));
  document.getElementById("ar-reset-place").addEventListener("click", () => arStudio.resetPlacement());
  document.getElementById("ar-voice-btn").addEventListener("click", () => {
    const org = getOrganById(selectedOrganId);
    voice.isSpeaking ? voice.stop() : voice.speak(org.voiceScript);
  });

  // Info Page
  document.getElementById("info-organ-select").addEventListener("change", (e) => {
    selectedOrganId = e.target.value;
    renderInfoPage();
  });
  document.getElementById("info-open-3d").addEventListener("click", () => navigate("viewer"));
  document.getElementById("info-open-ar").addEventListener("click", () => navigate("ar"));
  document.getElementById("info-voice-toggle").addEventListener("click", () => {
    const org = getOrganById(selectedOrganId);
    voice.isSpeaking ? voice.stop() : voice.speak(org.voiceScript);
  });
  document.querySelectorAll(".speed-btn").forEach((btn) => {
    btn.addEventListener("click", () => {
      document.querySelectorAll(".speed-btn").forEach((b) => b.classList.remove("active"));
      btn.classList.add("active");
      voice.setRate(btn.dataset.rate);
    });
  });

  // Quiz
  document.getElementById("quiz-next-btn").addEventListener("click", advanceQuiz);
  document.getElementById("quiz-speak-btn").addEventListener("click", () => {
    if (quizQuestions[quizIndex]) voice.speak(quizQuestions[quizIndex].question);
  });
  document.getElementById("quiz-retry-btn").addEventListener("click", () => startQuiz(quizTopic));
  document.getElementById("quiz-all-btn").addEventListener("click", () => startQuiz("All"));

  // Global voice state UI sync
  document.getElementById("global-voice-stop").addEventListener("click", () => voice.stop());
  voice.onChange((speaking) => {
    document.getElementById("global-voice-stop").classList.toggle("hidden", !speaking);
    document.getElementById("viewer-waveform").classList.toggle("speaking", speaking);
    document.getElementById("info-waveform").classList.toggle("speaking", speaking);
    document.getElementById("viewer-voice-play").textContent = speaking ? "Stop Voice" : "Play Voice Guide";
    document.getElementById("info-voice-toggle").textContent = speaking ? "Stop Voice Explanation" : "Play Voice Explanation";
  });
}

populateOrganSelects();
renderHomeOrganGrid();
renderOrganLibrary();
bindEvents();
initHomePreview();
updateHomeBestScore();
startQuiz("All");

if ("serviceWorker" in navigator) {
  navigator.serviceWorker.register("./sw.js").catch(() => {});
}

