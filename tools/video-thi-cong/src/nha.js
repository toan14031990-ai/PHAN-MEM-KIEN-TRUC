// Ngôi nhà, mặt đất, trời và nắng. Mô hình được xoay để mặt tiền quay về -x, bên phải mặt tiền là +z.
import { NHIEU } from './nhieu.js';
import * as T from 'three';
import { dungCanh } from './canh.js';
import { dungLanCan } from './lan-can.js';
import { lapLich } from './lich.js';
import { dungMau, maMau, taiMau } from './mau-that.js';
import { kep, lp } from './chung.js';

const MU = new T.Color().setRGB(0.62, 0.76, 0.92);
const MU_MUA = new T.Color().setRGB(0.4, 0.45, 0.5);
const TANG_TOI_DA = 8;

function troi(nang, guong) {
  return new T.Mesh(
    new T.SphereGeometry(1500, 48, 24),
    new T.ShaderMaterial({
      side: T.BackSide,
      depthWrite: false,
      fog: false,
      uniforms: { sd: { value: nang.clone() }, hz: { value: MU.clone() }, may: { value: 0 } },
      vertexShader: 'varying vec3 d;void main(){d=position;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
      fragmentShader:
        NHIEU +
        `varying vec3 d;uniform vec3 sd,hz;uniform float may;void main(){vec3 v=normalize(d);float h=max(${guong ? 'abs(v.y)*1.5+.05' : 'v.y'},0.);vec3 c=mix(hz,${guong ? 'vec3(.17,.30,.44)' : 'vec3(.045,.19,.58)'},1.-exp(-h*6.));
 vec2 q=v.xz/(h+.16);float f=fbm(q*.9+3.);float m=smoothstep(.47,.70,f)*smoothstep(.0,.10,h);float l=fbm(q*.9+3.+sd.xz*.12);vec3 cl=mix(vec3(1.18),vec3(.80,.85,.92),clamp((l-.45)*2.2,0.,1.));c=mix(c,cl,m*.82);c=mix(c,hz*mix(.72,1.05,l)*mix(1.,.8,h),may*.94);
 float g=max(dot(v,sd),0.);c+=vec3(1.,.86,.62)*(pow(g,14.)*.22+pow(g,400.)*2.5)*(1.-may);gl_FragColor=vec4(c,1.);}`,
    }),
  );
}

/** Hình của mỗi khuôn đã trải phẳng (gồm cả khuôn con): danh sách [vật liệu, toạ độ tam giác mm]. */
function traiKhuon(C) {
  const nho = [];
  const nhan = (p, m) => {
    const q = new Float32Array(p.length);
    for (let i = 0; i < p.length; i += 3) for (let k = 0; k < 3; k++) q[i + k] = m[k] + p[i] * m[3 + k] + p[i + 1] * m[6 + k] + p[i + 2] * m[9 + k];
    return q;
  };
  const lay = (i) => {
    if (nho[i]) return nho[i];
    const k = C.khuon[i];
    const kq = k.khoi.map((h) => [h[0], Float32Array.from(h.slice(1))]);
    for (const c of k.con) for (const [v, p] of lay(c[0])) kq.push([v, nhan(p, c.slice(1))]);
    return (nho[i] = kq);
  };
  return { lay, nhan };
}

