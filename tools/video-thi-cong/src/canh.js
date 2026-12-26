// Máy móc, dàn giáo, cốp pha, thợ: dựng một lần, mỗi khung hình đặt lại vị trí theo giờ phim o và giây thật r.
// Mặt tiền quay về -x; nhà nằm trong x0..x1, z0..z1; máy dựng từ cuối nhà (x1) ra mặt tiền (x0).
import * as T from 'three';
import * as K from './may.js';
import { kep, sg, em, lp } from './chung.js';

/** Đường đi qua các điểm [x, z], bo tròn góc; trả về [x, z, góc quay] theo phần đường đã đi. */
function duong(P) {
  const L = [0];
  for (let i = 1; i < P.length; i++) L.push(L[i - 1] + Math.hypot(P[i][0] - P[i - 1][0], P[i][1] - P[i - 1][1]));
  const D = L[L.length - 1];
  const at = (s) => {
    let i = 1;
    while (i < P.length - 1 && s > L[i]) i++;
    const u = L[i] > L[i - 1] ? (s - L[i - 1]) / (L[i] - L[i - 1]) : 0;
    return [lp(P[i - 1][0], P[i][0], u), lp(P[i - 1][1], P[i][1], u)];
  };
  return (u) => {
    const s = u * D,
      q = Math.min(6, Math.max(0.01, s), Math.max(0.01, D - s));
    let x = 0,
      z = 0;
    for (const k of [-1, -0.5, 0, 0.5, 1]) {
      const p = at(s + k * q);
      x += p[0] / 5;
      z += p[1] / 5;
    }
    const a = at(s - q),
      b = at(s + q);
    return [x, z, Math.atan2(-(b[1] - a[1]), b[0] - a[0])];
  };
}

const vao = (o, a, b) => 1 - Math.pow(1 - sg(o, a, b), 1.55);
const ra = (o, a, b) => Math.pow(sg(o, a, b), 1.55);
const dat = (o, p) => {
  o.g.position.x = p[0];
  o.g.position.z = p[1];
  o.g.rotation.y = p[2];
};
const ngauNhien = (n) => {
  const v = Math.sin(n * 127.1 + 3.7) * 43758.5;
  return v - Math.floor(v);
};

/**
 * @param {T.Scene} s
 * @param X khung nhà: x0,x1,z0,z1 mép nền; yd mặt đất; yh đáy hố; ex hố rộng hơn nền; dat vật liệu đất; cao đỉnh nhà; caoTuong đỉnh tường;
 *   sanTruoc bề sâu sân trước; TV cấu kiện để cẩu lắp; cot cột bê tông; san [đáy, mặt] sàn từng tầng; coc vị trí cọc
 * @param L lịch từ lapLich
 */
