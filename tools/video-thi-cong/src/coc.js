// Quy trình cọc ép: xe chở cọc tới, cẩu hạ xuống bãi, máy ép robot cẩu cọc, ép, hàn nối đoạn; đào móng xong thì đập đầu cọc.
import * as T from 'three';
import * as K from './may.js';
import { duong, dat, em, kep, lp, ra, sg, vao } from './chung.js';

const MAT_KEP = 3.5, // cao độ mối nối hai đoạn cọc, trên sàn máy
  DINH_THAP = 6.5, // đáy cọc phải nhấc qua đỉnh tháp ép
  NHO = 0.25, // đầu cọc nhô khỏi mặt đất khi ép xong
  CAN = 14.2,
  XC = 3.9, // tâm cẩu trên máy
  ZX = 6.6, // đống cọc cách tim máy
  LONG = 0.29; // bán kính lòng rỗng của cọc tròn, so với đường kính
const V = K.VL;

/** Thân cọc nằm giữa hai điểm a, b: cọc vuông đặc, hoặc cọc tròn ly tâm rỗng giữa; hai đầu có mặt bích thép. */
function thanCoc(g, { canh, tron }, a, b) {
  const A = new T.Vector3(...a),
    h = new T.Vector3(...b).sub(A),
    L = h.length(),
    q = new T.Quaternion().setFromUnitVectors(new T.Vector3(0, 1, 0), h.clone().normalize());
  const them = (hinh, m, tu) => {
    const v = new T.Mesh(hinh, m);
    v.quaternion.copy(q);
    v.position.copy(A).addScaledVector(h, tu / L);
    g.add(v);
  };
  const khuc = (r, l) => (tron ? new T.CylinderGeometry(r, r, l, 28) : new T.BoxGeometry(2 * r, l, 2 * r));
  them(khuc(canh / 2, L), V.cocMoi, L / 2);
  for (const y of [0.08, L - 0.08]) them(khuc(canh / 2 + 0.008, 0.17), V.xam, y);
  if (tron) for (const y of [0, L]) them(new T.CylinderGeometry(canh * LONG, canh * LONG, 0.02, 24), V.den, y);
}

