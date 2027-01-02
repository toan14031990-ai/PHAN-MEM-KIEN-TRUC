// Khu công nghiệp xung quanh khu đất: lô nhà máy, kho, văn phòng có sân, hàng rào; đường nội bộ, vỉa hè, đèn, xe chạy. Chỉ là bối cảnh, không thuộc công trình.
import * as T from 'three';
import { datMay } from './hinh.js';
import { lp } from './chung.js';
import { CO, DUONG, HE, M, VACH, bangTen, boNha, thoXay, veMat } from './xuong-lan-can.js';

const RONG_BONG = 2048,
  SAU = 62; // chiều sâu một lô

/**
 * Chia khu quanh khu đất theo ô như khu công nghiệp: cứ hai dãy lô quay lưng vào nhau thì tới một đường.
 * lô: [x0, z0, x1, z1, quay] với quay = 1 khi mặt lô ở cạnh x0, -1 khi ở cạnh x1. Đường trước nhà chạy theo z ở x = nen.min.x - 40.
 */
function chiaKhu({ nen, lo }, tam, ngau) {
  const xd = nen.min.x - 40,
    xs = Math.max(nen.max.x + 31, lo[2] + 12),
    xa = 330 + Math.max(nen.max.x - nen.min.x, nen.max.z - nen.min.z) / 2,
    lots = [],
    doc = [xs],
    ngang = [];
  // Hàng lô theo z: trên và dưới khu đất, và phần giữa ngang với khu đất.
  const hang = (tu, h) => {
    const ds = [];
    for (let z = tu, i = 0; Math.abs(z - tam.z) < xa; i++) {
      const l = 50 + ngau() * 34;
      ds.push(h > 0 ? [z, z + l] : [z - l, z]);
      z += h * l;
      if (i % 2 === 0) ngang.push(z + h * 9);
      z += h * (i % 2 === 0 ? 18 : 1.5);
    }
    return ds;
  };
  const tren = hang(lo[3] + 28, 1),
    duoi = hang(lo[1] - 28, -1),
    a = lo[1] - 26.5,
    b = lo[3] + 26.5,
    n = Math.max(1, Math.round((b - a) / 66)),
    giua = Array.from({ length: n }, (_, i) => [lp(a, b, i / n) + 0.75, lp(a, b, (i + 1) / n) - 0.75]);
  const cot = (x, quay, hg) => hg.forEach(([z0, z1]) => lots.push([x, z0, x + SAU, z1, quay]));
  // Dãy hai bên khu đất: từ đường trước nhà tới đường phía sau.
  const s0 = xd + 13,
    s1 = xs - 9,
    m = Math.max(1, Math.round((s1 - s0) / 66)),
    w = (s1 - s0) / m;
  for (let i = 0; i < m; i++) for (const [z0, z1] of [...tren, ...duoi]) lots.push([s0 + i * w, z0, s0 + (i + 1) * w - (i < m - 1 ? 1.5 : 0), z1, i === m - 1 && m > 1 ? -1 : 1]);
  const ca = [...tren, ...giua, ...duoi];
  for (let x = xs + 9; x < tam.x + xa;) {
    cot(x, 1, ca);
    x += SAU + 1.5;
    cot(x, -1, ca);
    x += SAU + 9;
    doc.push(x);
    x += 9;
  }
  for (let x = xd - 13; x > tam.x - xa;) {
    cot(x - SAU, -1, ca);
    x -= SAU + 1.5;
    cot(x - SAU, 1, ca);
    x -= SAU + 9;
    doc.push(x);
    x -= 9;
  }
  return { lots, doc, ngang, xd, x0: tam.x - xa - 140, x1: tam.x + xa + 140, z0: tam.z - xa - 120, z1: tam.z + xa + 120 };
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
  return ([a0, c0, a1, c1], h, gan = 48) => {
    b.min.set(a0, -1, c0);
    b.max.set(a1, h, c1);
    return tia.some(([mat, dich]) => {
      if (b.distanceToPoint(mat) < gan) return true; // gần máy quay quá thì mái nhà lấp góc hình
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
  const che = kiemChe(N, tiLe),
    nha = thoXay(),
    dat = thoXay(),
    chu = bangTen(),
    y = yd + 0.12,
    khu = chiaKhu(N, tam, ngau),
    xay = boNha(nha, chu, ngau, y),
    xe = [],
    chay = [];
  let so = 0;

  // Lô gần xây trước để số xe đỗ có hạn dồn vào chỗ nhìn rõ.
  const xaTam = ([x0, z0, x1, z1]) => Math.hypot((x0 + x1) / 2 - tam.x, (z0 + z1) / 2 - tam.z);
  khu.lots.sort((p, q) => xaTam(p) - xaTam(q));
  for (const [x0, z0, x1, z1, quay] of khu.lots) {
    const sau = x1 - x0,
      dai = z1 - z0;
    // Che tầm nhìn thì hạ thấp, vẫn che thì chỉ làm bãi, vẫn vướng thì để đất trống.
    const o = [x0 + 6, z0 + 5, x1 - 6, z1 - 5];
    let h = 7.5 + ngau() * 3.5;
    if (che(o, y + h + 4)) h = 5.4;
    if (h < 6 && che(o, y + h + 3)) h = 0;
    const thap = !h && che(o, y + 3, 30);
    if (thap && che(o, y + 1.7, 14)) continue;
    so++;
    const g = [quay > 0 ? x0 : x1, quay > 0 ? z0 : z1, quay];
    nha.datGoc(...g);
    dat.datGoc(...g);
    const zc = dai * (0.3 + ngau() * 0.4),
      nhua = ngau() < 0.4;
    dat.phang(nhua ? M.NHUA : M.SAN, nhua ? 0x6a6d6e : 0xb1afa8, 0, 0, sau, dai, y);
    // Dải cỏ sau hàng rào, vỉa hè và lối vào trước cổng
    for (const [a, b] of [[0.4, zc - 5.5], [zc + 9, dai - 0.5]]) if (b > a) dat.phang(M.CO, CO, 0.4, a, 3.6, b, y + 0.04); // prettier-ignore
    dat.phang(M.CO, CO, sau - 3, 0.5, sau - 0.4, dai - 0.5, y + 0.04);
    dat.phang(M.SAN, HE, -3.4, -1, -0.6, zc - 5.5, y);
    dat.phang(M.SAN, HE, -3.4, zc + 5.5, -0.6, dai + 1, y);
    dat.phang(M.NHUA, DUONG, -7.2, zc - 5.5, 0.3, zc + 5.5, y + 0.015);
    xay.rao(sau, dai, zc);
    const gan = Math.hypot((x0 + x1) / 2 - tam.x, (z0 + z1) / 2 - tam.z) < 210;
    const doXe = (x, z, n) => {
      // Ô đỗ quay đầu ra đường, có vạch; xe đậu so le
      for (let i = 0; i <= n; i++) dat.phang(M.TRON, 0xe4e4de, x, z + i * 2.6 - 0.05, x + 5, z + i * 2.6 + 0.05, y + 0.05);
      if (gan)
        for (let i = 0; i < n; i++)
          if (ngau() < 0.5 && xe.length < 130) {
            const [a, b, k] = nha.raNgoai(x + 2.5, z + (i + 0.5) * 2.6);
            xe.push(new T.Matrix4().makeRotationY(k > 0 === ngau() < 0.7 ? Math.PI : 0).setPosition(a, y + 0.02, b));
          }
    };
    const kieu = ngau(),
      bx = sau - 4.5,
      c = 4.5;
    if (!h) {
      // Bãi thùng hàng hoặc bãi xe
      if (kieu < 0.5 && !thap) for (let x = 20; x < sau - 17; x += 15) for (let z = 6; z < dai - 9; z += ngau() < 0.2 ? 6 : 2.7) xay.thungHang(x, z, 1, true);
      else for (let x = 9; x < sau - 12; x += 17) doXe(x, 5, Math.floor((dai - 10) / 2.6));
    } else if (kieu < 0.42) {
      // Nhà máy có khối văn phòng phía trước
      const vz = zc < dai / 2 ? [dai - c - Math.min(26, dai * 0.45), dai - c] : [c, c + Math.min(26, dai * 0.45)];
      xay.xuong(21, c, bx, dai - c, h, { cong: 3 });
      xay.vanPhong(11.5, vz[0], 21, vz[1], h > 7.4 ? 2 : 1);
      doXe(5, vz[0], Math.floor((vz[1] - vz[0]) / 2.6));
    } else if (kieu < 0.68) {
      // Kho: dãy cửa nhập hàng, xe thùng đang lùi vào
      xay.xuong(25, c, bx, dai - c, h, { kho: true });
      if (zc > dai / 2 + 6) doXe(5, 2, 5);
    } else if (kieu < 0.84 && h > 6) {
      xay.vanPhong(16, c + 2, sau * 0.62, dai - c - 2, h > 9.4 ? 3 : 2, { kieu: ngau() });
      xay.xuong(sau * 0.62 + 2, c, bx, dai - c, 6.5, { truoc: false, cong: 0 });
      doXe(5, zc > dai / 2 ? 5 : zc + 11, Math.floor(Math.min(dai - zc - 14, 26) / 2.6));
    } else {
      // Hai xưởng nhỏ, bồn chứa và bãi thùng hàng
      const d = dai * (0.46 + ngau() * 0.08);
      xay.xuong(18, c, bx, d - 3, h, { cong: 1 });
      xay.xuong(26, d + 3, bx, dai - c, h * 0.9, { cong: 2 });
      for (const x of [9, 16.5]) xay.bon(x, zc > dai / 2 ? 8 : dai - 8, 2.8, Math.min(8, h));
    }
  }
  for (const t of [nha, dat]) t.datGoc(0, 0);

  // Đường: trước nhà rộng 12 m, đường nội bộ rộng 8 m; vạch, đèn hai bên.
  const yn = yd + 0.05,
    { xd } = khu,
    giao = (ds, q, r) => ds.some((v) => Math.abs(v - q) < r);
  const cot = (x, z, dx) => {
    if (Math.hypot(x - tam.x, z - tam.z) > 420 || che([x - 0.5, z - 0.5, x + 0.5, z + 0.5], y + 8.6, 26)) return;
    nha.hop(M.TRON, 0x9ba2a6, x - 0.07, y, z - 0.07, x + 0.07, y + 8.5, z + 0.07);
    nha.hop(M.TRON, 0x9ba2a6, Math.min(x, x + dx), y + 8.4, z - 0.05, Math.max(x, x + dx), y + 8.5, z + 0.05);
    nha.hop(M.TRON, 0xe9e9e4, x + dx * 0.98 - 0.35, y + 8.3, z - 0.14, x + dx * 0.98 + 0.35, y + 8.42, z + 0.14);
  };
  const docZ = (x, nua) => {
    dat.phang(M.NHUA, DUONG, x - nua, khu.z0 - 400, x + nua, khu.z1 + 400, yn);
    for (const q of nua > 5 ? [-nua + 0.4, nua - 0.6] : []) dat.phang(M.TRON, VACH, x + q, khu.z0 - 400, x + q + 0.2, khu.z1 + 400, yn + 0.025);
    for (let z = khu.z0 - 300; z < khu.z1 + 300; z += 7.5) if (!giao(khu.ngang, z + 1.5, 8)) dat.phang(M.TRON, VACH, x - 0.08, z, x + 0.08, z + 3, yn + 0.025);
    // Trước khu đất của nhà không dựng đèn: chỗ đó là vỉa hè của công trình.
    const vuong = (z, ben) => giao(khu.ngang, z, 9) || (x === xd && ben > 0 && z > N.lo[1] - 6 && z < N.lo[3] + 6);
    for (let z = khu.z0 + 60; z < khu.z1 - 60; z += 36)
      for (const ben of [-1, 1]) {
        if (vuong(z, ben)) continue;
        cot(x + ben * (nua + 0.9), z, -ben * 2);
      }
  };
  docZ(xd, 6);
  for (const x of khu.doc) docZ(x, 4);
  // Xe chạy trên đường, đi bên phải: [x, z lúc đầu, tốc độ m/s, chiều]
  for (const [x, lech, n] of [[xd, 2.9, 7], [khu.doc[0], 2, 3], ...khu.doc.slice(1, 4).map((q) => [q, 2, 2])]) for (const chieu of [-1, 1]) for (let i = 0; i < n; i++) chay.push([x - chieu * lech, ((i + ngau() * 0.7) / n) * 700, 9 + ngau() * 3, chieu]); // prettier-ignore
  for (const z of khu.ngang) {
    dat.phang(M.NHUA, DUONG, khu.x0, z - 4, khu.x1, z + 4, yn + 0.005);
    for (let x = khu.x0; x < khu.x1; x += 7.5) if (!giao([xd, ...khu.doc], x + 1.5, 9)) dat.phang(M.TRON, VACH, x, z - 0.08, x + 3, z + 0.08, yn + 0.03);
  }

  const gNha = nha.luoi(),
    khoi = new T.Mesh(gNha, veMat(y));
  khoi.receiveShadow = true;
  const bang = chu.luoi();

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
  for (const g of [gNha]) {
    const m = new T.Mesh(g, vlBong);
    m.frustumCulled = false;
    canhBong.add(m);
  }
  /** Cho vật liệu mặt đất đọc ảnh bóng; vP là toạ độ trong cảnh. */
  const nhanBong = (sh) => {
    Object.assign(sh.uniforms, U);
    sh.fragmentShader = sh.fragmentShader.replace('#include <common>', '#include <common>\nuniform sampler2D bongLc;uniform vec3 ovLc;uniform float damLc;').replace('#include <roughnessmap_fragment>', '#include <roughnessmap_fragment>\ndiffuseColor.rgb*=1.-damLc*texture2D(bongLc,(vP.xz-ovLc.xy)/ovLc.z*.5+.5).r;');
  };
  const vlSan = veMat(y, nhanBong);
  const san = new T.Mesh(dat.luoi(), vlSan);
  san.receiveShadow = true;
  san.frustumCulled = khoi.frustumCulled = false;
  s.add(khoi, san, bang);

  return {
    so,
    xe,
    chay,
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
