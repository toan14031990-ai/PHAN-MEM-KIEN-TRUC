// Công trình lân cận tượng trưng: khối nhà xưởng, văn phòng, bồn chứa quanh khu đất và đường đi qua. Chỉ là bối cảnh, không thuộc công trình.
import * as T from 'three';
import { datMay } from './hinh.js';
import { lp } from './chung.js';

const TUONG = [0xd9dcdc, 0xcfd6da, 0xe2ded4, 0xc9cfcb, 0xd6d0c6],
  MAI = [0x9fb0bb, 0xb9bdbd, 0xa8887c, 0x8fa9a6, 0xaab4bc],
  KINH = 0x6f8797,
  CUA = 0x8a949a,
  SAN = 0xa9aaa6,
  NHUA = 0x55585b,
  VACH = 0xd8d8d2;
const RONG_BONG = 1536;

/** Gom các khối vào một lưới tam giác có màu theo đỉnh. */
function thoXay() {
  const P = [],
    M = [];
  const mau = new T.Color();
  const mat = (hex, ...v) => {
    mau.setHex(hex);
    for (let i = 1; i + 1 < v.length; i++)
      for (const p of [v[0], v[i], v[i + 1]]) {
        P.push(...p);
        M.push(mau.r, mau.g, mau.b);
      }
  };
  const hop = (hex, x0, y0, z0, x1, y1, z1, nap = hex) => {
    mat(hex, [x0, y0, z0], [x0, y0, z1], [x0, y1, z1], [x0, y1, z0]);
    mat(hex, [x1, y0, z1], [x1, y0, z0], [x1, y1, z0], [x1, y1, z1]);
    mat(hex, [x1, y0, z0], [x0, y0, z0], [x0, y1, z0], [x1, y1, z0]);
    mat(hex, [x0, y0, z1], [x1, y0, z1], [x1, y1, z1], [x0, y1, z1]);
    mat(nap, [x0, y1, z0], [x0, y1, z1], [x1, y1, z1], [x1, y1, z0]);
  };
  const phang = (hex, x0, z0, x1, z1, y) => mat(hex, [x0, y, z0], [x0, y, z1], [x1, y, z1], [x1, y, z0]);
  /** Nhà mái dốc hai phía, nóc chạy theo x hoặc z. */
  const xuong = (tuong, mai, x0, z0, x1, z1, y, h, doc) => {
    const cao = h + (doc === 'x' ? z1 - z0 : x1 - x0) * 0.055,
      v = 0.5;
    hop(tuong, x0, y, z0, x1, y + h, z1);
    if (doc === 'x') {
      const m = (z0 + z1) / 2;
      for (const x of [x0, x1]) mat(tuong, ...(x === x0 ? [[x, y + h, z0], [x, y + h, z1], [x, y + cao, m]] : [[x, y + h, z1], [x, y + h, z0], [x, y + cao, m]])); // prettier-ignore
      mat(mai, [x0 - v, y + h, z1 + v], [x1 + v, y + h, z1 + v], [x1 + v, y + cao + 0.1, m], [x0 - v, y + cao + 0.1, m]);
      mat(mai, [x1 + v, y + h, z0 - v], [x0 - v, y + h, z0 - v], [x0 - v, y + cao + 0.1, m], [x1 + v, y + cao + 0.1, m]);
    } else {
      const m = (x0 + x1) / 2;
      for (const z of [z0, z1]) mat(tuong, ...(z === z1 ? [[x0, y + h, z], [x1, y + h, z], [m, y + cao, z]] : [[x1, y + h, z], [x0, y + h, z], [m, y + cao, z]])); // prettier-ignore
      mat(mai, [x0 - v, y + h, z0 - v], [x0 - v, y + h, z1 + v], [m, y + cao + 0.1, z1 + v], [m, y + cao + 0.1, z0 - v]);
      mat(mai, [x1 + v, y + h, z1 + v], [x1 + v, y + h, z0 - v], [m, y + cao + 0.1, z0 - v], [m, y + cao + 0.1, z1 + v]);
    }
    // Dải cửa sổ và cửa xe
    const e = 0.06;
    hop(KINH, x0 + 3, y + h * 0.62, z0 - e, x1 - 3, y + h * 0.78, z1 + e);
    hop(KINH, x0 - e, y + h * 0.62, z0 + 3, x1 + e, y + h * 0.78, z1 - 3);
    const zc = (z0 + z1) / 2;
    for (const q of [-0.25, 0.25]) hop(CUA, x0 - e, y, zc + q * (z1 - z0) - 2.2, x1 + e, y + 4.2, zc + q * (z1 - z0) + 2.2);
  };
  const vanPhong = (tuong, x0, z0, x1, z1, y, h) => {
    const n = Math.max(1, Math.round(h / 3.6)),
      t = h / n;
    hop(tuong, x0, y, z0, x1, y + h + 0.6, z1, 0xb4b8b8);
    for (let i = 0; i < n; i++) hop(KINH, x0 - 0.06, y + t * (i + 0.32), z0 - 0.06, x1 + 0.06, y + t * (i + 0.82), z1 + 0.06);
  };
  const bon = (x, z, r, y, h) => {
    const n = 20,
      q = Array.from({ length: n }, (_, i) => [x + r * Math.cos((i * 2 * Math.PI) / n), z - r * Math.sin((i * 2 * Math.PI) / n)]);
    for (let i = 0; i < n; i++) {
      const a = q[i],
        b = q[(i + 1) % n];
      mat(0xd5d9da, [a[0], y, a[1]], [b[0], y, b[1]], [b[0], y + h, b[1]], [a[0], y + h, a[1]]);
      mat(0xc3c9cb, [a[0], y + h, a[1]], [b[0], y + h, b[1]], [x, y + h + r * 0.22, z]);
    }
  };
  const luoi = () => {
    const g = new T.BufferGeometry();
    g.setAttribute('position', new T.Float32BufferAttribute(P, 3));
    g.setAttribute('color', new T.Float32BufferAttribute(M, 3));
    g.computeVertexNormals();
    return g;
  };
  return { hop, phang, xuong, vanPhong, bon, luoi };
}

