// Máy thi công dựng bằng khối: đầu xe theo +x, rộng theo z, đơn vị mét.
import * as T from 'three';
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
const M = (r, g, b, ro = 0.5, me = 0, x = {}) => {
  const m = new T.MeshStandardMaterial({
    color: new T.Color().setRGB(r / 255, g / 255, b / 255, T.SRGBColorSpace),
    roughness: ro,
    metalness: me,
    ...x,
  });
  return m;
};
export const VL = {
  vang: M(242, 168, 24, 0.38),
  vangDam: M(214, 140, 14, 0.45),
  den: M(38, 40, 43, 0.6),
  xam: M(98, 102, 106, 0.5, 0.3),
  xamNhat: M(168, 172, 176, 0.45, 0.3),
  cao: M(30, 31, 33, 0.92),
  kinh: M(36, 52, 62, 0.06, 0.5),
  trang: M(236, 238, 238, 0.35),
  xanh: M(28, 92, 168, 0.35),
  do: M(196, 44, 34, 0.42),
  cam: M(238, 106, 24, 0.42),
  thep: M(196, 200, 204, 0.22, 0.95),
  dat: M(118, 88, 60, 0.95),
  den2: M(255, 240, 205, 0.2, 0, { emissive: 0x554422 }),
  denDo: M(190, 20, 16, 0.3),
  dam: M(52, 82, 124, 0.42, 0.2),
  go: M(196, 152, 92, 0.8),
  ong: M(186, 190, 194, 0.4, 0.75),
  xanhLa: M(52, 132, 72, 0.5),
  beTong: M(150, 148, 142, 0.9),
  dam2: M(120, 72, 46, 0.7, 0.3),
  vanEp: M(174, 142, 106, 0.85),
};
const P = (g, m) => {
  const q = new T.Group();
  m.add(q);
  return q;
};
export const hop = (p, m, w, h, d, x, y, z, r = 0.04, rz = 0) => {
  const g = new RoundedBoxGeometry(w, h, d, 1, Math.min(r, w * 0.45, h * 0.45, d * 0.45));
  const a = new T.Mesh(g, m);
  a.position.set(x, y, z);
  a.rotation.z = rz;
  p.add(a);
  return a;
};
export const ong = (p, m, a, b, r, n = 8) => {
  const A = new T.Vector3(...a),
    B = new T.Vector3(...b),
    l = A.distanceTo(B);
  const c = new T.Mesh(new T.CylinderGeometry(r, r, l, n), m);
  c.position.copy(A).add(B).multiplyScalar(0.5);
  c.quaternion.setFromUnitVectors(new T.Vector3(0, 1, 0), B.clone().sub(A).normalize());
  p.add(c);
  return c;
};
export const tam = (p, m, pts, d, z = 0, be = 0.03) => {
  const s = new T.Shape(pts.map((q) => new T.Vector2(q[0], q[1])));
  const g = new T.ExtrudeGeometry(s, {
    depth: Math.max(0.01, d - 2 * be),
    bevelEnabled: be > 0,
    bevelThickness: be,
    bevelSize: be,
    bevelOffset: -be,
    bevelSegments: 1,
    curveSegments: 10,
  });
  g.translate(0, 0, -d / 2 + be + z);
  const a = new T.Mesh(g, m);
  p.add(a);
  return a;
};
const nhom = (p, x = 0, y = 0, z = 0) => {
  const g = new T.Group();
  g.position.set(x, y, z);
  p.add(g);
  return g;
};
// gộp các khối cùng vật liệu trong một khớp
export function gop(root) {
  root.updateMatrixWorld(true);
  const xu = (g) => {
    const con = g.children.slice(),
      b = new Map();
    for (const c of con) {
      if (c.isMesh && !c.isInstancedMesh && !c.userData.rieng) {
        c.updateMatrix();
        let q = c.geometry.clone().applyMatrix4(c.matrix);
        if (q.index) q = q.toNonIndexed();
        for (const k of Object.keys(q.attributes)) if (k != 'position' && k != 'normal') q.deleteAttribute(k);
        if (!b.has(c.material)) b.set(c.material, []);
        b.get(c.material).push(q);
        g.remove(c);
      } else if (!c.isMesh) xu(c);
    }
    for (const [m, l] of b) {
      const a = new T.Mesh(mergeGeometries(l), m);
      a.castShadow = a.receiveShadow = true;
      g.add(a);
    }
  };
  xu(root);
  return root;
}
// ── xi lanh, cáp: nối hai điểm trên hai khớp
const noi = [];
const v1 = new T.Vector3(),
  v2 = new T.Vector3(),
  yy = new T.Vector3(0, 1, 0);