export async function dungNha(r, C) {
  const s = new T.Scene(),
    U = { uT: { value: 0 } },
    uUot = { value: 0 };
  const { lay, nhan } = traiKhuon(C);

  // Mô hình (mm, z lên) → cảnh (m, y lên), xoay quanh trục đứng cho mặt tiền về -x.
  const fx = C.raTien[0] || 0,
    fz = -(C.raTien[1] || 0),
    dai0 = Math.hypot(fx, fz) || 1,
    cs = -(fx / dai0) || (dai0 === 1 && !fx && !fz ? 1 : 0),
    sn = -(fz / dai0) || 0;
  const doi = (q) => {
    for (let i = 0; i < q.length; i += 3) {
      const x = q[i] / 1000,
        y = q[i + 2] / 1000,
        z = -q[i + 1] / 1000;
      q[i] = x * cs + z * sn;
      q[i + 1] = y;
      q[i + 2] = -x * sn + z * cs;
    }
    return q;
  };
  // Vật có mẫu 3D thật: lấy chỗ đặt, còn hình đọc từ tệp mẫu.
  const mauLc = C.lanCan === false ? [] : ['xe_sedan_trang', 'xe_sedan_bac', 'xe_suv_den', 'xe_suv_do', 'xe_gam_cao_xanh', 'xe_van_trang'];
  C.banSao = C.banSao.filter((b) => !/\[(cay|bui)_/.test(b[2])); // anh Toản: không quay cây
  const mau = await taiMau([...C.banSao.map((b) => maMau(b[2])).filter(Boolean), ...mauLc]),
    datMau = [];
  C.banSao = C.banSao.filter((b) => {
    const ma = maMau(b[2]);
    if (!mau.has(ma)) return true;
    const [g, x, y, z] = [0, 1, 2, 3].map((i) => new T.Vector3(...doi(b.slice(3 + i * 3, 6 + i * 3)))),
      k = (v) => v.multiplyScalar(1000);
    datMau.push({ ma, ten: b[2], M: new T.Matrix4().makeBasis(k(x), k(z), k(y).negate()).setPosition(g) });
    return false;
  });
  // Xe tải đỗ ngoài đường nằm ngay trước máy quay ở cảnh cuối, che cổng: không quay.
  const vat = C.banSao
    .filter((b) => !/^Xe tải/.test(b[2]))
    .map((b) => {
      const hinh = lay(b[0]).map(([v, p]) => [v, doi(nhan(p, b.slice(3)))]);
      const h = new T.Box3();
      const p = new T.Vector3();
      for (const [, q] of hinh) for (let i = 0; i < q.length; i += 3) h.expandByPoint(p.set(q[i], q[i + 1], q[i + 2]));
      return { nhan: b[1], ten: b[2], hinh, h };
    });
  C.khuon = C.banSao = null;

  const gop = (loc) => vat.filter(loc).reduce((h, v) => h.union(v.h), new T.Box3());
  const hop = gop((v) => /^(Cột|Panel tường|Tôn tường|Tường bao|Tôn mái|Ốp mặt ngoài)$/.test(v.nhan));
  let nen = gop((v) => v.nhan === 'Nền');
  if (nen.isEmpty()) nen = hop.clone();
  const mong = gop((v) => v.nhan === 'Móng'),
    rao = gop((v) => /^Hàng rào/.test(v.nhan) && v.h.min.y < 9),
    tuong = gop((v) => /^(Panel tường|Tôn tường|Tường bao)$/.test(v.nhan)),
    cotXuong = vat.filter((v) => v.nhan === 'Cột' && /^Cột (biên|giữa)/.test(v.ten));
  const tam = nen.getCenter(new T.Vector3()),
    kt = nen.getSize(new T.Vector3());
  const co = Math.max(1, Math.hypot(kt.x, kt.z) / 108); // nhà lớn hơn nhà mẫu 60 × 90 m thì sương mù, trời lùi ra theo
  const lo = rao.isEmpty() ? [nen.min.x - 15, nen.min.z - 15, nen.max.x + 15, nen.max.z + 15] : [rao.min.x, rao.min.z, rao.max.x, rao.max.z];

  // ── tầng, lịch
  const matSan = C.san.map((z) => z / 1000);
  const tangCua = (v) => {
    if (!matSan.length) return 0;
    let t = 0;
    matSan.forEach((z, i) => {
      if (Math.abs(v.h.max.y - z) < Math.abs(v.h.max.y - matSan[t])) t = i;
    });
    return t + 2;
  };
  const san = matSan.map((z, i) => {
    const b = vat.filter((v) => v.nhan === 'Sàn' && tangCua(v) === i + 2).map((v) => v.h.min.y);
    return [b.length ? Math.max(z - 0.6, Math.min(...b)) : z - 0.15, z];
  });
  const btct = C.btct,
    keo = vat.find((v) => v.nhan === 'Kèo, dầm mái'),
    keoThep = !keo || !/bê tông/i.test(C.vatLieu[keo.hinh[0][0]].ten);
  const coc = vat.filter((v) => v.nhan === 'Cọc').map(({ h, hinh }) => ({ tron: hinh.reduce((n, [, p]) => n + p.length / 9, 0) > 12, x: (h.min.x + h.max.x) / 2, z: (h.min.z + h.max.z) / 2, dinh: h.max.y, dai: h.max.y - h.min.y, canh: h.max.x - h.min.x }));
  const mm = coc.length ? Math.round(coc[0].canh * 1000) : 0;
  const L = lapLich({
    btct,
    keoThep,
    soTang: matSan.length + 1,
    coc: coc.length ? { ten: `Ép ${coc.length} cọc ${coc[0].tron ? 'tròn D' + mm : mm + '×' + mm}`, tron: coc[0].tron } : null,
    vanPhong: !matSan.length && vat.some((v) => v.nhan === 'Sàn'),
    coMua: C.coMua,
    tienDo: C.tienDo,
  });

  // Cột bê tông dâng theo từng đợt đổ: x từ cao độ, y tới cao độ, z lúc bắt đầu đổ.
  const dotCot = L.cot.map((c, i) => new T.Vector3(i ? san[i - 1][0] - 0.3 : -5, i < san.length ? san[i][0] - 0.3 : 99, c.do_ + 0.05));
  while (dotCot.length < TANG_TOI_DA) dotCot.push(new T.Vector3(0, 0, 1e6));
  U.uCot = { value: dotCot.slice(0, TANG_TOI_DA) };
  U.uC = { value: new T.Vector4(tam.x, tam.z, kt.x / 2, kt.z / 2) };
  U.uL = { value: new T.Vector2(1 / kt.x, -nen.min.x / kt.x) };

  /** Thêm chuyển động dựng dần vào vật liệu: aD = véc tơ bay vào + lúc bắt đầu; aK = thời gian, kiểu, tham số.
   * Lúc tô điểm ảnh, kiểu là số nội suy nên phải so gần đúng; so bằng thì sàn hiện lốm đốm trước lúc đổ. */
  const dung = (m) => {
    m.onBeforeCompile = (sh) => {
      Object.assign(sh.uniforms, U);
      sh.vertexShader = sh.vertexShader.replace('#include <common>', `#include <common>\nuniform float uT;uniform vec3 uCot[${TANG_TOI_DA}];attribute vec4 aD;attribute vec3 aK;varying vec3 vK;varying vec3 vP;`).replace(
        '#include <begin_vertex>',
        `#include <begin_vertex>
 {float t=(uT-aD.w)/aK.x;vK=vec3(aK.y,clamp(t,0.,1.),aK.z);vP=position;float p=clamp(t,0.,1.);p=1.-pow(1.-p,3.);
 if(t<=0.)transformed=vec3(0.,-300.,0.);else if(aK.y==4.){float lv=-5.;for(int j=0;j<${TANG_TOI_DA};j++){float q=clamp((uT-uCot[j].z-aK.z*.9)/.45,0.,1.);if(q>0.)lv=max(lv,q>=1.?uCot[j].y:mix(uCot[j].x,min(uCot[j].y,uCot[j].x+14.),q));}transformed.y=min(position.y,lv);}else if(aK.y==1.)transformed.y=mix(aK.z,position.y,p);else if(aK.y==0.)transformed+=aD.xyz*(1.-p);}`,
      );
      sh.fragmentShader = sh.fragmentShader
        .replace('#include <common>', '#include <common>\nvarying vec3 vK;varying vec3 vP;uniform vec4 uC;uniform vec2 uL;')
        .replace(/void main\(\) \{/, 'void main() {if(abs(vK.x-2.)<.5){vec2 q=vP.xz-uC.xy;float e=length(max(abs(q)-uC.zw,0.));if(e>vK.y*vK.z)discard;}if(abs(vK.x-3.)<.5){if(1.-(vP.x*uL.x+uL.y)>vK.y*1.02)discard;}');
      if (m.userData.them) m.userData.them(sh);
    };
    m.customProgramCacheKey = () => 'dung' + (m.userData.khoa || '');
    return m;
  };

  // ── xếp lịch từng cấu kiện, gom hình theo vật liệu
  const TV = [],
    COT = [],
    nhom = C.vatLieu.map(() => []);
  for (const v of vat) {
    if (v.nhan === 'Cọc') continue;
    const m = v.h.getCenter(new T.Vector3());
    const phu = v.nhan === 'Cột' && !cotXuong.includes(v);
    let l = L.hien[phu ? 'Cột phụ' : v.nhan] ?? L.hien['*'];
    if (v.nhan === 'Cảnh quan' && /^(Xe|Người)/.test(v.ten)) l = L.hien.xe;
    if (v.nhan === 'Sàn' || v.nhan === 'Dầm sàn') l = L.hienSan(v.nhan, tangCua(v));
    const [t0, t1, kieu, ts, xep] = l;
    let u = kep(1 - (m.x - nen.min.x) / kt.x); // 0 ở cuối nhà, 1 ở mặt tiền
    if (xep === 'ra') u = Math.min(1, Math.hypot(Math.max(Math.abs(m.x - tam.x) - kt.x / 2, 0), Math.max(Math.abs(m.z - tam.z) - kt.z / 2, 0)) / 45);
    if (xep === 'cao') u = 0.35 * u + 0.65 * kep((m.y - hop.min.y) / (hop.max.y - hop.min.y));
    const lau = kieu >= 2 ? t1 - t0 : Math.min(1.1, t1 - t0),
      bd = kieu >= 2 ? t0 : t0 + (t1 - t0 - lau) * u;
    let D = [0, 0, 0],
      k2 = 0;
    if (kieu === 0) {
      if (ts === 'ngoai') {
        const a = [
          [m.x - hop.min.x, -3, 0],
          [hop.max.x - m.x, 3, 0],
          [m.z - hop.min.z, 0, -3],
          [hop.max.z - m.z, 0, 3],
        ].sort((p, q) => p[0] - q[0])[0];
        D = [a[1], 0, a[2]];
      } else D = [0, ts, 0];
    } else if (kieu === 1) k2 = v.h.min.y;
    else if (kieu === 2) k2 = ts * co;
    else if (kieu === 4) k2 = u;
    if (/^(Cột|Dầm sàn|Kèo, dầm mái|Xà gồ|Tôn mái)$/.test(v.nhan))
      TV.push({
        c: m,
        xong: bd + lau * 0.7,
        dinh: v.h.max.y,
        doc: v.h.max.x - v.h.min.x > v.h.max.z - v.h.min.z,
      });
    if (btct && cotXuong.includes(v))
      COT.push({
        x: m.x,
        z: m.z,
        bx: v.h.max.x - v.h.min.x,
        bz: v.h.max.z - v.h.min.z,
        u,
        dinh: v.h.max.y,
      });
    for (const [i, p] of v.hinh) nhom[i].push([p, [...D, bd], [lau, kieu, k2]]);
  }

  for (const v of datMau) {
    const xe = /^(Xe|Người)/.test(v.ten),
      [a, b] = L.hien[xe ? 'xe' : 'Cảnh quan'],
      e = v.M.elements,
      u = Math.min(1, Math.hypot(Math.max(Math.abs(e[12] - tam.x) - kt.x / 2, 0), Math.max(Math.abs(e[14] - tam.z) - kt.z / 2, 0)) / 45);
    Object.assign(v, { cay: !xe, tu: lp(a, b - 0.9, u), den: lp(a, b - 0.9, u) + 0.9 });
  }
  const veMau = dungMau(s, mau, datMau);

  // ── trời, nắng
  const nang0 = new T.Vector3(-0.95, 1.02, 0.85).normalize();
  const cauTroi = troi(nang0),
    canhTroi = new T.Scene();
  canhTroi.add(cauTroi, new T.Mesh(new T.CircleGeometry(1400, 40).rotateX(-Math.PI / 2).translate(0, -3, 0), new T.MeshBasicMaterial({ color: 0x8d9484 })));
  const pm = new T.PMREMGenerator(r);
  s.environment = pm.fromScene(canhTroi, 0, 1, 3000).texture;
  s.environmentIntensity = 0.62;
  const canhGuong = new T.Scene();
  canhGuong.add(troi(nang0, true));
  const guong = pm.fromScene(canhGuong, 0, 1, 3000).texture;
  cauTroi.scale.setScalar(co);
  s.add(cauTroi);
  s.fog = new T.Fog(MU, 340 * co, 1700 * co);
  const nang = new T.DirectionalLight(0xffecd0, 4.9);
  nang.target.position.copy(tam);
  nang.castShadow = true;
  const R = Math.max(kt.x, kt.z) * 0.5 + 48;
  Object.assign(nang.shadow.camera, {
    left: -R,
    right: R,
    top: R,
    bottom: -R,
    near: 20,
    far: 300 + 2 * R,
  });
  nang.shadow.mapSize.setScalar(Math.min(5120, r.capabilities.maxTextureSize));
  nang.shadow.bias = -0.00025;
  nang.shadow.normalBias = 0.06;
  nang.shadow.radius = 2.2;
  s.add(nang, nang.target);
  let lanCan = null;
  const datNang = (a, e) => {
    const h = new T.Vector3(-Math.cos(a) * Math.cos(e), Math.sin(e), Math.sin(a) * Math.cos(e));
    cauTroi.material.uniforms.sd.value.copy(h);
    nang.position.copy(tam).addScaledVector(h, 130 + R);
    lanCan?.datNang(h, cauTroi.material.uniforms.may.value);
  };

  // ── vật liệu
  const tai = new T.TextureLoader(),
    van = {};
  for (const ten of new Set(['co', ...C.vatLieu.map((v) => v.van).filter(Boolean)])) {
    const t = await tai.loadAsync(`van/${ten}.jpg`);
    t.wrapS = t.wrapT = T.RepeatWrapping;
    t.colorSpace = T.SRGBColorSpace;
    t.anisotropy = 8;
    van[ten] = t;
  }
  let soTamGiac = 0;
  C.vatLieu.forEach((v, iVl) => {
    const ds = nhom[iVl];
    if (!ds.length) return;
    const n = ds.reduce((a, q) => a + q[0].length / 3, 0);
    soTamGiac += n / 3;
    const P = new Float32Array(n * 3),
      Np = new Int8Array(n * 3),
      Ad = new Float32Array(n * 4),
      Ak = new Float32Array(n * 3);
    let o = 0;
    for (const [p, a, k] of ds) {
      P.set(p, o * 3);
      for (let i = 0; i < p.length; i += 9) {
        const ux = p[i + 3] - p[i], uy = p[i + 4] - p[i + 1], uz = p[i + 5] - p[i + 2]; // prettier-ignore
        const wx = p[i + 6] - p[i], wy = p[i + 7] - p[i + 1], wz = p[i + 8] - p[i + 2]; // prettier-ignore
        const x = uy * wz - uz * wy, y = uz * wx - ux * wz, z = ux * wy - uy * wx; // prettier-ignore
        const l = 127 / (Math.hypot(x, y, z) || 1);
        for (let j = 0; j < 3; j++) Np.set([x * l, y * l, z * l], o * 3 + i + j * 3);
      }
      for (let i = 0; i < p.length / 3; i++, o++) {
        Ad.set(a, o * 4);
        Ak.set(k, o * 3);
      }
    }
    ds.length = 0;
    const g = new T.BufferGeometry();
    g.setAttribute('position', new T.BufferAttribute(P, 3));
    g.setAttribute('normal', new T.BufferAttribute(Np, 3, true));
    g.setAttribute('aD', new T.BufferAttribute(Ad, 4));
    g.setAttribute('aK', new T.BufferAttribute(Ak, 3));

    const m = new T.MeshStandardMaterial({
      color: new T.Color().setRGB(v.mau[0] / 255, v.mau[1] / 255, v.mau[2] / 255, T.SRGBColorSpace),
      roughness: v.nham,
      metalness: v.kim * 0.7,
      side: T.DoubleSide,
    });
    let duc = v.duc;
    if (/kính/i.test(v.ten) && !/đố|khung/i.test(v.ten)) {
      Object.assign(m, {
        envMap: guong,
        roughness: 0.04,
        metalness: 0,
        envMapIntensity: 2.2,
      });
      if (/phản quang/.test(v.ten)) {
        m.color.setRGB(0.4, 0.5, 0.56);
        Object.assign(m, {
          metalness: 0.92,
          envMapIntensity: 1.05,
          roughness: 0.03,
        });
        duc = 0.93;
      } else if (/tối/.test(v.ten)) {
        m.color.setRGB(0.2, 0.27, 0.33);
        Object.assign(m, { metalness: 0.9, envMapIntensity: 1 });
      }
    }
    if (duc < 1) Object.assign(m, { transparent: true, opacity: duc, depthWrite: false });
    if (v.van) {
      m.userData.khoa = v.van;
      if (v.van === 'co') m.color.setRGB(0.72, 0.65, 0.86);
      else m.color.setRGB(1, 1, 1);
      const c = (v.coVan / 1000).toFixed(2),
        c2 = (v.coVan / 270).toFixed(2);
      m.userData.them = (sh) => {
        sh.uniforms.van = { value: van[v.van] };
        sh.fragmentShader = sh.fragmentShader
          .replace('#include <common>', NHIEU + '\n#include <common>\nuniform sampler2D van;')
          .replace('#include <color_fragment>', `{vec3 nn=abs(normalize(cross(dFdx(vP),dFdy(vP))));vec2 u=nn.y>.6?vP.xz:nn.x>.6?vP.zy:vP.xy;vec3 a=texture2D(van,u/${c}).rgb;vec3 b=texture2D(van,u.yx/${c2}+.37).rgb;diffuseColor.rgb*=mix(a,b,.4)*mix(.86,1.12,fbm(u*.12));}`);
      };
    }
    const me = new T.Mesh(g, dung(m));
    me.frustumCulled = false;
    me.receiveShadow = true;
    me.castShadow = duc > 0.8;
    me.customDepthMaterial = dung(
      new T.MeshDepthMaterial({
        depthPacking: T.RGBADepthPacking,
        side: T.DoubleSide,
      }),
    );
    if (m.transparent) me.renderOrder = 5;
    s.add(me);
  });

  // ── mặt đất có hố móng
  const { min: a0, max: a1 } = nen,
    x0 = a0.x,
    x1 = a1.x,
    z0 = a0.z,
    z1 = a1.z,
    ex = 2.4;
  const yd = Math.min(-0.3, C.cotNgoai / 1000 - 0.22),
    yh = Math.min(yd - 0.8, (mong.isEmpty() ? yd - 1 : mong.min.y) - 0.06);
  const khung = { L, hop, lo, nen, thap: btct && san.length > 0 };
  lanCan = C.lanCan === false ? null : dungLanCan(r, s, khung, tam, yd, C.rong / C.cao);
  // Xe khu lân cận dùng lại mẫu xe của nhà.
  const dsLc = (dau, ds = []) => {
    const ma = mauLc.filter((m) => m.startsWith(dau) && mau.has(m));
    return ma.length ? ds.map((M, i) => ({ ma: ma[(i * 7) % ma.length], M, tu: -1e4, den: -9e3, cay: true })) : [];
  };
  const xeLc = dsLc('xe_', lanCan?.xe),
    chayLc = lanCan?.chay ?? [],
    xeChay = dsLc('xe_', chayLc.map(() => new T.Matrix4())); // prettier-ignore
  const veXe = dungMau(s, mau, [...xeLc, ...xeChay], false);
  const veLc = (o, r_) => {
    xeChay.forEach((v, i) => {
      const [x, z, tocDo, chieu] = chayLc[i],
        q = (z + r_ * tocDo) % 700;
      v.M.makeRotationY(-chieu * (Math.PI / 2)).setPosition(x, yd + 0.06, tam.z + chieu * (q - 350));
    });
    veXe(o, r_);
  };
  const RD = 1400 * co;
  const sh = new T.Shape([[-RD, -RD], [RD, -RD], [RD, RD], [-RD, RD]].map((p) => new T.Vector2(p[0] + tam.x, p[1] + tam.z))); // prettier-ignore
  sh.holes.push(new T.Path([[x0 - ex, z0 - ex], [x0 - ex, z1 + ex], [x1 + ex, z1 + ex], [x1 + ex, z0 - ex]].map((p) => new T.Vector2(p[0], p[1])))); // prettier-ignore
  const vlDat = (khoa, frag) => {
    const m = new T.MeshStandardMaterial({
      roughness: 0.95,
      side: T.DoubleSide,
    });
    m.onBeforeCompile = (q) => {
      q.uniforms.van = { value: van.co };
      q.uniforms.uot = uUot;
      q.uniforms.lo = { value: new T.Vector4(...lo) };
      q.uniforms.dg = { value: new T.Vector3(x0 - 38, x1 + 12.5, z1 + 15) };
      q.vertexShader = q.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vP;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvP=(modelMatrix*vec4(position,1.)).xyz;');
      q.fragmentShader = q.fragmentShader
        .replace('#include <common>', NHIEU + '\n#include <common>\nvarying vec3 vP;uniform sampler2D van;uniform vec4 lo;uniform vec3 dg;uniform float uot;')
        .replace('#include <roughnessmap_fragment>', '#include <roughnessmap_fragment>\n{float vu=smoothstep(.5,.66,fbm(vP.xz*.34+9.));vu*=smoothstep(1.02,1.2,diffuseColor.r/max(diffuseColor.g,.001));diffuseColor.rgb*=1.-uot*(.2+.2*vu);roughnessFactor=mix(roughnessFactor,mix(.75,.34,vu),uot);}')
        .replace('#include <color_fragment>', '{vec3 d=mix(vec3(.30,.215,.14),vec3(.42,.32,.22),fbm(vP.xz*.35))*mix(.8,1.12,fbm(vP.xz*2.3+vP.y));' + frag + '}');
      if (khoa === 'datCo') lanCan?.nhanBong(q);
    };
    m.customProgramCacheKey = () => khoa;
    return m;
  };
  const matDat = new T.Mesh(
    new T.ShapeGeometry(sh).rotateX(Math.PI / 2).translate(0, yd, 0),
    vlDat(
      'datCo',
      `vec2 q=vP.xz;float e=max(max(lo.x-q.x,q.x-lo.z),max(lo.y-q.y,q.y-lo.w));vec3 co=texture2D(van,q/2.5).rgb;float xa=smoothstep(15.,70.,e);co=mix(mix(co,vec3(.205,.275,.105),.35),vec3(.20,.27,.11),xa);co=mix(co,vec3(.36,.36,.19),smoothstep(.45,.75,fbm(q*.011+4.))*.55)*mix(.70,1.2,fbm(q*.045))*mix(.88,1.1,fbm(q*.5));co=mix(vec3(dot(co,vec3(.3,.59,.11))),co,.74)*vec3(.84,.86,.9);float ro=clamp(1.25-(fwidth(q.x)+fwidth(q.y))*2.2,0.,1.);co*=mix(1.,mix(.62,1.32,vn(q*2.6)*.55+vn(q*7.1+3.)*.45),ro*.8);d*=mix(1.,mix(.74,1.2,vn(q*3.1+7.)*.5+vn(q*9.3)*.5),ro*.7);float cx=vn(q*1.3)*.5+vn(q*4.7+2.)*.3+vn(q*13.)*.2;co*=mix(1.,mix(.55,1.35,smoothstep(.25,.75,cx)),clamp(1.1-(fwidth(q.x)+fwidth(q.y))*1.2,0.,1.)*.6);co=mix(co,d*.9,smoothstep(.66,.80,fbm(q*.07+13.)+cx*.12)*.55*xa);float vx=abs(abs(fract(vn(q*.02)*2.+q.y*.043)-.5)*23.-1.1);d*=1.-.16*smoothstep(.35,.1,vx)*smoothstep(.35,.6,fbm(q*.05+2.));float g=min(abs(q.x-dg.x)-4.5,abs(q.x-dg.y)-5.);g=max(g,q.y-dg.z);g+=fbm(q*.35)*4.-2.+(cx-.5)*2.6;co=mix(d*.95,co,smoothstep(-.25,.45,g));diffuseColor.rgb=mix(d,co,smoothstep(-.3,.6,e+fbm(q*.3)*5.-2.5+(cx-.5)*3.));`,
    ),
  );
  matDat.receiveShadow = true;
  s.add(matDat);
  const ho = new T.Mesh(new T.BoxGeometry(x1 - x0 + 2 * ex, yd - yh, z1 - z0 + 2 * ex).translate(tam.x, (yd + yh) / 2, tam.z), vlDat('ho', 'diffuseColor.rgb=d*.92;'));
  ho.receiveShadow = true;
  ho.material.side = T.BackSide;
  s.add(ho);

  const may = dungCanh(
    s,
    {
      x0,
      x1,
      z0,
      z1,
      yd,
      yh,
      ex,
      TV,
      cot: COT,
      san,
      coc, // prettier-ignore
      dat: vlDat('lop', 'diffuseColor.rgb=d*.95;'),
      cao: hop.max.y,
      caoTuong: tuong.isEmpty() ? hop.max.y : Math.min(tuong.max.y, hop.max.y),
      caoCot: COT.length ? Math.min(...COT.map((c) => c.dinh)) : hop.max.y,
      sanTruoc: Math.max(8, x0 - lo[0]),
    },
    L,
    btct,
  );

  /** Đặt cảnh ở giờ phim o, giây thật r. */
  const dat = (o, r_) => {
    may(o, r_);
    veMau(o, r_);
    veLc(o, r_);
    U.uT.value = o;
    const w = L.troi(o);
    cauTroi.material.uniforms.may.value = w.may;
    cauTroi.material.uniforms.hz.value.lerpColors(MU, MU_MUA, w.may);
    s.fog.color.copy(cauTroi.material.uniforms.hz.value);
    s.fog.far = lp(1700, 800, w.may) * co;
    nang.intensity = lp(4.9, 0.9, w.may);
    s.environmentIntensity = lp(0.56, 0.95, w.may);
    uUot.value = w.uot;
    const k = kep((o - 4.7) / 1.2),
      e = k * k * (3 - 2 * k);
    ho.scale.y = Math.max(0.0001, 1 - e);
    ho.position.y = (yd - 0.012) * e;
  };
  return {
    s,
    ...khung,
    coMauXe: xeLc.length > 0 || datMau.some((v) => /^Xe/.test(v.ten)),
    soLanCan: lanCan?.so || 0,
    dat,
    datNang,
    soTamGiac,
  };
}