/** Chia lô quanh khu đất: mỗi lô [x0, z0, x1, z1]. Mặt đường trước nhà chạy theo z ở x = nen.min.x - 40. */
function chiaLo({ nen, lo }, tam, ngau) {
  const x0 = nen.min.x,
    x1 = nen.max.x,
    xa = 330 + Math.max(x1 - x0, nen.max.z - nen.min.z) / 2,
    ds = [];
  const doc = (a, b, tu, toi) => {
    // Lô nối nhau dọc theo z, cách nhau một lối đi
    const h = Math.sign(toi - tu);
    for (let z = tu; (toi - z) * h > 40;) {
      const l = 44 + ngau() * 40;
      ds.push([a, Math.min(z, z + h * l), b, Math.max(z, z + h * l)]);
      z += h * (l + 9);
    }
  };
  const cot = Math.max(1, Math.round((x1 + 2 - (x0 - 28)) / 66)),
    r = (x1 + 2 - (x0 - 28)) / cot;
  for (let i = 0; i < cot; i++) {
    const a = x0 - 28 + i * r;
    doc(a + 2, a + r - 2, lo[3] + 28, tam.z + xa);
    doc(a + 2, a + r - 2, lo[1] - 28, tam.z - xa);
  }
  for (let a = x1 + 40; a < tam.x + xa; a += 84) {
    doc(a, a + 66, tam.z + ngau() * 30, tam.z + xa);
    doc(a, a + 66, tam.z - 9 - ngau() * 10, tam.z - xa);
  }
  for (let b = x0 - 58; b > tam.x - xa; b -= 84) {
    doc(b - 66, b, tam.z + 20, tam.z + xa);
    doc(b - 66, b, tam.z + 11, tam.z - xa);
  }
  return ds;
}

/** Trả về hàm: lô [x0, z0, x1, z1] cao h có che nhà đang dựng hay vướng máy quay ở lúc nào trong phim không. */
function kiemChe(N, tiLe) {
  const { L, nen, hop, lo } = N,
    tia = [];
  for (let i = 0; i <= 90; i++) {
    const o = lp(L.dau, L.cuoi, i / 90),
      { mat } = datMay({ ...N, datNang() {} }, o, tiLe),
      truoc = o > 27 + L.d ? lo[0] : nen.min.x - 8,
      dich = [];
    for (const u of [0, 0.25, 0.5, 0.75, 1]) {
      const x = lp(truoc, nen.max.x + 5, u),
        z = lp(nen.min.z - 5, nen.max.z + 5, u);
      dich.push([x, nen.min.z - 5], [x, nen.max.z + 5], [truoc, z], [nen.max.x + 5, z]);
    }
    tia.push([mat, dich.flatMap(([x, z]) => [new T.Vector3(x, 0, z), new T.Vector3(x, hop.max.y, z)])]);
  }
  const b = new T.Box3(),
    ray = new T.Ray(),
    p = new T.Vector3();
  return ([a0, c0, a1, c1], h) => {
    b.min.set(a0, -1, c0);
    b.max.set(a1, h, c1);
    return tia.some(([mat, dich]) => {
      if (b.distanceToPoint(mat) < 48) return true; // gần máy quay quá thì mái nhà lấp góc hình
      return dich.some((q) => {
        ray.origin.copy(mat);
        ray.direction.subVectors(q, mat).normalize();
        return ray.intersectBox(b, p) && p.distanceTo(mat) < q.distanceTo(mat);
      });
    });
  };
}