function Noi(scene, A, a, B, b, r, m, r2) {
  const c = new T.Mesh(new T.CylinderGeometry(r, r, 1, 8), m);
  c.castShadow = true;
  scene.add(c);
  let d = null;
  if (r2) {
    d = new T.Mesh(new T.CylinderGeometry(r2, r2, 1, 8), VL.vangDam);
    d.castShadow = true;
    scene.add(d);
  }
  noi.push({ A, a: new T.Vector3(...a), B, b: new T.Vector3(...b), c, d });
}
export function capNhatNoi() {
  for (const n of noi) {
    const h = (o) => {
      while (o) {
        if (!o.visible) return false;
        o = o.parent;
      }
      return true;
    };
    const v = h(n.A) && h(n.B);
    n.c.visible = v;
    if (n.d) n.d.visible = v;
    if (!v) continue;
    v1.copy(n.a).applyMatrix4(n.A.matrixWorld);
    v2.copy(n.b).applyMatrix4(n.B.matrixWorld);
    const l = v1.distanceTo(v2);
    const q = new T.Quaternion().setFromUnitVectors(yy, v2.clone().sub(v1).normalize());
    n.c.position.copy(v1).lerp(v2, 0.5);
    n.c.scale.y = l;
    n.c.quaternion.copy(q);
    if (n.d) {
      n.d.position.copy(v1).lerp(v2, 0.27);
      n.d.scale.y = l * 0.54;
      n.d.quaternion.copy(q);
    }
  }
}
// ── bộ phận chung
function xich(p, L, H, W, z) {
  const n = nhom(p, 0, 0, z),
    r = H / 2,
    s = new T.Shape();
  s.absarc(L / 2 - r, r, r, -Math.PI / 2, Math.PI / 2);
  s.absarc(-L / 2 + r, r, r, Math.PI / 2, Math.PI * 1.5);
  const g = new T.ExtrudeGeometry(s, {
    depth: W,
    bevelEnabled: false,
    curveSegments: 10,
  }).translate(0, 0, -W / 2);
  n.add(new T.Mesh(g, VL.den));
  const cv = 2 * (L - 2 * r) + 2 * Math.PI * r,
    N = Math.round(cv / 0.22);
  for (let i = 0; i < N; i++) {
    let d = (i / N) * cv,
      x,
      y,
      a;
    const t = L - 2 * r;
    if (d < t) {
      x = -L / 2 + r + d;
      y = 0;
      a = 0;
    } else if ((d -= t) < Math.PI * r) {
      a = d / r;
      x = L / 2 - r + Math.sin(a) * r;
      y = r - Math.cos(a) * r;
    } else if ((d -= Math.PI * r) < t) {
      x = L / 2 - r - d;
      y = H;
      a = 0;
    } else {
      d -= t;
      a = d / r;
      x = -L / 2 + r - Math.sin(a) * r;
      y = r + Math.cos(a) * r;
    }
    hop(n, VL.cao, 0.12, 0.07, W + 0.06, x, y, 0, 0.01, a);
  }
  for (const sd of [-1, 1]) {
    tam(
      n,
      VL.xam,
      [
        [-L / 2 + r, r - 0.22],
        [L / 2 - r, r - 0.22],
        [L / 2 - r, r + 0.16],
        [-L / 2 + r, r + 0.16],
      ],
      0.06,
      sd * (W / 2 + 0.02),
      0.01,
    );
    for (const x of [-L / 2 + r, L / 2 - r]) ong(n, VL.vangDam, [x, r, sd * (W / 2 - 0.05)], [x, r, sd * (W / 2 + 0.05)], r * 0.66, 18);
    const k = Math.floor((L - 2 * r) / 0.6);
    for (let i = 1; i < k; i++) ong(n, VL.xam, [-L / 2 + r + (i * (L - 2 * r)) / k, 0.2, sd * (W / 2 - 0.05)], [-L / 2 + r + (i * (L - 2 * r)) / k, 0.2, sd * (W / 2 + 0.04)], 0.14, 12);
  }
}
function cabin(p, x, y, z, l, h, w, m) {
  const c = nhom(p, x, y, z);
  tam(
    c,
    VL.kinh,
    [
      [0.04, 0.1],
      [l - 0.05, 0.1],
      [l - 0.05, h * 0.55],
      [l - 0.28, h - 0.07],
      [0.04, h - 0.07],
    ],
    w - 0.06,
    0,
    0.02,
  );
  tam(
    c,
    m,
    [
      [0, 0],
      [l, 0],
      [l, 0.32],
      [0, 0.32],
    ],
    w,
    0,
    0.03,
  );
  hop(c, m, l - 0.2, 0.1, w + 0.06, l / 2 - 0.12, h, 0, 0.04);
  for (const s of [-1, 1]) {
    const zz = s * (w / 2 - 0.03);
    ong(c, m, [0.05, 0.2, zz], [0.05, h, zz], 0.05, 6);
    ong(c, m, [l * 0.48, 0.2, zz], [l * 0.48, h, zz], 0.045, 6);
    ong(c, m, [l - 0.04, 0.3, zz], [l - 0.04, h * 0.55, zz], 0.045, 6);
    ong(c, m, [l - 0.04, h * 0.55, zz], [l - 0.28, h, zz], 0.045, 6);
  }
  hop(c, VL.den2, 0.08, 0.12, 0.2, l - 0.3, h + 0.1, w / 2 - 0.2);
  hop(c, VL.den2, 0.08, 0.12, 0.2, l - 0.3, h + 0.1, -w / 2 + 0.2);
  return c;
}
function banh(p, x, z, r = 0.52, w = 0.32, k = 1) {
  for (let i = 0; i < k; i++) {
    const zz = z - Math.sign(z) * i * (w + 0.03);
    const g = new T.LatheGeometry(
      [
        [r * 0.56, -w / 2],
        [r * 0.94, -w / 2],
        [r, -w / 2 + 0.05],
        [r, w / 2 - 0.05],
        [r * 0.94, w / 2],
        [r * 0.56, w / 2],
      ].map((q) => new T.Vector2(...q)),
      24,
    ).rotateX(Math.PI / 2);
    const m = new T.Mesh(g, VL.cao);
    m.position.set(x, r, zz);
    p.add(m);
    const c = new T.Mesh(new T.CylinderGeometry(r * 0.57, r * 0.57, w * 0.7, 18).rotateX(Math.PI / 2), VL.xamNhat);
    c.position.set(x, r, zz);
    p.add(c);
    if (!i) {
      const d = new T.Mesh(new T.CylinderGeometry(r * 0.2, r * 0.26, 0.12, 12).rotateX(Math.PI / 2), VL.xam);
      d.position.set(x, r, zz + Math.sign(z) * w * 0.38);
      p.add(d);
    }
  }
}
function khungXe(p, mau, dai = 8.4, truc = [2.9, -1.3, -2.65]) {
  hop(p, VL.den, dai, 0.28, 0.85, -0.2, 0.98, 0);
  for (const x of truc) for (const s of [-1, 1]) banh(p, x, s * 1.08, 0.52, 0.3, x > 1 ? 1 : 2);
  for (const x of truc) {
    ong(p, VL.xam, [x, 0.52, -1], [x, 0.52, 1], 0.09);
  }
  const c = nhom(p, 2.05, 0.75, 0);
  tam(
    c,
    mau,
    [
      [0, 0.25],
      [0.35, 0.25],
      [0.42, 0.6],
      [1.25, 0.62],
      [1.42, 0.28],
      [1.98, 0.28],
      [2.02, 1.35],
      [1.78, 2.5],
      [1.62, 2.62],
      [0, 2.62],
    ],
    2.44,
    0,
    0.05,
  );
  tam(
    c,
    VL.kinh,
    [
      [1.95, 1.42],
      [2.035, 1.42],
      [1.815, 2.42],
      [1.73, 2.42],
    ],
    2.1,
    0,
    0.01,
  );
  for (const s of [-1, 1]) {
    tam(
      c,
      VL.kinh,
      [
        [0.5, 1.42],
        [1.72, 1.42],
        [1.5, 2.32],
        [0.5, 2.32],
      ],
      0.05,
      s * 1.215,
      0.01,
    );
    hop(c, VL.den, 0.12, 0.55, 0.22, 1.95, 1.75, s * 1.42);
    ong(c, VL.den, [1.9, 2.1, s * 1.2], [1.95, 2, s * 1.4], 0.03, 6);
    hop(c, VL.den2, 0.06, 0.2, 0.36, 2.02, 0.62, s * 0.88);
    hop(c, VL.den, 0.9, 0.1, 0.4, 0.9, 0.72, s * 1.12);
  }
  hop(c, VL.den, 0.05, 0.55, 1.5, 2.02, 1, 0);
  for (let i = 0; i < 4; i++) hop(c, VL.xamNhat, 0.04, 0.05, 1.4, 2.05, 0.82 + i * 0.13, 0, 0.01);
  hop(c, VL.den, 0.26, 0.34, 2.44, 1.95, 0.2, 0, 0.06);
  hop(c, mau, 1.1, 0.12, 2.1, 0.75, 2.72, 0);
  for (const s of [-1, 1]) {
    ong(p, VL.xamNhat, [0.55, 0.72, s * 0.85], [1.55, 0.72, s * 0.85], 0.3, 16);
    hop(p, VL.denDo, 0.05, 0.14, 0.3, -4.42, 1, s * 0.95);
  }
  return c;
}
export function mayXuc(scene) {
  const g = new T.Group();
  for (const s of [-1, 1]) xich(g, 4.5, 0.98, 0.6, s * 1.2);
  hop(g, VL.xam, 2.2, 0.35, 2, 0, 0.72, 0);
  ong(g, VL.den, [0, 0.8, 0], [0, 1.15, 0], 0.72, 24);
  const t = nhom(g, 0, 1.12, 0);
  hop(t, VL.den, 4, 0.18, 2.6, -0.55, 0.1, 0);
  const than = hop(t, VL.vang, 2.6, 1.15, 2.75, -1.35, 0.78, 0, 0.14);
  tam(
    t,
    VL.vangDam,
    [
      [-3.05, 0.15],
      [-2.45, 0.15],
      [-2.45, 1.3],
      [-2.85, 1.3],
      [-3.05, 1.0],
    ],
    2.75,
    0,
    0.09,
  );
  hop(t, VL.vang, 1.5, 0.95, 1.05, 0.65, 0.66, -0.82, 0.1);
  for (let i = 0; i < 6; i++) for (const s of [-1, 1]) hop(t, VL.den, 0.75, 0.05, 0.03, -1.55, 0.55 + i * 0.11, s * 1.385, 0.01);
  hop(t, VL.den, 1.1, 0.12, 1.3, -1.6, 1.42, 0);
  ong(t, VL.den, [-2, 1.3, -0.8], [-2, 2.05, -0.8], 0.07);
  for (const [a, b] of [
    [-0.1, -1.3],
    [-2.4, -1.3],
    [-2.4, 1.3],
    [-0.6, 1.3],
  ])
    ong(t, VL.xam, [a, 1.3, b], [a, 1.85, b], 0.025, 6);
  ong(t, VL.xam, [-0.1, 1.85, -1.3], [-2.4, 1.85, -1.3], 0.025, 6);
  ong(t, VL.xam, [-2.4, 1.85, -1.3], [-2.4, 1.85, 1.3], 0.025, 6);
  ong(t, VL.xam, [-2.4, 1.85, 1.3], [-0.6, 1.85, 1.3], 0.025, 6);
  cabin(t, -0.15, 0.2, 0.86, 1.65, 1.75, 1.02, VL.vang);
  const b = nhom(t, 0.55, 0.6, 0);
  tam(
    b,
    VL.vang,
    [
      [-0.18, -0.2],
      [0.25, -0.28],
      [2.9, 0.62],
      [5.75, -0.2],
      [5.9, 0.02],
      [5.75, 0.2],
      [3.2, 1.2],
      [2.3, 1.2],
      [-0.1, 0.22],
    ],
    0.62,
    0,
    0.05,
  );
  const c = nhom(b, 5.72, 0, 0);
  tam(
    c,
    VL.vang,
    [
      [-0.75, 0.12],
      [-0.65, 0.42],
      [0.3, 0.36],
      [2.85, 0.14],
      [2.95, -0.02],
      [2.8, -0.14],
      [0.1, -0.24],
      [-0.2, -0.12],
    ],
    0.42,
    0,
    0.04,
  );
  const d = nhom(c, 2.82, 0, 0);
  tam(
    d,
    VL.den,
    [
      [-0.1, -0.1],
      [0.1, -0.42],
      [0.25, -0.45],
      [0.3, -0.38],
      [0.2, -0.1],
      [0.35, 0.35],
      [0.8, 0.62],
      [1.25, 0.42],
      [1.5, -0.3],
      [1.56, -0.28],
      [1.42, 0.55],
      [0.85, 0.82],
      [0.25, 0.55],
      [-0.08, 0.15],
    ],
    1.3,
    0,
    0.02,
  );
  for (const s of [-1, 1])
    tam(
      d,
      VL.den,
      [
        [0, -0.05],
        [0.25, -0.42],
        [1.5, -0.3],
        [1.25, 0.42],
        [0.8, 0.62],
        [0.35, 0.35],
      ],
      0.05,
      s * 0.62,
      0.01,
    );
  for (let i = 0; i < 5; i++) hop(d, VL.xamNhat, 0.32, 0.07, 0.13, 1.62, -0.34, -0.52 + i * 0.26, 0.02);
  const dat = nhom(d);
  tam(
    dat,
    VL.dat,
    [
      [0.2, -0.5],
      [0.7, -0.68],
      [1.4, -0.45],
      [1.25, 0.35],
      [0.8, 0.55],
      [0.35, 0.3],
    ],
    1.16,
    0,
    0.1,
  );
  gop(g);
  for (const s of [-1, 1]) Noi(scene, t, [0.95, 0.35, s * 0.42], b, [2.5, 0.55, s * 0.42], 0.07, VL.thep, 0.12);
  Noi(scene, b, [2.5, 1.2, 0], c, [-0.66, 0.3, 0], 0.075, VL.thep, 0.12);
  Noi(scene, c, [0.35, 0.38, 0], d, [0.1, 0.38, 0], 0.06, VL.thep, 0.1);
  return {
    g,
    t,
    b,
    c,
    d,
    dat,
    dat_(q) {
      t.rotation.y = q.q;
      b.rotation.z = q.a;
      c.rotation.z = q.b;
      d.rotation.z = q.c;
      dat.visible = q.f > 0.5;
    },
  };
}
export function xeBen(scene, mau = VL.xanh) {
  const g = new T.Group();
  khungXe(g, mau);
  const t = nhom(g, -4.15, 1.25, 0);
  const W = 2.46;
  hop(t, VL.vangDam, 5.9, 0.14, W, 2.95, 0.1, 0);
  for (const s of [-1, 1]) {
    tam(
      t,
      VL.vangDam,
      [
        [0.15, 0.1],
        [5.9, 0.1],
        [5.9, 1.55],
        [0, 1.55],
      ],
      0.09,
      s * (W / 2 - 0.05),
      0.01,
    );
    for (let i = 0; i < 7; i++) hop(t, VL.vangDam, 0.12, 1.4, 0.12, 0.35 + i * 0.88, 0.85, s * (W / 2 + 0.02), 0.02);
    hop(t, VL.vangDam, 6, 0.14, 0.2, 2.95, 1.55, s * (W / 2), 0.03);
  }
  hop(t, VL.vangDam, 0.1, 1.75, W, 5.88, 0.98, 0);
  hop(t, VL.vangDam, 1, 0.08, W, 6.35, 1.88, 0);
  hop(t, VL.vangDam, 0.1, 1.35, W, 0.05, 0.85, 0, 0.02);
  const dat = nhom(t, 2.95, 0.2, 0);
  const G = new T.SphereGeometry(1, 20, 10, 0, Math.PI * 2, 0, Math.PI / 2);
  const pp = G.attributes.position;
  for (let i = 0; i < pp.count; i++) {
    const k = 0.88 + 0.2 * Math.abs(Math.sin(pp.getX(i) * 9 + pp.getZ(i) * 7));
    pp.setY(i, pp.getY(i) * k);
  }
  G.computeVertexNormals();
  G.scale(2.75, 0.8, 1.1);
  G.translate(0, 1.15, 0);
  dat.add(new T.Mesh(G, VL.dat));
  hop(dat, VL.dat, 5.6, 1.15, 2.2, 0, 0.6, 0, 0.02);
  gop(g);
  return {
    g,
    t,
    dat,
    day(k) {
      dat.visible = k > 0.02;
      dat.scale.y = Math.max(0.02, k);
    },
  };
}
export function xeBon(scene) {
  const g = new T.Group();
  khungXe(g, VL.trang, 9);
  const k = nhom(g, -1.5, 2.35, 0);
  k.rotation.z = 0.2;
  const t = nhom(k);
  const pr = [
    [0, -2.95],
    [0.62, -2.95],
    [0.75, -2.7],
    [1.2, -0.9],
    [1.24, 0.3],
    [0.95, 1.75],
    [0.55, 2.25],
    [0, 2.25],
  ].map((q) => new T.Vector2(...q));
  const L = new T.LatheGeometry(pr, 28).rotateZ(-Math.PI / 2);
  t.add(new T.Mesh(L, VL.trang));
  const R = (x) => {
    x = -0 + x;
    const a = [
      [-2.7, 0.75],
      [-0.9, 1.2],
      [0.3, 1.24],
      [1.75, 0.95],
      [2.2, 0.58],
    ];
    for (let i = 0; i < 4; i++)
      if (x <= a[i + 1][0]) {
        const u = (x - a[i][0]) / (a[i + 1][0] - a[i][0]);
        return a[i][1] + (a[i + 1][1] - a[i][1]) * u;
      }
    return 0.55;
  };
  for (let j = 0; j < 2; j++) {
    const pt = [];
    for (let i = 0; i <= 40; i++) {
      const x = -2.6 + (4.7 * i) / 40,
        r = R(x) + 0.015,
        a = i * 0.28 + j * Math.PI;
      pt.push(new T.Vector3(x, r * Math.cos(a), r * Math.sin(a)));
    }
    t.add(new T.Mesh(new T.TubeGeometry(new T.CatmullRomCurve3(pt), 80, 0.085, 5), VL.xanh));
  }
  for (const s of [-1, 1]) {
    tam(
      g,
      VL.xam,
      [
        [-4.4, 1.1],
        [-3.4, 1.1],
        [-3.7, 2.4],
        [-4.1, 2.4],
      ],
      0.1,
      s * 0.7,
      0.01,
    );
    hop(g, VL.xam, 0.5, 1.3, 0.12, 1, 1.75, s * 0.6);
  }
  tam(
    g,
    VL.trang,
    [
      [-4.75, 2.75],
      [-3.95, 2.6],
      [-3.9, 3.5],
      [-5, 3.6],
    ],
    1.1,
    0,
    0.03,
  );
  tam(
    g,
    VL.xamNhat,
    [
      [-4.5, 2.3],
      [-4.3, 2.4],
      [-5.5, 1.35],
      [-5.65, 1.45],
    ],
    0.5,
    0,
    0.02,
  );
  ong(g, VL.trang, [0.95, 1.6, 0.75], [0.95, 2.7, 0.75], 0.28, 14);
  gop(g);
  return {
    g,
    quay(a) {
      t.rotation.x = a;
    },
  };
}
export function xeBom(scene) {
  const g = new T.Group();
  khungXe(g, VL.trang, 10.5, [2.9, -1.2, -2.5, -3.8]);
  hop(g, VL.do, 5.2, 0.55, 2.3, -1.8, 1.5, 0, 0.06);
  tam(
    g,
    VL.xam,
    [
      [-5.6, 1],
      [-4.7, 1],
      [-4.5, 1.8],
      [-5.8, 1.8],
    ],
    1.7,
    0,
    0.04,
  );
  for (const s of [-1, 1]) {
    for (const x of [1.2, -3.4]) {
      hop(g, VL.do, 0.32, 0.34, 2.2, x, 1.15, s * 2.1);
      ong(g, VL.xamNhat, [x, 0.08, s * 3.1], [x, 1.2, s * 3.1], 0.09);
      hop(g, VL.go, 0.8, 0.12, 0.8, x, 0.06, s * 3.1);
    }
  }
  const t = nhom(g, 1.1, 1.8, 0);
  ong(t, VL.do, [0, 0, 0], [0, 1.1, 0], 0.42, 18);
  const Ld = [10, 9, 8.5, 8],
    k = [];
  let p = nhom(t, 0, 1.1, 0);
  for (let i = 0; i < 4; i++) {
    const h = 0.52 - 0.08 * i,
      l = Ld[i];
    tam(
      p,
      i % 2 ? VL.trang : VL.do,
      [
        [-0.2, -h / 2],
        [l, -h * 0.32],
        [l + 0.15, 0],
        [l, h * 0.32],
        [-0.2, h / 2],
      ],
      0.42 - 0.06 * i,
      i % 2 ? 0.42 : 0,
      0.03,
    );
    ong(p, VL.xamNhat, [0, h / 2 + 0.1, 0.28], [l, h / 2 + 0.05, 0.28], 0.065);
    k.push(p);
    if (i < 3) p = nhom(p, l, 0, 0);
    else {
      const o = nhom(p, l, 0, 0);
      k.push(o);
    }
  }
  const voi = nhom(k[4]);
  ong(voi, VL.cao, [0, 0, 0], [0, -3.6, 0], 0.075);
  gop(g);
  // hình cung: các đoạn đổi góc đều để đầu cần tới (r,y)
  return {
    g,
    t,
    k,
    voi,
    toi(q, r, y) {
      t.rotation.y = q;
      const f = (a0, da) => {
        let x = 0,
          z = 0,
          a = a0;
        for (let i = 0; i < 4; i++) {
          x += Ld[i] * Math.cos(a);
          z += Ld[i] * Math.sin(a);
          a -= da;
        }
        return [x, z];
      };
      let da = 0.9,
        a0 = 1.2;
      for (let i = 0; i < 40; i++) {
        const [x, z] = f(a0, da);
        const D = Math.hypot(x, z),
          W = Math.hypot(r, y);
        da += (D - W) * 0.03;
        da = Math.min(1.5, Math.max(0.02, da));
        const [x2, z2] = f(a0, da);
        a0 += Math.atan2(y, r) - Math.atan2(z2, x2);
      }
      let a = 0;
      k[0].rotation.z = a0;
      for (let i = 1; i < 4; i++) k[i].rotation.z = -da;
      voi.rotation.z = -(a0 - 3 * da);
    },
  };
}
function dan(p, m, L, w, h, buoc, r = 0.055) {
  for (const a of [-1, 1]) for (const b of [-1, 1]) (ong(p, m, [0, a * h * 0.12, b * w * 0.25], [1.8, (a * h) / 2, (b * w) / 2], r, 6), ong(p, m, [1.8, (a * h) / 2, (b * w) / 2], [L - 1.8, (a * h) / 2, (b * w) / 2], r, 6), ong(p, m, [L - 1.8, (a * h) / 2, (b * w) / 2], [L, a * h * 0.15, b * w * 0.3], r, 6));
  const n = Math.round((L - 3.6) / buoc);
  for (let i = 0; i < n; i++) {
    const x = 1.8 + (i * (L - 3.6)) / n,
      y = 1.8 + ((i + 1) * (L - 3.6)) / n,
      q = i % 2 ? 1 : -1;
    for (const s of [-1, 1]) {
      ong(p, m, [x, (q * h) / 2, (s * w) / 2], [y, (-q * h) / 2, (s * w) / 2], r * 0.55, 5);
      ong(p, m, [x, (s * h) / 2, (q * w) / 2], [y, (s * h) / 2, (-q * w) / 2], r * 0.55, 5);
    }
  }
}
export const DAI_CAN = 38;
export function cau(scene, mau = VL.vang) {
  const g = new T.Group();
  for (const s of [-1, 1]) xich(g, 7.2, 1.15, 0.95, s * 2.35);
  hop(g, VL.xam, 3, 0.5, 4, 0, 0.95, 0);
  ong(g, VL.den, [0, 1.1, 0], [0, 1.6, 0], 1.15, 28);
  const t = nhom(g, 0, 1.6, 0);
  hop(t, VL.den, 7, 0.25, 3, -1.3, 0.12, 0);
  hop(t, mau, 3.9, 1.7, 2.9, -1.9, 1.1, 0, 0.12);
  for (let i = 0; i < 7; i++) for (const s of [-1, 1]) hop(t, VL.den, 1.2, 0.06, 0.03, -2.2, 0.75 + i * 0.14, s * 1.46, 0.01);
  for (let i = 0; i < 4; i++) hop(t, VL.xam, 1.25, 0.52, 3.9, -4.65, 0.45 + i * 0.55, 0, 0.06);
  cabin(t, 0.35, 0.25, 1.55, 1.9, 1.9, 1.1, mau);
  ong(t, VL.xam, [-0.2, 1.35, -0.9], [-0.2, 1.35, 0.9], 0.42, 18);
  const c = nhom(t, 1.35, 0.7, 0);
  dan(c, mau, DAI_CAN, 1.5, 1.5, 1.7);
  ong(c, VL.den, [DAI_CAN, -0.1, -0.5], [DAI_CAN, -0.1, 0.5], 0.36, 16);
  const a = nhom(t, -1.2, 1.9, 0);
  for (const s of [-1, 1]) {
    ong(a, mau, [1.2, -0.5, s * 0.9], [-1.6, 4.4, s * 0.55], 0.12);
    ong(a, mau, [-1.6, -0.3, s * 0.9], [-1.6, 4.4, s * 0.55], 0.1);
  }
  ong(a, VL.den, [-1.6, 4.4, -0.7], [-1.6, 4.4, 0.7], 0.2, 12);
  const mc = new T.Group();
  scene.add(mc);
  hop(mc, VL.vang, 0.34, 0.75, 0.5, 0, 0.4, 0, 0.08);
  ong(mc, VL.den, [0, 0.45, -0.28], [0, 0.45, 0.28], 0.34, 14);
  const tr = new T.Mesh(new T.TorusGeometry(0.2, 0.055, 6, 14, 4.4), VL.den);
  tr.position.y = -0.2;
  mc.add(tr);
  const tai = nhom(mc);
  const h = 0.6,
    L = 8.5;
  hop(tai, VL.dam, L, 0.045, 0.3, 0, -3.2, 0, 0.01);
  hop(tai, VL.dam, L, 0.045, 0.3, 0, -3.2 - h, 0, 0.01);
  hop(tai, VL.dam, L, h, 0.03, 0, -3.2 - h / 2, 0, 0.01);
  for (const s of [-1, 1]) ong(tai, VL.den, [0, -0.3, 0], [s * 2.8, -3.15, 0], 0.035, 5);
  gop(g);
  gop(mc);
  for (const s of [-1, 1]) Noi(scene, a, [-1.6, 4.4, s * 0.5], c, [DAI_CAN - 0.4, 0.2, s * 0.4], 0.045, VL.den);
  Noi(scene, c, [DAI_CAN, -0.35, -0.12], mc, [0, 0.7, -0.12], 0.035, VL.den);
  Noi(scene, c, [DAI_CAN, -0.35, 0.12], mc, [0, 0.7, 0.12], 0.035, VL.den);
  return {
    g,
    t,
    c,
    mc,
    tai,
    an(v) {
      g.visible = mc.visible = v;
    },
    ha(k) {
      c.rotation.z = 0.05 + k;
    },
    /* xoay q, tầm với r, cao độ móc y (toạ độ thế giới) */ toi(q, r, y, co, qt) {
      t.rotation.y = q;
      c.rotation.z = Math.acos(Math.min(0.97, Math.max(0.12, (r - 1.35) / DAI_CAN)));
      g.updateMatrixWorld(true);
      const e = new T.Vector3(DAI_CAN + 0.1, -0.35, 0).applyMatrix4(c.matrixWorld);
      mc.position.set(e.x, y, e.z);
      mc.rotation.y = qt;
      tai.visible = co;
    },
  };
}
export function xeNang(scene) {
  const g = new T.Group();
  hop(g, VL.cam, 2.6, 0.55, 1.7, 0, 0.72, 0, 0.08);
  for (const x of [-1, 1]) for (const s of [-1, 1]) banh(g, x * 1.15, s * 1, 0.45, 0.34);
  const t = nhom(g, 0, 1.05, 0);
  hop(t, VL.cam, 2.4, 0.75, 1.6, -0.6, 0.4, 0, 0.1);
  hop(t, VL.den, 0.7, 0.8, 1.7, -1.75, 0.42, 0, 0.08);
  const L1 = 7,
    L2 = 8;
  const a = nhom(t, -1.1, 0.85, 0);
  hop(a, VL.cam, L1, 0.36, 0.32, L1 / 2, 0, 0);
  const b = nhom(a, L1, 0, 0);
  hop(b, VL.trang, L2, 0.28, 0.24, L2 / 2, 0, 0.3);
  const r = nhom(b, L2, 0, 0.3);
  const ro = nhom(r);
  hop(ro, VL.xam, 1, 0.08, 2, 0.65, -0.2, 0);
  for (const y of [0.35, 0.9])
    for (const s of [-1, 1]) {
      ong(ro, VL.cam, [0.15, y, s], [1.15, y, s], 0.03, 6);
      ong(ro, VL.cam, [0.65 + s * 0.5, y, -1], [0.65 + s * 0.5, y, 1], 0.03, 6);
    }
  for (const x of [0.15, 1.15]) for (const z of [-1, 0, 1]) ong(ro, VL.cam, [x, -0.2, z], [x, 0.9, z], 0.03, 6);
  gop(g);
  Noi(scene, t, [0.4, 0.5, 0], a, [3, -0.15, 0], 0.07, VL.thep, 0.11);
  return {
    g,
    ro,
    toi(q, y, mo) {
      t.rotation.y = q;
      a.rotation.z = y;
      b.rotation.z = mo;
      ro.rotation.z = -y - mo;
    },
  };
}
export function xeLu(scene) {
  const g = new T.Group();
  const tr = [];
  const trong = nhom(g, 1.7, 0.75, 0);
  ong(trong, VL.xamNhat, [0, 0, -1.05], [0, 0, 1.05], 0.75, 32);
  for (const s of [-1, 1]) {
    hop(g, VL.vang, 2, 0.22, 0.14, 1.4, 0.8, s * 1.18);
  }
  hop(g, VL.vang, 0.25, 0.4, 2.4, 0.55, 0.85, 0);
  hop(g, VL.vang, 2.3, 0.95, 1.5, -1.55, 1.25, 0, 0.12);
  for (const s of [-1, 1]) banh(g, -1.5, s * 0.95, 0.72, 0.55);
  cabin(g, -0.75, 1, 0, 1.4, 1.75, 1.5, VL.vang);
  gop(g);
  return { g, trong };
}
export function thepXep(n = 5, k = 3, L = 9) {
  const g = new T.Group();
  for (let j = 0; j < k; j++)
    for (let i = 0; i < n; i++) {
      const z = (i - (n - 1) / 2) * 0.5,
        y = 0.25 + j * 0.55;
      hop(g, VL.dam, L, 0.05, 0.36, 0, y, z, 0.01);
      hop(g, VL.dam, L, 0.05, 0.36, 0, y + 0.42, z, 0.01);
      hop(g, VL.dam, L, 0.42, 0.04, 0, y + 0.21, z, 0.01);
    }
  for (const x of [-3, 0, 3]) for (let j = 0; j < k; j++) hop(g, VL.go, 0.16, 0.12, n * 0.5 + 0.3, x, 0.14 + j * 0.55, 0, 0.01);
  return gop(g);
}
export function panelXep() {
  const g = new T.Group();
  for (let i = 0; i < 9; i++) hop(g, i % 2 ? VL.trang : VL.xamNhat, 7, 0.09, 1.15, 0, 0.22 + i * 0.1, 0, 0.01);
  for (const x of [-2.4, 0, 2.4]) hop(g, VL.go, 0.16, 0.14, 1.3, x, 0.1, 0, 0.01);
  return gop(g);
}
export function nguoiGeo(ao) {
  const c = (r, g, b) => new T.Color().setRGB(r / 255, g / 255, b / 255, T.SRGBColorSpace);
  const l = [];
  const them = (g, m, x, y, z, rz = 0, rx = 0) => {
    g = g.index ? g.toNonIndexed() : g;
    g.rotateZ(rz);
    g.rotateX(rx);
    g.translate(x, y, z);
    g.deleteAttribute('uv');
    const n = g.attributes.position.count,
      a = new Float32Array(n * 3);
    for (let i = 0; i < n; i++) a.set([m.r, m.g, m.b], i * 3);
    g.setAttribute('color', new T.BufferAttribute(a, 3));
    l.push(g);
  };
  const q = c(42, 52, 78);
  them(new T.CapsuleGeometry(0.085, 0.62, 2, 7), q, 0.07, 0.42, 0.1, 0.1);
  them(new T.CapsuleGeometry(0.085, 0.62, 2, 7), q, -0.07, 0.42, -0.1, -0.1);
  them(new T.CapsuleGeometry(0.17, 0.36, 3, 9), ao, 0, 1.12, 0);
  them(new T.CylinderGeometry(0.18, 0.18, 0.06, 10), c(236, 238, 220), 0, 1.12, 0);
  them(new T.CapsuleGeometry(0.055, 0.5, 2, 6), ao, 0.14, 1.14, 0.22, 0.5);
  them(new T.CapsuleGeometry(0.055, 0.5, 2, 6), ao, 0.12, 1.14, -0.22, 0.4);
  them(new T.SphereGeometry(0.11, 10, 8), c(206, 160, 126), 0, 1.56, 0);
  them(new T.SphereGeometry(0.14, 12, 6, 0, Math.PI * 2, 0, Math.PI / 2), c(246, 206, 40), 0, 1.6, 0);
  them(new T.CylinderGeometry(0.17, 0.17, 0.02, 12), c(246, 206, 40), 0.03, 1.61, 0);
  return mergeGeometries(l);
}
export function mayEpCoc(scene) {
  const g = new T.Group();
  for (const s of [-1, 1]) xich(g, 5.2, 1.05, 0.8, s * 1.6);
  hop(g, VL.xam, 2.6, 0.4, 2.8, 0, 0.8, 0);
  const t = nhom(g, 0, 1.15, 0);
  hop(t, VL.den, 5.6, 0.22, 2.8, -0.6, 0.1, 0);
  hop(t, VL.do, 3.2, 1.45, 2.7, -1.7, 0.95, 0, 0.12);
  for (let i = 0; i < 6; i++) for (const s of [-1, 1]) hop(t, VL.den, 1, 0.06, 0.03, -1.9, 0.6 + i * 0.13, s * 1.36, 0.01);
  cabin(t, 0.1, 0.2, 0.95, 1.7, 1.8, 1.05, VL.do);
  hop(t, VL.xam, 1.1, 1.5, 2.9, -3.7, 0.95, 0, 0.08);
  const c = nhom(t, 3.4, -0.9, 0);
  const H = 17;
  for (const a of [-0.38, 0.38]) for (const b of [-0.38, 0.38]) ong(c, VL.do, [a, 0, b], [a, H, b], 0.07, 6);
  for (let i = 0; i < 15; i++) {
    const y = (i * H) / 15,
      z = ((i + 1) * H) / 15,
      q = i % 2 ? 0.38 : -0.38;
    for (const s of [-0.38, 0.38]) {
      ong(c, VL.do, [q, y, s], [-q, z, s], 0.035, 5);
      ong(c, VL.do, [s, y, q], [s, z, -q], 0.035, 5);
    }
  }
  hop(c, VL.den, 1.7, 0.35, 1, 0.3, H + 0.1, 0);
  for (const s of [-1, 1]) ong(t, VL.xamNhat, [-1.6, 1.4, s * 0.9], [3.1, 10.5, s * 0.3], 0.09);
  const coc = nhom(c, 0.85, 0, 0);
  hop(coc, VL.beTong, 0.4, 9, 0.4, 0, 4.5, 0, 0.02);
  const bua = nhom(c, 0.85, 0, 0);
  hop(bua, VL.vang, 0.85, 1.7, 0.85, 0, 0.85, 0, 0.08);
  hop(bua, VL.den, 1, 0.3, 1, 0, 0.1, 0);
  gop(g);
  return {
    g,
    coc,
    bua,
    ep(u) {
      const y = u < 0.85 ? -(u / 0.85) * 8.4 : 0;
      coc.visible = u < 0.85;
      coc.position.y = y + 0.9;
      bua.position.y = u < 0.85 ? y + 9.9 : 1.5 + ((u - 0.85) / 0.15) * 8.4;
    },
  };
}
export function gianGiao() {
  const L = 2.4,
    h = 1.9,
    w = 1.2;
  const a = new T.Group();
  for (const z of [0, w]) {
    ong(a, VL.ong, [0, 0, z], [0, h, z], 0.045, 6);
    for (const y of [1, h]) ong(a, VL.ong, [0, y, z], [L, y, z], 0.032, 5);
  }
  ong(a, VL.ong, [0, h, 0], [0, h, w], 0.032, 5);
  ong(a, VL.vang, [0, 0, w], [L, h, w], 0.03, 5);
  const b = new T.Group();
  hop(b, VL.go, L, 0.07, w - 0.12, L / 2, h - 0.02, w / 2, 0.01);
  hop(b, VL.vang, L, 0.17, 0.03, L / 2, h + 0.1, w + 0.02, 0.005);
  gop(a);
  gop(b);
  return [...a.children, ...b.children].map((m) => [m.geometry, m.material]);
}
/** Cẩu tháp cao H, tay cần dài L (mét). */
export function cauThap(scene, H = 38, L = 55) {
  const g = new T.Group();
  hop(g, VL.beTong, 5, 0.9, 5, 0, 0.45, 0);
  const m = nhom(g, 0, 0.9, 0);
  for (const a of [-0.9, 0.9]) for (const b of [-0.9, 0.9]) ong(m, VL.vang, [a, 0, b], [a, H, b], 0.1, 6);
  const n = 20;
  for (let i = 0; i < n; i++) {
    const y = (i * H) / n,
      z = ((i + 1) * H) / n,
      q = i % 2 ? 0.9 : -0.9;
    for (const s of [-0.9, 0.9]) {
      ong(m, VL.vang, [q, y, s], [-q, z, s], 0.05, 5);
      ong(m, VL.vang, [s, y, q], [s, z, -q], 0.05, 5);
      ong(m, VL.vang, [-0.9, z, s], [0.9, z, s], 0.045, 5);
      ong(m, VL.vang, [s, z, -0.9], [s, z, 0.9], 0.045, 5);
    }
  }
  const t = nhom(g, 0, 0.9 + H, 0);
  ong(t, VL.den, [0, 0, 0], [0, 0.8, 0], 1.25, 24);
  hop(t, VL.vang, 2, 1, 2, 0, 1.2, 0);
  cabin(t, 0.7, 0.5, 1.75, 1.7, 1.9, 1.3, VL.trang);
  for (const a of [-0.6, 0.6]) for (const b of [-0.6, 0.6]) ong(t, VL.vang, [a, 1.6, b], [0, 9, 0], 0.09, 6);
  const j = nhom(t, 0.8, 2, 0);
  for (const s of [-0.65, 0.65]) ong(j, VL.vang, [0, 0, s], [L, 0, s], 0.08, 6);
  ong(j, VL.vang, [0, 1.4, 0], [L - 1.5, 1.2, 0], 0.08, 6);
  const k = 30;
  for (let i = 0; i < k; i++) {
    const x = (i * L) / k,
      y = ((i + 1) * L) / k;
    for (const s of [-0.65, 0.65]) {
      ong(j, VL.vang, [x, 0, s], [(x + y) / 2, 1.35, 0], 0.04, 5);
      ong(j, VL.vang, [(x + y) / 2, 1.35, 0], [y, 0, s], 0.04, 5);
    }
    ong(j, VL.vang, [x, 0, i % 2 ? 0.65 : -0.65], [y, 0, i % 2 ? -0.65 : 0.65], 0.035, 5);
  }
  for (const s of [-0.6, 0.6]) ong(t, VL.vang, [-0.8, 2, s], [-15, 2, s], 0.1, 6);
  hop(t, VL.xam, 3, 2.4, 1.5, -13.6, 1.2, 0, 0.06);
  hop(t, VL.xamNhat, 2.2, 1.2, 1.2, -9.5, 2.7, 0, 0.06);
  hop(t, VL.xam, 14, 0.06, 1.2, -8, 2.05, 0, 0.01);
  ong(t, VL.den, [0, 9, 0], [L * 0.36, 3.4, 0], 0.05);
  ong(t, VL.den, [0, 9, 0], [L * 0.76, 3.3, 0], 0.05);
  ong(t, VL.den, [0, 9, 0], [-14, 2.2, 0], 0.06);
  const xe = nhom(t, 20, 1.85, 0);
  hop(xe, VL.den, 1.5, 0.3, 1.3, 0, 0, 0);
  const mc = new T.Group();
  scene.add(mc);
  hop(mc, VL.vang, 0.34, 0.7, 0.5, 0, 0.4, 0, 0.08);
  ong(mc, VL.den, [0, 0.4, -0.25], [0, 0.4, 0.25], 0.3, 14);
  const tai = [nhom(mc), nhom(mc)];
  for (let i = 0; i < 9; i++) ong(tai[0], VL.dam2, [-4, -2.6 + 0.07 * (i % 3), -0.2 + 0.05 * i], [4, -2.6 + 0.07 * (i % 3), -0.2 + 0.05 * i], 0.035, 5);
  for (let i = 0; i < 8; i++) hop(tai[1], VL.vanEp, 2.5, 0.05, 1.25, 0, -2.9 + i * 0.075, 0, 0.005);
  for (const q of tai) for (const s of [-1, 1]) ong(q, VL.den, [0, -0.1, 0], [s * (q == tai[0] ? 2.6 : 1), -2.5, 0], 0.03, 5);
  gop(g);
  gop(mc);
  for (const s of [-0.15, 0.15]) Noi(scene, xe, [0, -0.1, s], mc, [0, 0.6, s], 0.035, VL.den);
  return {
    g,
    m,
    t,
    mc,
    H,
    moc(k) {
      m.scale.y = Math.max(0.01, k);
      t.position.y = 0.9 + H * k;
    },
    an(v) {
      g.visible = mc.visible = v;
    },
    toi(q, r, y, co, qt) {
      t.rotation.y = q;
      xe.position.x = Math.min(L - 1, Math.max(4, r));
      g.updateMatrixWorld(true);
      const e = new T.Vector3().setFromMatrixPosition(xe.matrixWorld);
      mc.position.set(e.x, y, e.z);
      mc.rotation.y = qt;
      tai[0].visible = co == 1;
      tai[1].visible = co == 2;
    },
  };
}