/** Máy ép robot: sàn trên chân bước, đối trọng, tháp kẹp ở giữa (gốc toạ độ), cẩu nhỏ ở đầu +x. */
function mayEp(s, ck) {
  const { canh, dai, tron } = ck;
  const g = new T.Group();
  for (const z of [-2.75, 2.75]) {
    K.hop(g, V.den, 11.6, 0.42, 1.05, 0, 0.22, z, 0.08);
    for (const x of [-4.3, 4.3]) K.ong(g, V.thep, [x, 0.4, z], [x, 1.5, z], 0.17, 12);
  }
  for (const x of [-2.7, 2.7]) K.hop(g, V.xam, 1.3, 0.36, 4, x, 0.19, 0, 0.06);
  for (const z of [-1.9, 1.9]) K.hop(g, V.xanh, 11, 0.55, 2.5, 0, 1.6, z, 0.05);
  for (const x of [-3.1, 3.1]) K.hop(g, V.xanh, 4.8, 0.55, 1.5, x, 1.6, 0, 0.05);
  for (const z of [-2.35, 2.35]) for (let t = 0; t < 2; t++) for (let i = 0; i < 6 - t; i++) K.hop(g, V.xamNhat, 0.94, 0.9, 1.45, -4.6 + i + t * 0.5, 2.35 + t * 0.93, z, 0.05);
  for (const z of [-3.12, 3.12]) {
    K.ong(g, V.vang, [2, 2.9, z], [5.4, 2.9, z], 0.03, 5);
    for (const x of [2, 3.1, 4.2, 5.4]) K.ong(g, V.vang, [x, 1.85, z], [x, 2.9, z], 0.03, 5);
  }
  for (const a of [-0.95, 0.95]) for (const b of [-0.95, 0.95]) K.ong(g, V.vang, [a, 1.8, b], [a, 6, b], 0.13, 10);
  for (const a of [-0.95, 0.95]) {
    K.hop(g, V.vang, 0.3, 0.34, 2.3, a, 6, 0, 0.04);
    K.hop(g, V.vang, 2.3, 0.34, 0.3, 0, 6, a, 0.04);
  }
  K.cabin(g, -5.4, 1.9, 0, 1.6, 1.9, 1.7, V.trang);
  K.ong(g, V.den, [XC, 1.85, 0], [XC, 2.5, 0], 0.75, 20);
  const kepCoc = K.nhom(g);
  const ho = canh / 2 + 0.03,
    dayKep = 0.75 - ho;
  for (const q of [-1, 1]) {
    K.hop(kepCoc, V.vangDam, 1.5, 0.85, dayKep, 0, 0, q * (ho + dayKep / 2), 0.05);
    K.hop(kepCoc, V.vangDam, dayKep, 0.85, 2 * ho, q * (ho + dayKep / 2), 0, 0, 0.01);
  }
  const t = K.nhom(g, XC, 2.5, 0);
  K.hop(t, V.xanh, 2.4, 0.9, 1.5, -0.4, 0.5, 0, 0.08);
  const c = K.nhom(t, 0, 0.9, 0);
  K.hop(c, V.xanh, 8, 0.5, 0.44, 4, 0, 0);
  K.hop(c, V.trang, CAN - 7.5, 0.34, 0.3, (CAN + 7.5) / 2, 0, 0);
  K.gop(g);
  K.noi(s, t, [1, 0.3, 0], c, [4.6, -0.2, 0], 0.08, V.thep, 0.13);
  // Cọc: gốc ở đầu trên, thân thòng xuống.
  const doan = () => {
    const q = new T.Group();
    thanCoc(q, ck, [0, 0, 0], [0, -dai, 0]);
    K.gop(q);
    s.add(q);
    return q;
  };
  const moi = doan(),
    duoi = doan(),
    moc = new T.Group();
  // Đoạn đầu tiên có mũi cọc.
  const mui = new T.Mesh(new T.ConeGeometry(canh * (tron ? 0.5 : 0.7), canh * 1.1, tron ? 28 : 4).rotateX(Math.PI), V.xam);
  if (!tron) mui.rotation.y = Math.PI / 4;
  mui.position.y = -dai - canh * 0.55;
  mui.castShadow = true;
  moi.add(mui);
  K.hop(moc, V.den, 0.26, 0.42, 0.26, 0, 0.25, 0, 0.05);
  s.add(moc);
  K.noi(s, c, [CAN - 0.1, -0.2, 0], moc, [0, 0.4, 0], 0.03, V.den);
  const lua = new T.Mesh(new T.SphereGeometry(0.22, 10, 8), new T.MeshBasicMaterial({ color: new T.Color(14, 15, 18) }));
  s.add(lua);
  const p = new T.Vector3();
  return {
    g,
    hien(v) {
      g.visible = moc.visible = v;
      if (!v) moi.visible = duoi.visible = lua.visible = false;
    },
    /** u: phần chu kỳ của một đoạn cọc 0..1, âm là đang đi; noi: có đoạn dưới; cuoi: đoạn trên cùng; r: giây thật. */
    ep(u, noi, cuoi, r) {
      const { x, y, z } = g.position,
        di = u < 0,
        w = kep(u);
      const nhac = em(sg(w, 0, 0.24)),
        xoay = em(sg(w, 0.24, 0.36)),
        ha = em(sg(w, 0.36, 0.45)),
        ve = em(sg(w, 0.6, 0.85));
      const bd = noi ? 0.58 : 0.46,
        kt = cuoi ? NHO : MAT_KEP,
        day0 = noi ? MAT_KEP : canh;
      // Ép theo từng hành trình: kẹp hạ cùng cọc rồi nhả, rút lên.
      const h = kep((w - bd) / (0.99 - bd)) * 4,
        nh = Math.min(3, Math.floor(h)),
        f = h - nh,
        xuong = kep(f / 0.72),
        sau = w >= 0.99 ? 1 : (nh + em(xuong)) / 4;
      kepCoc.position.y = 4.6 - (w > bd && w < 0.99 ? 1.5 * (f < 0.72 ? em(xuong) : 1 - em((f - 0.72) / 0.28)) : 0);
      const dinhDau = day0 + dai;
      let dinh = lp(lp(0.95, dai + DINH_THAP, nhac), dinhDau, ha);
      if (w > bd) dinh = lp(dinhDau, kt, sau);
      const q = lp(-Math.PI / 2, -Math.PI, xoay * (1 - ve));
      const tam = xoay > 0 ? lp(ZX, XC, xoay * (1 - ve)) : ZX;
      t.rotation.y = q;
      c.rotation.z = Math.acos(kep(tam / CAN, 0.05, 0.98));
      g.updateMatrixWorld(true);
      p.set(CAN - 0.1, -0.2, 0).applyMatrix4(c.matrixWorld);
      // Lúc nhấc, đuôi cọc tì trên đống tới khi cọc đứng thẳng.
      const ngang = Math.acos(kep((dinh - 0.95) / dai));
      moi.visible = !di;
      mui.visible = !noi;
      if (ha > 0) moi.position.set(x, y + dinh, z);
      else moi.position.set(p.x, y + dinh, p.z);
      moi.rotation.z = w < 0.24 ? ngang : 0;
      moc.position.set(p.x, w < 0.52 && !di ? y + dinh : y + lp(dinhDau, 4, ve), p.z);
      if (di) moc.position.y = y + 9;
      duoi.visible = !di && noi;
      duoi.position.set(x, moi.position.y - dai, z);
      if (w <= bd) duoi.position.y = y + MAT_KEP;
      const han = !di && noi && w > 0.45 && w < bd;
      lua.visible = han && Math.sin(r * 47) > -0.35;
      lua.position.set(x - 0.2, y + MAT_KEP, z + 0.2 * Math.sign(Math.sin(r * 9)));
    },
  };
}