/**
 * Dựng khu lân cận vào cảnh s. N: khung nhà như dungNha trả về; yd: cao độ mặt đất.
 * Bóng đổ của khu này in lên một ảnh nhìn từ trên xuống (bản đồ bóng của nắng chỉ đủ nét cho nhà chính); mặt đất đọc ảnh đó.
 */
export function dungLanCan(r, s, N, tam, yd, tiLe) {
  let hat = 20261;
  const ngau = () => (hat = (hat * 16807) % 2147483647) / 2147483647;
  const chon = (a) => a[Math.floor(ngau() * a.length)];
  const che = kiemChe(N, tiLe);
  const nha = thoXay(),
    dat = thoXay();
  const y = yd + 0.12;
  const daXay = [];
  for (const lo of chiaLo(N, tam, ngau)) {
    const [a, c, b, d] = lo,
      kieu = ngau(),
      tuong = chon(TUONG),
      mai = chon(MAI),
      x0 = a + 7,
      x1 = b - 7,
      z0 = c + 6,
      z1 = d - 6,
      w = x1 - x0,
      l = z1 - z0;
    let h = kieu > 0.84 ? 10.8 + (ngau() < 0.4 ? 3.6 : 0) : 6.5 + ngau() * 2.5;
    // Che tầm nhìn thì hạ thấp, vẫn che thì để trống lô.
    const dinh = () => y + h + 3.6;
    if (che([x0, z0, x1, z1], dinh())) h = 4.6;
    if (h === 4.6 && che([x0, z0, x1, z1], dinh())) continue;
    daXay.push(lo);
    dat.phang(SAN, a, c, b, d, y);
    if (kieu > 0.84 && h > 5) {
      nha.vanPhong(tuong, x0 + w * 0.2, z0 + 3, x1 - w * 0.2, z1 - 3, y, h);
    } else if (kieu > 0.7) {
      const R = Math.min(w / 7, l / 7, 6);
      for (let i = 0; i < 3; i++) nha.bon(x0 + R + 1, z0 + l * (0.2 + 0.3 * i), R, y, h);
      nha.xuong(tuong, mai, x0 + 2 * R + 7, z0, x1, z1, y, h, 'z');
    } else if (kieu > 0.42) {
      const g = z0 + l * (0.45 + ngau() * 0.1);
      nha.xuong(tuong, mai, x0, z0, x1, g - 3, y, h, 'x');
      nha.xuong(chon(TUONG), chon(MAI), x0 + w * 0.2, g + 3, x1, z1, y, h * 0.92, 'x');
    } else {
      nha.xuong(tuong, mai, x0 + 10, z0, x1, z1, y, h, l > w - 10 ? 'z' : 'x');
      nha.vanPhong(chon(TUONG), x0, z0 + l * 0.3, x0 + 9, z0 + l * 0.7, y, Math.min(h, 7.2));
    }
  }

  // Đường khu công nghiệp trước nhà có sẵn từ đầu, và đường ngang nối ra sau.
  const xd = N.nen.min.x - 40,
    xa = 900;
  const yn = yd + 0.05;
  dat.phang(NHUA, xd - 6, tam.z - xa, xd + 6, tam.z + xa, yn);
  for (const q of [-5.6, 5.4]) dat.phang(VACH, xd + q, tam.z - xa, xd + q + 0.2, tam.z + xa, yn + 0.02);
  for (let z = -xa; z < xa; z += 7.5) dat.phang(VACH, xd - 0.08, tam.z + z, xd + 0.08, tam.z + z + 3, yn + 0.02);

  // Cây ven đường và mép các lô, chỉ trong tầm nhìn rõ. Bóng của cây là khối tán đơn giản in chung vào ảnh bóng.
  const cay = [],
    tan = thoXay();
  const trong = (x, z) => {
    const R = 3.4;
    if (Math.hypot(x - tam.x, z - tam.z) > 240 || che([x - R, z - R, x + R, z + R], y + 8)) return;
    const k = 0.8 + ngau() * 0.35;
    cay.push(
      new T.Matrix4()
        .makeRotationY(ngau() * 6.3)
        .scale(new T.Vector3(k, k, k))
        .setPosition(x, y, z),
    );
    tan.bon(x, z, 2.5 * k, y + 2.2 * k, 3.6 * k);
  };
  for (let z = -230; z < 235; z += 17) {
    trong(xd - 10.5, tam.z + z);
    if (tam.z + z < N.lo[1] - 6 || tam.z + z > N.lo[3] + 6) trong(xd + 10.5, tam.z + z);
  }
  for (const [a, c, b, d] of daXay) for (let x = a + 6; x < b - 4; x += 15) for (const z of [c + 3, d - 3]) if (ngau() < 0.6) trong(x, z);

  const gNha = nha.luoi(),
    vl = new T.MeshStandardMaterial({ vertexColors: true, roughness: 0.82 }),
    khoi = new T.Mesh(gNha, vl);
  khoi.receiveShadow = true;

  const nua = 330 + Math.max(N.nen.max.x - N.nen.min.x, N.nen.max.z - N.nen.min.z) / 2 + 60;
  const anh = new T.WebGLRenderTarget(RONG_BONG, RONG_BONG, { depthBuffer: false });
  const U = { bongLc: { value: anh.texture }, ovLc: { value: new T.Vector3(tam.x, tam.z, nua) }, damLc: { value: 0.6 } };
  const canhBong = new T.Scene(),
    camBong = new T.OrthographicCamera(-1, 1, 1, -1, 0, 1),
    huong = { value: new T.Vector3(0, 1, 0) };
  const vlBong = new T.ShaderMaterial({
    side: T.DoubleSide,
    depthTest: false,
    uniforms: { h: huong, ov: U.ovLc, y: { value: y } },
    vertexShader: 'uniform vec3 h,ov;uniform float y;void main(){vec2 q=position.xz-h.xz/max(h.y,.2)*(position.y-y);gl_Position=vec4((q-ov.xy)/ov.z,0.,1.);}',
    fragmentShader: 'void main(){gl_FragColor=vec4(1.);}',
  });
  for (const g of [gNha, tan.luoi()]) {
    const m = new T.Mesh(g, vlBong);
    m.frustumCulled = false;
    canhBong.add(m);
  }
  /** Cho vật liệu mặt đất đọc ảnh bóng; vP là toạ độ trong cảnh. */
  const nhanBong = (sh) => {
    Object.assign(sh.uniforms, U);
    sh.fragmentShader = sh.fragmentShader.replace('#include <common>', '#include <common>\nuniform sampler2D bongLc;uniform vec3 ovLc;uniform float damLc;').replace('#include <roughnessmap_fragment>', '#include <roughnessmap_fragment>\ndiffuseColor.rgb*=1.-damLc*texture2D(bongLc,(vP.xz-ovLc.xy)/ovLc.z*.5+.5).r;');
  };
  const vlSan = new T.MeshStandardMaterial({ vertexColors: true, roughness: 0.92 });
  vlSan.onBeforeCompile = (sh) => {
    sh.vertexShader = sh.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vP;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvP=position;');
    sh.fragmentShader = sh.fragmentShader.replace('#include <common>', '#include <common>\nvarying vec3 vP;');
    nhanBong(sh);
  };
  const san = new T.Mesh(dat.luoi(), vlSan);
  san.receiveShadow = true;
  san.frustumCulled = khoi.frustumCulled = false;
  s.add(khoi, san);

  return {
    so: daXay.length,
    cay,
    nhanBong,
    /** Vẽ lại bóng khi nắng đổi hướng; may 0..1: trời nhiều mây thì bóng nhạt. */
    datNang(h, may) {
      huong.value.copy(h);
      U.damLc.value = lp(0.62, 0.12, may);
      r.setRenderTarget(anh);
      r.clear();
      r.render(canhBong, camBong);
      r.setRenderTarget(null);
    },
  };
}