export function dungCanh(s, X, L, btct) {
  const { x0, x1, z0, z1, yd, yh, ex, cot, san, coc, TV } = X,
    { d } = L;
  const Lx = x1 - x0,
    Lz = z1 - z0,
    zm = (z0 + z1) / 2,
    xm = (x0 + x1) / 2;
  const them = (o) => {
    o.g.position.y = yd;
    s.add(o.g);
    return o;
  };
  const DT = x0 - 38,
    DS = x1 + 11,
    XA = z0 - 180; // đường công vụ trước, sau; đầu xa
  // Vào ra theo làn ngoài, cách chỗ đứng `lan` mét, để không đi xuyên máy đang đứng.
  const vaoRa = (m, x, z, v0, v1, r0, r1, lan = 0) => {
    const A = duong(
        lan
          ? [
              [DT, XA],
              [DT, z + lan],
              [x - 14, z + lan],
              [x - 5, z],
              [x, z],
            ]
          : [
              [DT, XA],
              [DT, z],
              [x, z],
            ],
      ),
      B = duong(
        lan
          ? [
              [x, z],
              [x + 5, z],
              [x + 14, z + lan],
              [Math.max(DS, x + 16), z + lan],
              [Math.max(DS, x + 16), XA],
            ]
          : [
              [x, z],
              [DS, z],
              [DS, XA],
            ],
      );
    return (o) => {
      const h = o > v0 && o < r1;
      if (m.an) m.an(h);
      else m.g.visible = h;
      if (!h) return false;
      if (o < v1) dat(m, A(vao(o, v0, v1)));
      else if (o > r0) dat(m, B(ra(o, r0, r1)));
      else dat(m, [x, z, 0]);
      return o >= v1 && o <= r0;
    };
  };
  const ben = Lz > 28 ? [1, -1] : [1]; // máy đứng hai bên dọc nhà, nhà hẹp thì một bên
  const chia = (n) => Array.from({ length: n }, (_, j) => x0 + (Lx * (n - j - 0.5)) / n);
  // Vùng z một máy đứng bên b với tới: từ mép nhà vào tới giữa.
  const vung = (b, u) => (ben.length === 1 ? lp(z1 - 2, z0 + 2, u) : b > 0 ? lp(z1 - 3, zm + 2, u) : lp(z0 + 3, zm - 2, u));

  // ── ép cọc
  const nEp = coc.length ? kep(Math.round(Lz / 22), 1, 3) : 0;
  const lanEp = Array.from({ length: nEp }, (_, i) => z1 - (Lz * (i + 0.5)) / nEp);
  const ep = lanEp.map(() => them(K.mayEpCoc(s)));
  const dauCoc = new T.InstancedMesh(new T.BoxGeometry(0.42, 1.3, 0.42), K.VL.beTong, coc.length || 1);
  dauCoc.count = coc.length;
  dauCoc.castShadow = true;
  s.add(dauCoc);
  const EA = -10.4,
    EB = -6,
    nBuoc = kep(Math.round(Lx / 8), 4, 14);
  const epX = (i, o) => {
    const u = sg(o, EA, EB) * nBuoc + i * 0.33,
      k = Math.floor(u),
      f = u - k;
    return [lp(x0 + 3, x1 - 5, kep((k + em(kep((f - 0.72) / 0.28))) / nBuoc)), kep(f / 0.72)];
  };

  // ── đào móng theo dải dọc nhà
  const nDai = kep(Math.round((Lz + 2 * ex) / 16), 1, 5),
    rong = (Lz + 2 * ex) / nDai,
    A0 = x0 - ex,
    A1 = x1 + ex;
  const lop = [],
    xuc = [],
    xeDat = [];
  for (let i = 0; i < nDai; i++) {
    const b = new T.Mesh(new T.BoxGeometry(1, 1, 1), X.dat);
    b.receiveShadow = b.castShadow = true;
    s.add(b);
    lop.push(b);
    xuc.push(them(K.mayXuc(s)));
    xeDat.push(them(K.xeBen(s, i % 2 ? K.VL.do : K.VL.xanh)));
  }
  const DA = -5.6,
    DB = -0.3;
  const xf = (i, o) => lp(A0, A1, Math.pow(sg(o, DA + i * 0.12, DB - (nDai - 1 - i) * 0.12), 0.92));
  // Một chu kỳ xúc: [phần chu kỳ, xoay, cần, tay, gầu, có đất]
  const tuThe = [
    [0, 0, 0.02, -1.02, -0.35, 0],
    [0.2, 0, -0.03, -1.35, -0.75, 0],
    [0.38, 0, 0.06, -1.95, -1.5, 1],
    [0.5, 0, 0.62, -1.75, -1.45, 1],
    [0.68, 1.75, 0.72, -1.35, -1.4, 1],
    [0.78, 1.75, 0.74, -1.1, -0.1, 0],
    [0.9, 0.4, 0.45, -0.95, -0.2, 0],
    [1, 0, 0.02, -1.02, -0.35, 0],
  ];
  const xucDat = (u, m) => {
    let i = 0;
    while (i < tuThe.length - 2 && u > tuThe[i + 1][0]) i++;
    const a = tuThe[i],
      b = tuThe[i + 1],
      k = em(sg(u, a[0], b[0]));
    m.dat_({
      q: lp(a[1], b[1], k),
      a: lp(a[2], b[2], k),
      b: lp(a[3], b[3], k),
      c: lp(a[4], b[4], k),
      f: k < 0.5 ? a[5] : b[5],
    });
  };
  const gap = { q: 0, a: 0.75, b: -2.1, c: -1.3, f: 0 };

  // ── cẩu tháp cho khung bê tông nhiều tầng, cẩu xích cho nhà còn lại
  const thapDung = btct && san.length > 0;
  const nThap = kep(Math.ceil(Lx / 110), 1, 3);
  const caoThap = Math.max(24, X.cao + 19),
    tayCan = kep(Math.hypot(Lx / 2 / nThap, Lz * 0.55) + 8, 28, 60);
  const thap = thapDung
    ? ben
        .flatMap((b) => chia(nThap).map((x) => ({ x, z: b > 0 ? z1 + 7.6 : z0 - 7.4, b })))
        .map((k, i) => {
          const c = them(K.cauThap(s, caoThap, tayCan));
          dat(c, [k.x, k.z, 0]);
          return { ...k, c, i, ds: new Map() };
        })
    : [];
  // Việc cẩu tháp phục vụ: [từ, tới, cao độ đặt, 1 = thép, 2 = ván khuôn]
  const viecCau = [];
  if (thapDung) {
    L.cot.forEach((c, i) => viecCau.push([c.thep, c.thep + 1.5, (i ? san[i - 1][1] : 0) + 0.2, 1]));
    L.san.forEach((t, i) => {
      const y = t.mai ? X.caoCot : san[i][1];
      viecCau.push([t.lap[0], t.lap[1], y, 2]);
      if (t.thep) viecCau.push([t.thep[0], t.thep[1], y, 1]);
    });
    viecCau.push([17.2 + d, 19 + d, X.cao - 2.5, 1], [19 + d, 21.6 + d, X.cao - 1.5, 2]);
  }
  const nCau = kep(Math.round(Lx / 48), 1, 4);
  const cau = thapDung
    ? []
    : ben
        .flatMap((b) => chia(nCau).map((x) => ({ x, z: b > 0 ? z1 + 9.8 : z0 - 9.8, b })))
        .map((k, i) => {
          const c = them(K.cau(s, K.VL.vang));
          const gan = TV.filter((m) => Math.abs(m.c.x - k.x) < Math.max(27, Lx / nCau / 2) && Math.hypot(m.c.x - k.x, m.c.z - k.z) < 35);
          const ds = (gan.length ? gan : TV).slice().sort((a, b) => a.xong - b.xong);
          const pile = [k.x - (Lx < 40 ? 11 : 16), k.z];
          return {
            ...k,
            c,
            i,
            ds,
            pile,
            nho: new Map(),
            di: vaoRa(c, k.x, k.z, 4.1 + (i % 4) * 0.15, 5.7, 21.6 + d + (i % 4) * 0.12, 24 + d, 7.5 * k.b),
          };
        });
  const chonTai = (k, n, oT) => {
    if (!k.nho.has(n)) {
      let tot = k.ds[0],
        g = 1e9;
      for (const m of k.ds) if (Math.abs(m.xong - oT) < g) [g, tot] = [Math.abs(m.xong - oT), m];
      k.nho.set(n, tot);
    }
    return k.nho.get(n);
  };
  const xep = cau.map((k) =>
    [K.thepXep(), K.panelXep()].map((q) => {
      q.position.set(k.pile[0], yd, k.pile[1]);
      s.add(q);
      return q;
    }),
  );
  const nang = thapDung
    ? []
    : ben
        .flatMap((b) => (Lx > 50 ? [x0 + Lx * 0.48, x1 - 3] : [x0 + Lx * 0.55]).map((x) => [x - (b > 0 ? 0 : Math.min(40, Lx * 0.4)), b > 0 ? z1 + 4.4 : z0 - 4.4, b]))
        .map(([x, z, p], i) => {
          const m = them(K.xeNang(s));
          return {
            m,
            i,
            p,
            dv: vaoRa(m, x, z, 6.3 + i * 0.15, 7.8, 16.2 + d + i * 0.1, 18 + d),
          };
        });

  // ── bơm bê tông: đổ móng; khung bê tông thì ở lại tới khi đổ xong mái
  const LB = Math.min(23, Lx / nCau / 2 - 2); // đứng lệch khỏi cẩu xích
  const nBom = thapDung ? nThap * (Lx > 50 ? 2 : 1) : nCau;
  const rutBom = btct ? L.cotCuoi + 3.5 : 4.75;
  const bom = ben
    .flatMap((b) =>
      chia(nBom).map((x) => ({
        x: thapDung ? (nBom === nThap ? x + Math.min(15, Lx * 0.3) : x) : x + LB,
        z: b > 0 ? z1 + 8.5 : z0 - 8.7,
        b,
      })),
    )
    .map((k, i) => {
      const b = them(K.xeBom(s)),
        t = them(K.xeBon(s)),
        q = (i % 4) * 0.12;
      return {
        ...k,
        m: b,
        t,
        i,
        dv: vaoRa(b, k.x, k.z, -1.5 + q, 0.5, rutBom + q, rutBom + 1.8 + q, thapDung ? 0 : 7.5 * k.b),
        dt: vaoRa(t, k.x - 11, k.z, -1.3 + q, 0.7, rutBom - 0.2 + q, rutBom + 1.6 + q, thapDung ? 0 : 7.5 * k.b),
      };
    });
  // Đợt đổ: [từ, tới, cao độ đầu vòi]
  const dot = [[0.6, 4.6, yh + 2.2]];
  if (btct)
    L.cot.forEach((c, i) => {
      const nen = i ? san[i - 1][1] : 0,
        dinh = i < san.length ? san[i][0] : X.caoCot;
      dot.push([c.do_, c.do_ + 1.1, Math.max(3, nen + (dinh - nen) * 0.5)]);
      const t = L.san[i];
      if (t) dot.push([...t.do_, (t.mai ? X.caoCot : san[i][1]) + 3.4]);
    });
  dot.sort((a, b) => a[0] - b[0]);
  const caoVoi = (o) => {
    let y = dot[0][2];
    for (let i = 1; i < dot.length; i++) y = lp(y, dot[i][2], em(sg(o, dot[i][0] - 0.6, dot[i][0])));
    return y;
  };

  // ── cây chống, ván khuôn, cốt thép sàn; lồng thép và ván khuôn cột
  const daiTang = (g, n) =>
    g.children.map((m) => {
      const a = new T.InstancedMesh(m.geometry, m.material, n);
      a.castShadow = a.receiveShadow = true;
      a.frustumCulled = false;
      s.add(a);
      return a;
    });
  const TS = [],
    TC = [],
    O_ = [],
    BI = [];
  let ox = 3,
    oz = 3;
  if (btct && L.san.length) {
    const nx = Math.max(1, Math.floor(Lx / 3)),
      nz = Math.max(1, Math.floor(Lz / 3));
    ox = Lx / nx;
    oz = Lz / nz;
    const gChong = new T.Group(),
      gGiang = new T.Group(),
      gVan = new T.Group(),
      gThep = new T.Group(),
      gBien = new T.Group();
    for (const a of [0.25, 0.75]) for (const b of [0.25, 0.75]) K.ong(gChong, K.VL.ong, [a * ox, 0, b * oz], [a * ox, 1, b * oz], 0.05, 6);
    for (const y of [0.33, 0.7]) {
      K.ong(gGiang, K.VL.ong, [0, y, 0.25 * oz], [ox, y, 0.25 * oz], 0.03, 5);
      K.ong(gGiang, K.VL.ong, [0.25 * ox, y, 0], [0.25 * ox, y, oz], 0.03, 5);
    }
    K.hop(gVan, K.VL.vanEp, ox - 0.03, 0.03, oz - 0.03, ox / 2, -0.02, oz / 2, 0.004);
    for (const q of [0.15, 0.5, 0.85]) K.hop(gVan, K.VL.go, ox, 0.12, 0.09, ox / 2, -0.1, oz * q, 0.01);
    for (let i = 0; i < 12; i++) {
      K.hop(gThep, K.VL.dam2, ox, 0.025, 0.025, ox / 2, 0.06, ((i + 0.5) * oz) / 12, 0.004);
      K.hop(gThep, K.VL.dam2, 0.025, 0.025, oz, ((i + 0.5) * ox) / 12, 0.085, oz / 2, 0.004);
    }
    K.hop(gBien, K.VL.vanEp, 2.95, 0.85, 0.05, 1.5, -0.32, 0, 0.01);
    for (const q of [0.3, 1.5, 2.7]) K.hop(gBien, K.VL.go, 0.09, 0.95, 0.1, q, -0.32, 0.07, 0.01);
    for (const g of [gChong, gGiang, gVan, gThep, gBien]) K.gop(g);
    for (let i = 0; i < nx; i++) for (let j = 0; j < nz; j++) O_.push([x0 + i * ox, z0 + j * oz, 1 - (i + 0.5) / nx, i]);
    const bien = (xa, za, q, D) => {
      const k = Math.floor(D / 3);
      for (let i = 0; i < k; i++) {
        const x = xa + (Math.cos(q) * i * D) / k,
          z = za - (Math.sin(q) * i * D) / k;
        BI.push([x, z, q, 1 - kep((x - x0) / Lx)]);
      }
    };
    bien(x0, z1 + 0.08, 0, Lx);
    bien(x1 + 0.08, z1, Math.PI / 2, Lz);
    bien(x1, z0 - 0.08, Math.PI, Lx);
    bien(x0 - 0.08, z0, -Math.PI / 2, Lz);
    L.san.forEach((t, i) => {
      const n = O_.length;
      TS.push({
        ...t,
        y0: i ? san[i - 1][1] : yd,
        y: t.mai ? X.caoCot - 0.25 : san[i][0],
        c: daiTang(gChong, n),
        g: daiTang(gGiang, n),
        v: daiTang(gVan, n),
        t: t.thep ? daiTang(gThep, n) : [],
        b: daiTang(gBien, BI.length),
      });
    });
  }
  const DN = 0.9; // cột cuối nhà làm trước cột mặt tiền
  if (btct && cot.length) {
    const gLong = new T.Group(),
      gKhuon = new T.Group();
    for (const a of [-0.4, 0, 0.4]) for (const b of [-0.4, 0, 0.4]) if (a || b) K.ong(gLong, K.VL.dam2, [a, 0, b], [a, 1, b], 0.035, 5);
    for (let i = 0; i < 14; i++)
      for (const q of [-0.42, 0.42]) {
        K.hop(gLong, K.VL.dam2, 0.86, 0.005, 0.04, 0, i / 14, q, 0.001);
        K.hop(gLong, K.VL.dam2, 0.04, 0.005, 0.86, q, i / 14, 0, 0.001);
      }
    K.hop(gKhuon, K.VL.vanEp, 1.12, 1, 1.12, 0, 0.5, 0, 0.01);
    for (let i = 0; i < 6; i++) K.hop(gKhuon, K.VL.xam, 1.3, 0.018, 1.3, 0, 0.08 + i * 0.16, 0, 0.002);
    K.gop(gLong);
    K.gop(gKhuon);
    L.cot.forEach((t, i) =>
      TC.push({
        ...t,
        y0: i ? san[i - 1][1] : -0.3,
        y1: i < san.length ? san[i][0] - 0.5 : null,
        l: daiTang(gLong, cot.length),
        k: daiTang(gKhuon, cot.length),
      }),
    );
  }

  // ── lu, xe ben rải sân trước
  const sau = X.sanTruoc;
  const lu = (sau > 22 ? [0, 1] : [0]).map(() => them(K.xeLu(s))),
    beRai = them(K.xeBen(s, K.VL.xanh)),
    xRai = x0 - Math.min(14.5, sau * 0.6);

  // ── dàn giáo quanh nhà
  const o_ = [],
    W = 2.4,
    H = 1.9,
    TG = Math.max(2, Math.floor((X.caoTuong - yd - 0.6) / H));
  const lucDung = (y, sx) => {
    if (!btct) return 17.6 + d + sx * 2.2 + ((y - yd) / H) * (1.8 / TG);
    let i = 0;
    while (i < san.length && y > san[i][1] - 1) i++;
    const c = L.cot[Math.min(i, L.cot.length - 1)].thep,
      nen = i ? san[i - 1][1] : yd;
    return c + (i ? 0.6 : 1.5) + sx * 1.5 + kep((y - nen) / 6) * 0.5;
  };
  const canh = (xa, za, dx, dz, D, nx, nz) => {
    const k = Math.floor(D / W);
    for (let i = 0; i < k; i++)
      for (let t = 0; t < TG; t++) {
        const x = xa + dx * i * W,
          z = za + dz * i * W,
          y = yd + 0.05 + t * H,
          sx = 1 - kep((x - x0) / Lx);
        o_.push({
          x,
          z,
          y,
          dx,
          dz,
          nx,
          nz,
          t,
          dung: lucDung(y, sx),
          thao: 25 + d + sx * 2.1 + ((TG - 1 - t) * 1.6) / TG,
        });
      }
  };
  const cx = 0.75;
  canh(x1 + cx, z1, 0, -1, Lz, 1, 0);
  canh(x0, z1 + cx, 1, 0, Lx, 0, 1);
  canh(x1, z0 - cx, -1, 0, Lx, 0, -1);
  canh(x0 - 1.35, z0, 0, 1, Lz, -1, 0);
  const giao = K.gianGiao().map(([g, m]) => {
    const a = new T.InstancedMesh(g, m, o_.length);
    a.castShadow = a.receiveShadow = true;
    a.frustumCulled = false;
    s.add(a);
    return a;
  });
  const Yo = new T.Vector3(0, 1, 0);
  const goc = o_.map((c) => {
    const X_ = new T.Vector3(c.dx, 0, c.dz),
      Z = new T.Vector3(c.nx, 0, c.nz);
    // Giữ hệ tay phải: cạnh đi ngược chiều thì đảo khung giáo.
    if (X_.clone().cross(Yo).dot(Z) > 0) return new T.Matrix4().makeBasis(X_, Yo, Z).setPosition(c.x, c.y, c.z);
    return new T.Matrix4().makeBasis(X_.negate(), Yo, Z).setPosition(c.x + c.dx * W, c.y, c.z + c.dz * W);
  });
  const giaoTu = Math.min(...o_.map((c) => c.dung)) - 0.1;

  // ── thợ
  const rd = (() => {
    let a = 7;
    return () => (a = (a * 16807) % 2147483647) / 2147483647;
  })();
  const ng = [];
  const N = (x, z, y, a, b, bk = 1.2) =>
    ng.push({
      x,
      z,
      y,
      a: a + rd() * 0.5,
      b: b - rd() * 0.5,
      p: rd() * 6.3,
      bk: bk * (0.5 + rd()),
      v: 0.5 + rd(),
    });
  const dong = kep((Lx * Lz) / 5400, 0.3, 2); // số thợ theo diện tích
  const nhom = (n, f) => {
    for (let i = 0; i < Math.ceil(n * dong); i++) f(i / Math.ceil(n * dong));
  };
  const trong = () => [lp(x0 + 3, x1 - 3, rd()), lp(z0 + 3, z1 - 3, rd())];
  nhom(14, () => N(...trong(), yd, -9.8, -5.6));
  nhom(34, (u) => N(lp(x0, x1, rd()), lp(z0, z1, rd()), yh + 0.05, 0.1 + 0.2 * u, 4.9, 2));
  nhom(14, () => N(lp(x0, x1, rd()), rd() < 0.5 ? z1 + 5.3 : z0 - 5.2, yd, 5, 17 + d, 2));
  nhom(22, () => N(lp(x0 - Math.min(26, sau), x0 - 5, rd()), lp(z0, z1, rd()), yd + 0.02, 23.5 + d, 29 + d, 3));
  if (btct) {
    L.san.forEach((t, i) => {
      const y = t.mai ? X.caoCot - 0.2 : san[i][0] + 0.03;
      nhom(34, () => N(...trong(), y, t.lap[1] - 0.3, t.do_[1] - 0.1, 2));
      if (!t.mai) nhom(20, () => N(...trong(), san[i][1], t.do_[1], t.do_[1] + 1.1, 2));
    });
  } else if (san.length) nhom(26, () => N(...trong(), san[san.length - 1][1] + 0.02, 15.6 + d + rd(), 18.2 + d, 2));
  nhom(60, () => {
    const c = o_[Math.floor(rd() * o_.length)];
    if (!c || c.t > TG - 2) return;
    ng.push({
      x: c.x + c.dx * 1.2 + c.nx * 0.6,
      z: c.z + c.dz * 1.2 + c.nz * 0.6,
      y: c.y + H + 0.03,
      a: c.dung + 1,
      b: c.thao - 0.7,
      p: rd() * 6.3,
      bk: 0,
      dx: c.dx,
      dz: c.dz,
      v: 1 + rd(),
    });
  });
  const vlNguoi = new T.MeshStandardMaterial({
    vertexColors: true,
    roughness: 0.7,
  });
  const tho = [0xe8641c, 0xd8d020, 0x2a6cc0].map((c, k) => {
    const l = ng.filter((_, i) => i % 3 === k);
    const a = new T.InstancedMesh(K.nguoiGeo(new T.Color(c)), vlNguoi, l.length);
    a.castShadow = true;
    a.frustumCulled = false;
    s.add(a);
    return [a, l];
  });

  const M = new T.Matrix4(),
    O = new T.Matrix4().makeScale(0, 0, 0),
    Q = new T.Matrix4(),
    S = new T.Matrix4();

  function veEpCoc(o) {
    ep.forEach((m, i) => {
      const [x, f] = epX(i, o);
      m.g.visible = o < -4;
      if (o < EB) dat(m, [x, lanEp[i], 0]);
      else
        dat(
          m,
          duong([
            [x1 - 5, lanEp[i]],
            [DS, lanEp[i]],
            [DS, XA],
          ])(ra(o, EB, -4)),
        );
      m.ep(o < EB ? f : 0.999);
    });
    if (o > 1 && !dauCoc.visible) return;
    dauCoc.visible = o < 1;
    coc.forEach((c, i) => {
      const l = kep(Math.floor(((z1 - c.z) / Lz) * nEp), 0, nEp - 1),
        k = kep(Math.floor((z1 + ex - c.z) / rong), 0, nDai - 1);
      dauCoc.setMatrixAt(i, epX(l, o)[0] + 3.6 > c.x && xf(k, o) < c.x && o < 0 ? M.makeTranslation(c.x, yd - 0.1, c.z) : O);
    });
    dauCoc.instanceMatrix.needsUpdate = true;
  }

  function veDao(o, r) {
    for (let i = 0; i < nDai; i++) {
      const z = z1 + ex - rong * (i + 0.5),
        f = xf(i, o),
        b = lop[i],
        m = xuc[i],
        B = xeDat[i];
      b.visible = A1 - f > 0.05;
      b.scale.set(Math.max(0.01, A1 - f), yd - yh, rong);
      b.position.set((f + A1) / 2, (yd + yh) / 2, z);
      const v = o > -7.4 && o < 2.4;
      m.g.visible = B.g.visible = v;
      if (!v) continue;
      const zx = z - 2.2,
        zb = z + 3.6;
      if (o < DA) {
        const u = vao(o, -7.4 + i * 0.1, DA);
        m.g.visible = o > -7.4 + i * 0.1;
        dat(
          m,
          u < 0.985
            ? duong([
                [DT, XA],
                [DT, zx],
                [A0 + 4.7, zx],
              ])(u)
            : [A0 + 4.7, zx, lp(0, Math.PI, sg(u, 0.985, 1))],
        );
        m.dat_(gap);
        dat(
          B,
          duong([
            [DT, XA],
            [DT, zb],
            [A0 + 5.5, zb],
          ])(vao(o, -7 + i * 0.1, DA + 0.1)),
        );
        B.day(0);
      } else if (f < A1 - 0.1) {
        dat(m, [f + 4.7, zx, Math.PI]);
        xucDat((r / 1.35 + i * 0.27) % 1, m);
        dat(B, [f + 6.2, zb, 0]);
        B.day(sg((o - DA) % 2.65, 0.1, 2.5));
      } else {
        const t0 = DB - (nDai - 1 - i) * 0.12,
          u = ra(o, t0 + 0.15 + i * 0.15, 2.3);
        dat(
          m,
          u <= 0
            ? [A1 + 4.7, zx, Math.PI]
            : duong([
                [A1 + 4.7, zx],
                [DS + 0.01, zx],
                [DS, XA],
              ])(u),
        );
        m.dat_(gap);
        dat(
          B,
          duong([
            [A1 + 6.2, zb],
            [DS + 3, zb],
            [DS + 3, XA],
          ])(ra(o, t0 + i * 0.15, 2)),
        );
        B.day(1);
      }
    }
  }

  function veBom(o, r) {
    let k_ = dot[0];
    for (const q of dot) if (o > q[0] - 0.5) k_ = q;
    const fx = lp(x1, x0, sg(o, k_[0], k_[1])),
      mo = em(sg(o, 0.45, 1.1)) * (1 - em(sg(o, rutBom - 0.35, rutBom + 0.05))),
      y = caoVoi(o);
    for (const k of bom) {
      const L1 = k.dv(o);
      k.t.quay(r * 2.2);
      if (k.dt(o)) k.t.g.rotation.y = Math.PI;
      const zt = vung(k.b, 0.5 + 0.5 * Math.sin(r * 2 + k.i)),
        dx = kep(fx, k.x - 24, k.x + 24) - (k.x + 1.1),
        dz = zt - k.z;
      if (L1 && mo > 0) {
        k.m.toi(Math.atan2(-dz, dx) * mo, lp(9, Math.min(34, Math.hypot(dx, dz)), mo), lp(2, y, mo));
        k.m.voi.visible = true;
      } else {
        k.m.toi(0, 1.5, 0.35);
        k.m.k[0].rotation.z = 2.95;
        for (const j of [1, 2, 3]) k.m.k[j].rotation.z = j % 2 ? -Math.PI + 0.02 : Math.PI - 0.02;
        k.m.voi.visible = false;
      }
    }
  }

  // Một chuyến cẩu: hạ móc xuống đống vật tư, nhấc, xoay tới chỗ lắp, hạ, quay về.
  function chuyen(f, A, ra_, B, rb, yp, yd_, yt, moc) {
    if (f < moc[0]) return [A, ra_, lp(yp + 4, yp, em(f / moc[0])), false];
    if (f < moc[1]) return [A, ra_, lp(yp, yd_, em((f - moc[0]) / (moc[1] - moc[0]))), true];
    if (f < moc[2]) {
      const e = em((f - moc[1]) / (moc[2] - moc[1]));
      return [lp(A, B, e), lp(ra_, rb, e), yd_, true];
    }
    if (f < 0.72) return [B, rb, lp(yd_, yt, em((f - moc[2]) / (0.72 - moc[2]))), true];
    const e = em((f - 0.72) / 0.28);
    return [lp(B, A, e), lp(rb, ra_, e), lp(yt, yp + 4, e) + Math.sin(e * Math.PI) * 6, false];
  }

  function veCau(o, r) {
    const P = 3.1,
      B1 = 24 + d;
    for (const k of cau) {
      const L1 = k.di(o);
      if (o < 4.1 || o > B1) continue;
      const len = em(sg(o, 5.5, 6.3)) * (1 - em(sg(o, 21 + d, 21.7 + d)));
      if (!L1 || len < 0.999) {
        k.c.t.rotation.y = 0;
        k.c.ha(len * 0.95);
        k.c.mc.visible = len > 0.6;
        k.c.tai.visible = false;
        k.c.g.updateMatrixWorld(true);
        const e = new T.Vector3(K.DAI_CAN, -0.3, 0).applyMatrix4(k.c.c.matrixWorld);
        k.c.mc.position.set(e.x, e.y - 6, e.z);
        continue;
      }
      if (!k.ds.length) continue;
      const lech = (k.i % 4) * 0.27,
        u0 = r / P + lech,
        n = Math.floor(u0),
        f = u0 - n,
        m = chonTai(k, n, o + ((n + 0.72 - lech) * P - r) * 0.86);
      const cuc = (x, z) => [Math.atan2(-(z - k.z), x - k.x), kep(Math.hypot(x - k.x, z - k.z), 9.5, 34)];
      const [qa, ra_] = cuc(...k.pile),
        [qb, rb] = cuc(m.c.x, m.c.z);
      const gan = (a) => {
        while (a * k.b < -1.2) a += 2 * Math.PI * k.b;
        while (a * k.b > Math.PI + 0.3) a -= 2 * Math.PI * k.b;
        return a;
      };
      const yb = m.dinh + 4.3,
        cao = Math.min(26 + Math.max(0, X.cao - 19), Math.max(23, yb + 2));
      const [q, R, y, co] = chuyen(f, gan(qa), ra_, gan(qb), rb, yd + 4.6, cao, Math.min(cao, yb), [0.1, 0.22, 0.55]);
      k.c.toi(q, R, y, co, lp(0, m.doc ? 0 : Math.PI / 2, em(sg(f, 0.22, 0.55))));
    }
    xep.forEach(([a, b]) => {
      const A = em(sg(o, 5.4, 6)) * (1 - sg(o, 14.6 + d, 15.2 + d)),
        B = em(sg(o, 15 + d, 15.6 + d)) * (1 - sg(o, 20.6 + d, 21.2 + d));
      a.visible = A > 0.01;
      b.visible = B > 0.01;
      a.scale.set(1, Math.max(0.01, A), 1);
      b.scale.set(1, Math.max(0.01, B), 1);
    });
    for (const k of nang) {
      const m = k.dv(o) ? em(sg(o, 7.8, 8.5)) * (1 - em(sg(o, 15.4 + d, 16.1 + d))) : 0;
      k.m.toi(k.p * (Math.PI / 2 + 0.5 * Math.sin(r * 0.5 + k.i)) * m, lp(0.05, 0.95 + 0.25 * Math.sin(r * 0.7 + k.i * 2), m), lp(-0.05, -0.75 + 0.35 * Math.sin(r * 0.6 + k.i), m));
    }
  }

  function veThap(o, r) {
    const P = 2.7,
      het = 21.7 + d;
    for (const k of thap) {
      const v = o > 4.2 && o < 23.4 + d;
      k.c.an(v);
      if (!v) continue;
      const cao = em(sg(o, 4.2, 5.4)) * (1 - em(sg(o, 22 + d, 23.4 + d)));
      k.c.moc(cao);
      k.c.mc.visible = cao > 0.95;
      if (o < 5.5 || o > het) {
        k.c.toi(0, 18, k.c.H * cao * 0.75, 0, 0);
        continue;
      }
      const lech = (k.i % 2) * 0.5 + k.i * 0.13,
        u0 = r / P + lech,
        n = Math.floor(u0),
        f = u0 - n;
      if (!k.ds.has(n)) {
        const oT = kep(o + ((n + 0.72 - lech) * P - r) * 0.86, 5.4, 21.6 + d),
          l = viecCau.filter((q) => oT >= q[0] && oT <= q[1]),
          w = l.length ? l[Math.floor(ngauNhien(n + k.i * 50) * l.length)] : viecCau[0];
        const x = kep(lp(x1 - 3, x0 + 3, sg(oT, w[0], w[1])), k.x - Lx / nThap / 2 - 6, k.x + Lx / nThap / 2 + 6),
          z = vung(k.b, ngauNhien(n * 3 + k.i));
        k.ds.set(n, {
          q: Math.atan2(-(z - k.z), x - k.x),
          r: Math.min(tayCan - 1, Math.hypot(x - k.x, z - k.z)),
          y: w[2] + 3.4,
          l: w[3],
        });
      }
      const a = k.ds.get(n),
        A = k.b * Math.PI * 0.93;
      let B = a.q;
      while (B * k.b < -0.6) B += 2 * Math.PI * k.b;
      while (B * k.b > Math.PI + 0.6) B -= 2 * Math.PI * k.b;
      const [q, R, y, co] = chuyen(f, A, 16, B, a.r, yd + 4.4, Math.min(k.c.H - 6, Math.max(X.cao + 6, a.y + 5)), a.y, [0.1, 0.24, 0.54]);
      const hoa = em(sg(o, 5.5, 6)) * (1 - em(sg(o, 21.2 + d, het)));
      k.c.toi(q * hoa, lp(18, R, hoa), lp(k.c.H * 0.75, Math.min(y, k.c.H - 3), hoa), co ? a.l : 0, 0.5 * k.i);
    }
  }

  const dat1 = (ds, i, on, x, y, z, sx, sy, sz) => {
    if (on) {
      M.makeScale(sx, sy, sz);
      M.setPosition(x, y, z);
    }
    for (const a of ds) a.setMatrixAt(i, on ? M : O);
  };
  const batTat = (ds, hien) => {
    for (const L1 of ds)
      for (const a of L1) {
        a.visible = hien;
        a.instanceMatrix.needsUpdate = true;
      }
  };

  function veCopPha(o) {
    for (const t of TS) {
      const hien = o > t.lap[0] - 0.1 && o < t.thao[1] + 0.1;
      batTat([t.c, t.g, t.v, t.t, t.b], hien);
      if (!hien) continue;
      const h = t.y - 0.16 - t.y0;
      O_.forEach(([x, z, u, hang], i) => {
        const w = (a) => a[0] + (a[1] - a[0] - 0.25) * u;
        const l = em(sg(o, w(t.lap), w(t.lap) + 0.25)),
          th = 1 - em(sg(o, w(t.thao), w(t.thao) + 0.25)),
          cg = !(t.mai && hang % 3); // dầm mái: cốp pha theo dải, không kín sàn
        dat1(t.c, i, l > 0.01 && th > 0.01 && cg, x, t.y0, z, 1, Math.max(0.01, h * l * th), 1);
        dat1(t.g, i, l > 0.6 && th > 0.6 && cg, x, t.y0, z, 1, h, 1);
        const lv = em(sg(o, w(t.lap) + 0.2, w(t.lap) + 0.4));
        dat1(t.v, i, lv > 0.01 && th > 0.6 && cg, x, t.y + (1 - lv) * 1.5, z, 1, 1, 1);
        if (t.thep) {
          const lt = em(sg(o, w(t.thep), w(t.thep) + 0.2));
          dat1(t.t, i, lt > 0.01 && o < t.do_[1] + 0.1, x, t.y + (1 - lt), z, 1, 1, 1);
        }
      });
      BI.forEach(([x, z, q, u], i) => {
        const on = o > t.lap[0] + 0.35 + (t.lap[1] - t.lap[0] - 0.3) * u && o < t.do_[1] + 0.2 + u * 0.5;
        if (on) {
          M.makeRotationY(q);
          M.setPosition(x, t.y + 0.12, z);
        }
        for (const m of t.b) m.setMatrixAt(i, on ? M : O);
      });
    }
    for (const t of TC) {
      const hien = o > t.thep - 0.1 && o < t.thao + DN + 0.4;
      batTat([t.l, t.k], hien);
      if (!hien) continue;
      cot.forEach((c, i) => {
        const u = c.u * DN,
          y1 = t.y1 ?? c.dinh - 0.7;
        const l = em(sg(o, t.thep + u, t.thep + u + 0.2)),
          k = em(sg(o, t.van + u, t.van + u + 0.2));
        dat1(t.l, i, l > 0.01 && o < t.do_ + u + 0.5, c.x, t.y0 + (1 - l) * 2, c.z, c.bx * 0.86, y1 - t.y0 + (t.y1 === null ? 1 : 1.6), c.bz * 0.86);
        dat1(t.k, i, k > 0.01 && o <= t.thao + u, c.x, t.y0 + (1 - k) * 2.5, c.z, c.bx, y1 - t.y0, c.bz);
      });
    }
  }

  function veSan(o) {
    const o1 = o - d,
      giua = zm,
      bd = Math.max(3, Lz * 0.43);
    lu.forEach((m, i) => {
      const v = o1 > 23.4 && o1 < 30;
      m.g.visible = v;
      if (!v) return;
      const xx = x0 - Math.min(10, sau * 0.45) - i * 9,
        zz = (t) => giua + (i ? -1 : 1) * bd * Math.cos((t - 24.6) * 1.7);
      if (o1 < 24.6)
        dat(
          m,
          duong([
            [DT, XA],
            [DT, zz(24.6)],
            [xx, zz(24.6)],
          ])(vao(o1, 23.4 + i * 0.1, 24.6)),
        );
      else if (o1 < 28.2) dat(m, [xx, zz(o1), Math.PI / 2]);
      else
        dat(
          m,
          duong([
            [xx, zz(28.2)],
            [DT, zz(28.2)],
            [DT, XA],
          ])(ra(o1, 28.2, 30)),
        );
      m.trong.rotation.z = -m.g.position.z / 0.75;
    });
    const v = o1 > 23.6 && o1 < 29.6;
    beRai.g.visible = v;
    if (!v) return;
    const a = 25,
      b = 27.4,
      za = z1 + 8,
      zb = z0 + 9;
    if (o1 < a)
      dat(
        beRai,
        duong([
          [DT, XA],
          [DT, za],
          [xRai, za],
        ])(vao(o1, 23.6, a)),
      );
    else if (o1 < b) dat(beRai, [xRai, lp(za, zb, sg(o1, a + 0.3, b)), lp(0, Math.PI / 2, em(sg(o1, a, a + 0.3)))]);
    else
      dat(
        beRai,
        duong([
          [xRai, zb],
          [xRai, zb - 22],
          [DT, zb - 22],
          [DT, XA],
        ])(ra(o1, b, 29.6)),
      );
    beRai.t.rotation.z = 0.75 * em(sg(o1, a + 0.3, a + 0.8)) * (1 - em(sg(o1, b - 0.5, b)));
    beRai.day(1 - sg(o1, a + 0.6, b - 0.4));
  }

  function veGiao(o) {
    const hien = o > giaoTu && o < 29.5 + d;
    for (const g of giao) g.visible = hien;
    if (!hien) return;
    o_.forEach((c, i) => {
      const a = sg(o, c.dung, c.dung + 0.35),
        b = sg(o, c.thao, c.thao + 0.3);
      let m = O;
      if (a > 0 && b < 1) {
        const k = em(a) * (1 - em(b));
        m = Q.copy(goc[i]);
        m.elements[13] += (1 - k) * 1.4;
        m.multiply(S.makeScale(1, Math.max(0.02, k), 1));
      }
      for (const g of giao) g.setMatrixAt(i, m);
    });
    for (const g of giao) g.instanceMatrix.needsUpdate = true;
  }

  function veTho(o, r) {
    for (const [a, l] of tho) {
      l.forEach((p, i) => {
        if (o < p.a || o > p.b) return a.setMatrixAt(i, O);
        const w = r * p.v * 0.6 + p.p;
        let { x, z } = p;
        if (p.bk) {
          x += Math.cos(w) * p.bk;
          z += Math.sin(w * 0.83) * p.bk;
        } else {
          x += p.dx * Math.sin(w) * 1.1;
          z += p.dz * Math.sin(w) * 1.1;
        }
        M.makeRotationY(w * 1.3 + p.p);
        M.setPosition(x, p.y, z);
        a.setMatrixAt(i, M);
      });
      a.instanceMatrix.needsUpdate = true;
    }
  }

  return (o, r) => {
    veEpCoc(o);
    veDao(o, r);
    veBom(o, r);
    veCau(o, r);
    veThap(o, r);
    veCopPha(o);
    veSan(o);
    veGiao(o);
    veTho(o, r);
    s.updateMatrixWorld(true);
    K.capNhatNoi();
  };
}