/** Xe đầu kéo chở cọc; cho(n): số bó còn trên xe. */
function xeCoc(mau, ck) {
  const { canh, dai } = ck;
  const g = new T.Group();
  K.khungXe(g, mau);
  const L = Math.max(8.4, dai + 0.6),
    x = 1.7 - L / 2;
  K.hop(g, V.xam, L, 0.24, 2.4, x, 1.24, 0, 0.03);
  for (const q of [1.5, 2.8]) for (const z of [-1.08, 1.08]) K.banh(g, 1.7 - L + q, z, 0.5, 0.3, 2);
  K.gop(g);
  const bo = [0, 1, 2, 3].map((i) => {
    const b = boCoc(ck);
    b.position.set(x, 1.42 + (i >> 1) * (canh + 0.12), (i % 2 ? 1 : -1) * 0.58);
    g.add(b);
    return b;
  });
  return { g, tai: [x, 1.42], cho: (n) => bo.forEach((b, i) => (b.visible = i < n)) };
}
/** Một bó hai cây cọc nằm, kê gỗ. */
function boCoc(ck) {
  const { canh, dai } = ck;
  const g = new T.Group();
  for (const z of [-0.6, 0.6]) thanCoc(g, ck, [-dai / 2, canh / 2 + 0.06, z * (canh + 0.14)], [dai / 2, canh / 2 + 0.06, z * (canh + 0.14)]);
  for (const x of [-0.3, 0.3]) K.hop(g, V.go, 0.12, 0.08, 2.6 * canh + 0.4, x * dai, 0.03, 0, 0.01);
  return K.gop(g);
}

/**
 * @param X như dungCanh; X.coc: các cọc {x, z, dinh, dai, canh, tron}, mét; cọc tròn thì canh là đường kính
 * @param N hàm thêm thợ (x, z, y, từ, tới, bán kính)
 * @returns hàm vẽ (o, r); không có cọc thì null
 */
export function dungCoc(s, X, L, { them, vaoRa, DS, XA }, N) {
  const { x0, x1, z0, z1, yd, yh, coc } = X;
  if (!coc.length) return null;
  const { ep: EP, dap: DAP } = L.coc,
    Lx = x1 - x0,
    Lz = z1 - z0,
    canh = coc[0].canh,
    nDoan = Math.max(1, Math.ceil(coc[0].dai / 11.7)),
    dai = kep(coc[0].dai / nDoan, 4, 11.7),
    tron = coc[0].tron,
    ck = { canh, dai, tron };

  // ── máy ép: mỗi máy một dải dọc nhà, từ mặt tiền ra sau; điểm dừng đầu quay đủ các đoạn cọc, các điểm sau chỉ đoạn cuối
  const nMay = kep(Math.round(Lz / 22), 1, 3),
    nDung = kep(Math.round(Lx / 20), 2, 5),
    DAU = 5.2;
  const may = Array.from({ length: nMay }, (_, i) => {
    const z = z1 - (Lz * (i + 0.5)) / nMay;
    const dung = Array.from({ length: nDung }, (_, k) => {
      const x = lp(x0 + 1.5, x1 - Math.min(7, Lx * 0.15), k / (nDung - 1));
      return coc.reduce((a, b) => (Math.hypot(b.x - x, (b.z - z) * 1.5) < Math.hypot(a.x - x, (a.z - z) * 1.5) ? b : a));
    });
    const m = them(mayEp(s, ck));
    const dong = dung.map((q) => {
      const g = new T.Group();
      const bo = [0, 1, 2, 3].map((j) => {
        const b = boCoc(ck);
        b.position.set(0, (j >> 1) * (canh + 0.12), (j % 2 ? 1 : -1) * 0.58);
        g.add(b);
        return b;
      });
      g.position.set(q.x + XC + dai / 2, yd, q.z + ZX);
      s.add(g);
      return { g, bo };
    });
    return { m, dung, dong, lech: i * 0.22 };
  });
  const T0 = EP[0],
    T1 = EP[1] - 0.5,
    bat = (k) => (k === 0 ? T0 : T0 + DAU + ((T1 - T0 - DAU) * (k - 1)) / (nDung - 1));
  /** Máy đang ở đâu, đoạn cọc nào, tới đâu của chu kỳ. */
  const luc = (m, o) => {
    const t = kep(o - m.lech, T0, T1 - 0.001);
    let k = 0;
    while (k < nDung - 1 && t >= bat(k + 1)) k++;
    const p = m.dung[k],
      f = (t - bat(k)) / (bat(k + 1) - bat(k));
    if (k === 0) {
      const u = f * nDoan,
        n = Math.floor(u);
      return { x: p.x, z: p.z, u: u - n, noi: n > 0, cuoi: n === nDoan - 1, k };
    }
    const a = m.dung[k - 1],
      e = em(sg(f, 0, 0.26));
    return { x: lp(a.x, p.x, e), z: lp(a.z, p.z, e), u: f < 0.26 ? -1 : (f - 0.26) / 0.74, noi: nDoan > 1, cuoi: true, k };
  };

  // ── đầu cọc: nhô khỏi đất khi ép xong, đào móng thì lộ ra, đập tới cao độ thiết kế còn thép chờ
  const tao = (g, m) => {
    const a = new T.InstancedMesh(g, m, coc.length);
    a.castShadow = a.receiveShadow = true;
    a.frustumCulled = false;
    s.add(a);
    return a;
  };
  const khoi = () => (tron ? new T.CylinderGeometry(0.5, 0.5, 1, 20) : new T.BoxGeometry(1, 1, 1));
  const than = tao(khoi().translate(0, -0.5, 0), V.cocMoi),
    khuc = tao(khoi(), V.cocMoi),
    lo = tron ? tao(new T.CylinderGeometry(LONG, LONG, 0.01, 20), V.den) : null; // lòng cọc nhìn từ trên
  const gThep = new T.Group();
  // Cọc vuông chừa thép chủ; cọc tròn đặt lồng thép vào lòng cọc rồi đổ bê tông đầu cọc.
  const cot = tron ? [0, 1, 2, 3, 4, 5].map((i) => [Math.cos((i * Math.PI) / 3) * 0.24, Math.sin((i * Math.PI) / 3) * 0.24]) : [-0.36, 0.36].flatMap((a) => [-0.36, 0.36].map((b) => [a, b]));
  for (const [a, b] of cot) K.ong(gThep, V.dam2, [a * canh, 0, b * canh], [a * canh * 1.3, 0.5, b * canh * 1.3], 0.016, 5);
  K.gop(gThep);
  const thep = tao(gThep.children[0].geometry, V.dam2);
  const lan = (c) => kep(Math.floor(((z1 - c.z) / Lz) * nMay), 0, nMay - 1);
  const Ds = coc.map((c, i) => {
    const w = Math.sin(i * 12.9898) * 43758.5453,
      ng = w - Math.floor(w);
    return { ...c, m: may[lan(c)], ng, dap: lp(DAP[0], DAP[1] - 0.5, kep((c.x - x0) / Lx)) + ng * 0.25 };
  });

  // ── bãi cọc, xe chở, cẩu bốc xuống ở bên phải nhà
  const xc = x0 + Math.min(Lx * 0.42, 34),
    zc = z1 + 11,
    cau = them(K.cau(s, V.vang)),
    treo = boCoc(ck);
  treo.position.y = -3.6;
  for (const q of [-1, 1]) K.ong(treo, V.den, [q * dai * 0.3, 0.4, 0], [0, 3.4, 0], 0.03, 5);
  K.gop(treo);
  cau.mc.add(treo);
  const diCau = vaoRa(cau, xc, zc, L.dau - 3, L.dau - 1, EP[1] - 1.2, DAP[0], 9);
  const RT = 13;
  const bai = [];
  for (let i = 0; i < 8; i++) {
    const b = boCoc(ck);
    b.position.set(xc - RT, yd + (i >> 2) * (canh + 0.12), zc - 1.9 + (i % 4) * 1.25);
    s.add(b);
    bai.push(b);
  }
  const CH = 1.05, // giờ phim một mã cẩu
    chuyen = [L.dau + 1.3, L.dau + 7.4]; // lúc bắt đầu bốc từng xe
  const xe = chuyen.map((t, i) => {
    const m = them(xeCoc(i ? V.trang : V.xanh, ck));
    return { m, t, di: vaoRa(m, xc + RT - m.tai[0], zc, t - (i ? 1.9 : 5), t - 0.1, t + 4 * CH, t + 4 * CH + 1.7, 11) };
  });
  const O = new T.Matrix4().makeScale(0, 0, 0),
    M = new T.Matrix4(),
    Q = new T.Matrix4();

  // ── thợ: quanh máy ép, móc cáp ở bãi, đập đầu cọc
  for (const m of may)
    m.dung.forEach((q, k) => {
      for (const [a, b] of [[-3.4, 4.6], [2, -4.9], [7.4, 4.9]]) N(q.x + a, q.z + b, yd, bat(k) + m.lech, (k < nDung - 1 ? bat(k + 1) : T1) + m.lech, 0.5); // prettier-ignore
      N(q.x + 1.5, q.z + 0.5, yd + 1.9, bat(k) + m.lech + (k ? 0.5 : 0), (k < nDung - 1 ? bat(k + 1) : T1) + m.lech - 0.1, 0.1);
    });
  for (const [a, b] of [[RT - 5, -2.6], [RT + 4, 2.8], [-RT + 5.2, -3.4], [-RT - 5, 3.6]]) N(xc + a, zc + b, yd, L.dau, EP[1] - 1.5, 0.7); // prettier-ignore
  const buoc = Math.max(1, Math.round(coc.length / 46));
  Ds.forEach((c, i) => {
    if (i % buoc === 0) N(c.x + 0.75, c.z + 0.3, yh + 0.05, c.dap - 0.55, c.dap + 0.75, 0.12);
  });

  return (o, r) => {
    for (const m of may) {
      const v = luc(m, o),
        het = o > T1 + m.lech;
      m.m.hien(o < DAP[0]);
      m.x = het ? 1e3 : v.x - 0.05;
      if (!het) dat(m.m, [v.x, v.z, 0]);
      else {
        const p = m.dung[nDung - 1];
        dat(m.m, [...duong([[p.x, p.z], [DS, p.z], [DS, XA]])(ra(o, T1 + m.lech, DAP[0])).slice(0, 2), 0]); // prettier-ignore
      }
      if (o < DAP[0]) m.m.ep(het ? -1 : v.u, v.noi, v.cuoi, r);
      m.dong.forEach((d, k) => {
        d.g.visible = o < T1 + 0.4 && k >= v.k && !het;
        const con = k > v.k ? 4 : k ? 3 : 4 - (v.cuoi && nDoan > 1 ? 1 : 0);
        d.bo.forEach((b, j) => (b.visible = j < con));
      });
    }
    than.visible = khuc.visible = o < 5.2;
    if (lo) lo.visible = o < 5.2;
    thep.visible = o > DAP[0] && o < 5.2;
    if (than.visible) {
      Ds.forEach((c, i) => {
        const len = yd + NHO,
          dap = o > c.dap + 0.3,
          cao = dap ? c.dinh : len;
        if (c.x < c.m.x && o > T0 + c.ng * DAU) {
          M.makeScale(c.canh, Math.max(0.1, cao - yh + 0.5), c.canh);
          M.setPosition(c.x, cao, c.z);
          than.setMatrixAt(i, M);
        } else than.setMatrixAt(i, O);
        lo?.setMatrixAt(i, c.x < c.m.x && o > T0 + c.ng * DAU && !dap ? M.makeScale(c.canh, 1, c.canh).setPosition(c.x, cao, c.z) : O);
        const cho = dap && o < 5.2;
        thep.setMatrixAt(i, cho ? M.makeTranslation(c.x, c.dinh, c.z) : O);
        // Khúc đầu cọc đổ nằm cạnh rồi dọn đi.
        const h = len - c.dinh,
          u = em(sg(o, c.dap + 0.3, c.dap + 0.55));
        if (h > 0.05 && dap && o < c.dap + 1.25) {
          const a = u * Math.PI * 0.5;
          M.makeRotationY(c.ng * 6.28)
            .multiply(Q.makeRotationZ(-a))
            .scale(new T.Vector3(c.canh, h, c.canh));
          const xa = u * 0.75;
          M.setPosition(c.x + Math.cos(c.ng * 6.28) * xa, lp(c.dinh + h / 2, yh + c.canh / 2, u), c.z - Math.sin(c.ng * 6.28) * xa);
          khuc.setMatrixAt(i, M);
        } else khuc.setMatrixAt(i, O);
      });
      for (const a of [than, khuc, thep, lo]) if (a) a.instanceMatrix.needsUpdate = true;
    }

    // Cẩu bốc cọc từ xe xuống bãi.
    let tren = 0;
    xe.forEach((x, i) => {
      x.di(o);
      const n = kep((o - x.t) / CH, 0, 4);
      x.m.cho(4 - Math.min(4, Math.floor(n + 0.78)));
      tren += Math.floor(n + 0.34);
      if (i === 0) tren = Math.min(4, tren);
    });
    bai.forEach((b, i) => (b.visible = i < Math.min(8, tren) * (1 - sg(o, EP[1] - 2.4, EP[1] - 0.2))));
    const dung = diCau(o) || (o <= EP[1] - 1.2 && o >= L.dau);
    if (o >= DAP[0]) return;
    if (!dung) {
      const e = 1 - sg(o, EP[1] - 1.2, EP[1]);
      cau.toi(0, lp(30, 9.5, e), yd + 14, false, 0);
      treo.visible = false;
      return;
    }
    const x = xe[o < chuyen[1] - 0.4 ? 0 : 1],
      n = (o - x.t) / CH,
      f = n >= 0 && n < 4 ? n - Math.floor(n) : 0,
      lam = n >= 0 && n < 4;
    const thap = yd + 5.6,
      cao = yd + 10;
    // Quay qua phía ngoài công trường (+z): góc 0 là phía xe, −180° là bãi.
    const g = em(sg(f, 0.32, 0.56)) * (1 - em(sg(f, 0.72, 0.98))),
      y = f < 0.2 ? lp(cao, thap, em(f / 0.2)) : f < 0.32 ? lp(thap, cao, em(sg(f, 0.2, 0.32))) : f < 0.66 ? lp(cao, thap - 1, em(sg(f, 0.56, 0.66))) : lp(thap - 1, cao, em(sg(f, 0.68, 0.78)));
    cau.toi(-Math.PI * (lam ? g : 0), RT, lam ? y : cao, false, 0);
    treo.visible = lam && f > 0.22 && f < 0.66;
  };
}
