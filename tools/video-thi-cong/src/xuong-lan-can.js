// Các kiểu nhà máy, kho, văn phòng, sân bãi của khu công nghiệp xung quanh. Mỗi hàm xây trong hệ của lô: x sâu vào từ mặt đường, z dọc mặt đường.
import * as T from 'three';
import { NHIEU } from './nhieu.js';

/** Cách vẽ bề mặt, ghi ở từng đỉnh; xem veMat. */
export const M = { TRON: 0, TON: 1, MAI: 2, KINH: 3, SAN: 4, CUON: 5, NHUA: 6, PIN: 7, CO: 8, MAI_SANG: 9, RAO: 10 };

const TUONG = [0xe9e7e0, 0xdfe3e4, 0xd3d8da, 0xe6dfcf, 0xc3cbcf, 0xf0efea],
  PHU = [0x8d979d, 0x4f6d88, 0x9aa5a0, 0x74808a, 0xb3a58d],
  NHAN = [0x1f5f9e, 0xb23a2e, 0x1f7a55, 0xd98a1f, 0x2b3a48, 0x2a8aa0],
  MAI = [0x8fa3b0, 0x5f86a6, 0xb4b8b6, 0x9a5b4a, 0x6b8f86, 0xc3c6c4],
  THUNG = [0x84463a, 0x44617c, 0x4f7462, 0xa8acad, 0xa8784a, 0x5a6066, 0x8b5a4c, 0x3e5268, 0xc2c4c0],
  CHAN = 0x9c9a94,
  KINH = 0x35506a,
  SAT = 0x5b6369,
  TRANG = 0xeeeeea,
  TOI = 0x23272b;
export const DUONG = 0x55585b,
  VACH = 0xd8d8d2,
  HE = 0xb5b0a6,
  CO = 0x5d7440;
const TEN = ['NHÀ MÁY SỐ 1', 'KHO VẬN A2', 'XƯỞNG CƠ KHÍ', 'KHO LẠNH', 'NHÀ MÁY BAO BÌ', 'XƯỞNG GỖ', 'NHÀ MÁY NHỰA', 'TRUNG TÂM KHO', 'XƯỞNG MAY', 'LẮP RÁP ĐIỆN TỬ', 'VẬT LIỆU XÂY DỰNG', 'THỰC PHẨM'];

/** Gom các khối vào một lưới tam giác, màu và cách vẽ ghi theo đỉnh. */
export function thoXay() {
  const P = [],
    C = [],
    K = [],
    mau = new T.Color();
  let ox = 0,
    oz = 0,
    s = 1;
  const mat = (kieu, hex, ...v) => {
    mau.setHex(hex);
    for (let i = 1; i + 1 < v.length; i++)
      for (const p of [v[0], v[i], v[i + 1]]) {
        P.push(ox + s * p[0], p[1], oz + s * p[2]);
        C.push(mau.r, mau.g, mau.b);
        K.push(kieu);
      }
  };
  const hop = (kieu, hex, x0, y0, z0, x1, y1, z1, kieuNap = M.TRON, nap = hex) => {
    mat(kieu, hex, [x0, y0, z0], [x0, y0, z1], [x0, y1, z1], [x0, y1, z0]);
    mat(kieu, hex, [x1, y0, z1], [x1, y0, z0], [x1, y1, z0], [x1, y1, z1]);
    mat(kieu, hex, [x1, y0, z0], [x0, y0, z0], [x0, y1, z0], [x1, y1, z0]);
    mat(kieu, hex, [x0, y0, z1], [x1, y0, z1], [x1, y1, z1], [x0, y1, z1]);
    mat(kieuNap, nap, [x0, y1, z0], [x0, y1, z1], [x1, y1, z1], [x1, y1, z0]);
  };
  const phang = (kieu, hex, x0, z0, x1, z1, y) => mat(kieu, hex, [x0, y, z0], [x0, y, z1], [x1, y, z1], [x1, y, z0]);
  /** Trụ đứng n cạnh, chóp cao thêm nhon. */
  const tru = (hex, x, z, r, y0, y1, nhon = 0, n = 10, tren = r) => {
    const q = (i, R) => [x + R * Math.cos((i * 2 * Math.PI) / n), z - R * Math.sin((i * 2 * Math.PI) / n)];
    for (let i = 0; i < n; i++) {
      const a = q(i, r),
        b = q(i + 1, r),
        c = q(i, tren),
        d = q(i + 1, tren);
      mat(M.TRON, hex, [a[0], y0, a[1]], [b[0], y0, b[1]], [d[0], y1, d[1]], [c[0], y1, c[1]]);
      mat(M.TRON, hex, [c[0], y1, c[1]], [d[0], y1, d[1]], [x, y1 + nhon, z]);
    }
  };
  return {
    hop,
    phang,
    mat,
    tru,
    /** Đặt hệ của lô: gốc (x, z), quay = -1 thì quay nửa vòng. */
    datGoc(x, z, quay = 1) {
      ox = x;
      oz = z;
      s = quay;
    },
    raNgoai: (x, z) => [ox + s * x, oz + s * z, s],
    luoi() {
      const g = new T.BufferGeometry();
      g.setAttribute('position', new T.Float32BufferAttribute(P, 3));
      g.setAttribute('color', new T.Float32BufferAttribute(C, 3));
      g.setAttribute('kieu', new T.Float32BufferAttribute(K, 1));
      g.computeVertexNormals();
      return g;
    },
  };
}

/** Vật liệu chung của khu lân cận: màu ở đỉnh, còn sóng tôn, ô kính, mạch bê tông, vết bẩn vẽ theo toạ độ (mét) nên không cần ảnh. */
export function veMat(y0, themBong) {
  const m = new T.MeshStandardMaterial({ vertexColors: true, roughness: 0.82 });
  m.onBeforeCompile = (q) => {
    q.uniforms.y0 = { value: y0 };
    q.vertexShader = q.vertexShader.replace('#include <common>', '#include <common>\nattribute float kieu;varying float vK;varying vec3 vP;varying vec3 vNg;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvP=position;vK=kieu;vNg=normal;');
    q.fragmentShader = q.fragmentShader
      .replace(
        '#include <common>',
        NHIEU +
          `
#include <common>
varying float vK;varying vec3 vP;varying vec3 vNg;uniform float y0;
float tR,tM;vec3 tN;
float soc(float u,float p,float a,float b){float r=fract(u/p);return smoothstep(0.,a,r)-smoothstep(b,b+a,r);}
float vach(float u,float p,float w,float f){float r=abs(fract(u/p+.5)-.5)*p;return (1.-smoothstep(w,w+max(f,.004),r))*min(1.,w*3./max(f,.0001));}`,
      )
      .replace(
        '#include <color_fragment>',
        `#include <color_fragment>
{int k=int(vK+.5);vec3 n=normalize(vNg);vec2 t=abs(n.y)>.995?vec2(1.,0.):normalize(vec2(-n.z,n.x));
float u=dot(vP.xz,t),y=vP.y-y0,f=fwidth(u),fy=fwidth(y);vec3 c=diffuseColor.rgb;tR=.82;tM=0.;tN=vec3(0.);
if(k==1||k==2||k==9){float p=k==1?.3:.42,mo=1.-smoothstep(.12,.36,f/p),r=fract(u/p);
 c*=1.+(soc(u,p,.16,.42)-.45)*.16*mo;tN=vec3(t.x,0.,t.y)*((step(.42,r)-step(.58,r))-(1.-step(.16,r)))*.55*mo;
 float tam=h21(vec2(floor(u/1.08),k==1?floor(y/7.):0.));c*=.965+.07*tam;tR=k==1?.55:.5;tM=.12;
 if(k==1){c*=mix(1.,.80,smoothstep(.52,.86,fbm(vec2(u*1.1,y*.10+3.)))*smoothstep(12.,0.,y)*.8);c*=mix(.80,1.,smoothstep(.9,2.6,y+fbm(vec2(u*.7,1.))*.8));}
 else{float d=dot(vP.xz,vec2(t.y,-t.x));c*=1.-.16*vach(d,11.8,.05,fwidth(d));c*=mix(.80,1.08,fbm(vec2(u*.5,d*.06)));c=mix(c,vec3(.42,.36,.30)*c*2.,smoothstep(.62,.85,fbm(vP.xz*.09))*.28);
  if(k==9){float s=step(.5,fract(u/9.))*step(fract(u/9.),.62);s*=smoothstep(.10,.12,fract(d/11.8))*smoothstep(.92,.9,fract(d/11.8));c=mix(c,vec3(.72,.80,.82),s*.8);}}}
else if(k==3){vec2 o=vec2(u/1.45,y/1.8),i=floor(o);float kh=max(vach(u,1.45,.035,f),vach(y,1.8,.035,fy));float h=h21(i);
 c=mix(c*(.55+.7*h),vec3(.60,.60,.56),step(.80,h)*.55);tR=.10+.12*h;tM=.55;c=mix(c,vec3(.72,.74,.75),kh);tR=mix(tR,.5,kh);tM=mix(tM,.1,kh);
 tN=vec3(h21(i+3.)-.5,h21(i+7.)-.5,h21(i+9.)-.5)*.035;}
else if(k==4){vec2 g=vP.xz;c*=mix(.80,1.12,fbm(g*.16))*mix(.93,1.05,vn(g*2.3));float j=max(vach(g.x,5.,.035,fwidth(g.x)),vach(g.y,5.,.035,fwidth(g.y)));c*=1.-.32*j;c*=mix(1.,.72,smoothstep(.60,.82,fbm(g*.42+11.)));tR=.9;}
else if(k==5){float mo=1.-smoothstep(.25,.6,fy/.2);c*=1.-.22*mo*step(.8,fract(y/.2));tR=.5;tM=.2;}
else if(k==6){vec2 g=vP.xz;c*=mix(.74,1.16,fbm(g*.11))*mix(.90,1.08,vn(g*5.));c=mix(c,vec3(.33,.31,.28),smoothstep(.55,.85,fbm(g*.05+5.))*.22);tR=.88;}
else if(k==7){float d=dot(vP.xz,vec2(t.y,-t.x));float g=max(vach(u,1.05,.03,f),vach(d,1.9,.03,fwidth(d)));c=mix(c*(.8+.4*h21(floor(vec2(u/1.05,d/1.9)))),vec3(.55,.58,.60),g);tR=.18;tM=.35;}
else if(k==8){vec2 g=vP.xz;c*=mix(.68,1.25,fbm(g*.22))*mix(.80,1.16,vn(g*3.1));tR=.96;}
else if(k==10){c*=1.-.14*vach(u,3.2,.14,f);c*=mix(1.,.72,smoothstep(.45,.8,fbm(vec2(u*.8,y*.5)))*.8)*mix(.75,1.,smoothstep(0.,.5,y));}
else{c*=mix(.92,1.05,fbm(vP.xz*.5+y*.4));}
if(k!=4&&k!=6&&k!=8&&abs(n.y)<.5)c*=mix(.72,1.,smoothstep(-.1,1.1,y));
diffuseColor.rgb=c;}`,
      )
      .replace('#include <roughnessmap_fragment>', '#include <roughnessmap_fragment>\nroughnessFactor=tR;')
      .replace('#include <metalnessmap_fragment>', '#include <metalnessmap_fragment>\nmetalnessFactor=tM;')
      .replace('#include <normal_fragment_maps>', '#include <normal_fragment_maps>\nnormal=normalize(normal+(viewMatrix*vec4(tN,0.)).xyz);');
    themBong?.(q);
  };
  m.customProgramCacheKey = () => 'lanCan' + !!themBong;
  return m;
}

/** Tấm chữ tên nhà máy (tên chung, không phải hãng có thật). */
export function bangTen() {
  const cv = document.createElement('canvas');
  cv.width = 1024;
  cv.height = 128 * TEN.length;
  const x = cv.getContext('2d');
  x.font = "800 92px 'Segoe UI', Inter, Arial, sans-serif";
  x.textBaseline = 'middle';
  x.fillStyle = '#fff';
  const rong = TEN.map((t, i) => {
    const w = Math.min(1000, x.measureText(t).width);
    x.fillText(t, 8, 128 * i + 66, 1000);
    return (w + 16) / 1024;
  });
  const anh = new T.CanvasTexture(cv);
  anh.colorSpace = T.SRGBColorSpace;
  anh.anisotropy = 8;
  const P = [],
    UV = [],
    C = [],
    mau = new T.Color();
  return {
    so: TEN.length,
    /** Chữ cao h đặt trên mặt x = x0 của lô nhìn ra đường, từ z0 trở đi. */
    ve(tho, i, hex, x0, y, z0, h) {
      const w = h * 8 * rong[i],
        v1 = 1 - i / TEN.length,
        v0 = 1 - (i + 1) / TEN.length,
        A = (z, y1) => {
          const [a, b] = tho.raNgoai(x0, z);
          return [a, y1, b];
        };
      mau.setHex(hex);
      for (const [z, yy, u, v] of [
        [z0, y, 0, v0],
        [z0 + w, y, rong[i], v0],
        [z0 + w, y + h, rong[i], v1],
        [z0, y, 0, v0],
        [z0 + w, y + h, rong[i], v1],
        [z0, y + h, 0, v1],
      ]) {
        P.push(...A(z, yy));
        UV.push(u, v);
        C.push(mau.r, mau.g, mau.b);
      }
      return w;
    },
    luoi() {
      const g = new T.BufferGeometry();
      g.setAttribute('position', new T.Float32BufferAttribute(P, 3));
      g.setAttribute('uv', new T.Float32BufferAttribute(UV, 2));
      g.setAttribute('color', new T.Float32BufferAttribute(C, 3));
      g.computeVertexNormals();
      return new T.Mesh(g, new T.MeshStandardMaterial({ map: anh, vertexColors: true, alphaTest: 0.35, alphaToCoverage: true, side: T.DoubleSide, roughness: 0.5 }));
    },
  };
}

/** Bộ hàm dựng nhà trên thợ xây tho; ngau: số ngẫu nhiên cố định; y: cao độ sân lô. */
export function boNha(tho, chu, ngau, y) {
  const { hop, mat, tru } = tho;
  const chon = (a) => a[Math.floor(ngau() * a.length)];

  /** Dãy cửa sổ đứng riêng từng ô, trên mặt x = x0 (theo z) hoặc mặt z (theo x). */
  const cuaSo = (matX, c, a, b, y0, h, buoc, rong) => {
    const n = Math.max(1, Math.floor((b - a) / buoc)),
      le = (b - a - n * buoc) / 2,
      e = 0.07;
    for (let i = 0; i < n; i++) {
      const q = a + le + (i + 0.5) * buoc - rong / 2;
      if (matX) {
        hop(M.TRON, TRANG, c - e, y0 - 0.12, q - 0.12, c + e, y0 + h + 0.12, q + rong + 0.12);
        hop(M.KINH, KINH, c - e * 1.8, y0, q, c + e * 1.8, y0 + h, q + rong);
      } else {
        hop(M.TRON, TRANG, q - 0.12, y0 - 0.12, c - e, q + rong + 0.12, y0 + h + 0.12, c + e);
        hop(M.KINH, KINH, q, y0, c - e * 1.8, q + rong, y0 + h, c + e * 1.8);
      }
    }
  };

  /** Mái dốc hai phía trên hình chữ nhật, nóc chạy theo x hoặc z, có quả cầu hoặc nóc gió, máng, ống xối. */
  const maiDoc = (mau, x0, z0, x1, z1, h, doc) => {
    const theoX = doc === 'x',
      a0 = theoX ? z0 : x0,
      a1 = theoX ? z1 : x1,
      b0 = theoX ? x0 : z0,
      b1 = theoX ? x1 : z1,
      rong = a1 - a0,
      n = rong > 40 ? 2 : 1,
      w = rong / n,
      cao = (w / 2) * 0.12,
      e = 0.45,
      kieu = ngau() < 0.6 ? M.MAI_SANG : M.MAI,
      noc = ngau() < 0.45,
      pin = ngau() < 0.22;
    const p = (a, yy, b) => (theoX ? [b, yy, a] : [a, yy, b]);
    // Hai cách đặt trục đổi chiều quay của mặt, nên đảo thứ tự đỉnh để pháp tuyến hướng ra ngoài.
    const m = (k, hex, ...v) => mat(k, hex, ...(theoX ? v.reverse() : v));
    for (let i = 0; i < n; i++) {
      const l = a0 + i * w - (i === 0 ? e : 0),
        r = a0 + (i + 1) * w + (i === n - 1 ? e : 0),
        g = a0 + (i + 0.5) * w,
        t = y + h + 0.06;
      const len = (a) => t + cao * (1 - Math.abs(a - g) / (w / 2));
      m(kieu, mau, p(l, t, b0 - e), p(l, t, b1 + e), p(g, t + cao, b1 + e), p(g, t + cao, b0 - e));
      m(kieu, mau, p(r, t, b1 + e), p(r, t, b0 - e), p(g, t + cao, b0 - e), p(g, t + cao, b1 + e));
      for (const [b, dau] of [
        [b0 - e, 1],
        [b1 + e, -1],
      ]) {
        // prettier-ignore
        const v = [p(l, t - 0.25, b), p(r, t - 0.25, b), p(r, t, b), p(g, t + cao, b), p(l, t, b)];
        m(M.TON, 0xd7dadb, ...(dau > 0 ? v.reverse() : v));
      }
      if (noc) {
        const q = [p(g - 1.1, 0, b0 + 4), p(g + 1.1, 0, b1 - 4)];
        hop(M.CUON, 0xc9cdce, Math.min(q[0][0], q[1][0]), t + cao - 0.3, Math.min(q[0][2], q[1][2]), Math.max(q[0][0], q[1][0]), t + cao + 1, Math.max(q[0][2], q[1][2]), M.MAI, mau);
      } else
        for (let b = b0 + 6; b < b1 - 4; b += 9.5)
          for (const d of [-0.22, 0.22]) {
            const q = p(g + d * w, 0, b),
              yy = len(g + d * w);
            tru(0xc6cbcd, q[0], q[2], 0.28, yy - 0.1, yy + 0.4, 0, 8);
            tru(0xd9dcdd, q[0], q[2], 0.46, yy + 0.4, yy + 0.85, 0.22, 8, 0.4);
          }
      if (pin)
        for (const [u0, u1] of [
          [0.14, 0.42],
          [0.58, 0.86],
        ]) {
          // prettier-ignore
          const c0 = l + (r - l) * u0,
            c1 = l + (r - l) * u1;
          m(M.PIN, 0x16264a, p(c0, len(c0) + 0.18, b0 + 5), p(c0, len(c0) + 0.18, b1 - 5), p(c1, len(c1) + 0.18, b1 - 5), p(c1, len(c1) + 0.18, b0 + 5));
        }
    }
    // Máng nước và ống xối hai mép
    for (const a of [a0 - e, a1 + e]) {
      const q = [p(a - 0.13, 0, b0 - e), p(a + 0.13, 0, b1 + e)];
      hop(M.TRON, 0xdfe2e3, Math.min(q[0][0], q[1][0]), y + h - 0.2, Math.min(q[0][2], q[1][2]), Math.max(q[0][0], q[1][0]), y + h + 0.1, Math.max(q[0][2], q[1][2]));
      const c = a < a0 ? a0 - 0.1 : a1 + 0.1;
      for (let b = b0 + 0.4; b < b1; b += 12) {
        const o = p(c, 0, b);
        hop(M.TRON, 0xc9cdcf, o[0] - 0.09, y, o[2] - 0.09, o[0] + 0.09, y + h, o[2] + 0.09);
      }
    }
  };

  /** Cửa cuốn trên mặt x = c, có khung và mái đón. */
  const cuaCuon = (c, z, w, h, mauDon) => {
    hop(M.TRON, SAT, c - 0.1, y, z - w / 2 - 0.2, c + 0.1, y + h + 0.25, z + w / 2 + 0.2);
    hop(M.CUON, 0xb9bfc2, c - 0.16, y, z - w / 2, c + 0.1, y + h, z + w / 2);
    if (mauDon !== undefined) hop(M.TRON, mauDon, c - 2.2, y + h + 0.45, z - w / 2 - 0.6, c, y + h + 0.68, z + w / 2 + 0.6);
  };

  /** Xe đầu kéo và thùng, đuôi thùng quay về phía +x. */
  const xeThung = (x, z, hex) => {
    hop(M.TON, hex, x - 12.4, y + 1.25, z - 1.22, x, y + 3.95, z + 1.22);
    hop(M.TRON, TOI, x - 12.2, y + 0.95, z - 0.5, x - 0.2, y + 1.25, z + 0.5);
    const cab = ngau() < 0.75;
    if (cab) {
      const m = chon([0xe8e8e4, 0xa7322a, 0x2c5b92, 0xe8e8e4]);
      hop(M.TRON, m, x - 15.2, y + 0.75, z - 1.2, x - 13.1, y + 2.1, z + 1.2);
      hop(M.TRON, m, x - 14.9, y + 2.1, z - 1.15, x - 13.1, y + 3.3, z + 1.15);
      hop(M.KINH, 0x1d2a35, x - 15.02, y + 2.12, z - 1.05, x - 14.4, y + 2.95, z + 1.18);
    }
    for (const q of [x - 1.6, x - 2.9, ...(cab ? [x - 11.6, x - 14.4] : [])]) for (const d of [-1.1, 0.8]) hop(M.TRON, 0x17191b, q - 0.5, y, z + d, q + 0.5, y + 1, z + d + 0.3);
  };

  const xuong = (x0, z0, x1, z1, h, { cong = 2, kho = false, truoc = true } = {}) => {
    const tuong = chon(TUONG),
      phu = chon(PHU),
      nhan = chon(NHAN),
      mai = chon(MAI),
      doc = x1 - x0 > z1 - z0 ? 'x' : 'z';
    hop(M.TRON, CHAN, x0, y, z0, x1, y + 1.1, z1);
    const kieu = ngau(),
      g = kieu < 0.5 ? h * 0.62 : h - 1.4;
    hop(M.TON, tuong, x0, y + 1.1, z0, x1, y + g, z1);
    hop(M.TON, phu, x0, y + g, z0, x1, y + h, z1);
    maiDoc(mai, x0, z0, x1, z1, h, doc);
    // Mặt tiền: tường chắn mái có viền màu, tên nhà máy
    const cao = h + (doc === 'x' ? Math.min(4, (z1 - z0) / (z1 - z0 > 40 ? 4 : 2) * 0.12) : 0) + 1; // prettier-ignore
    if (truoc) {
      hop(M.TON, tuong, x0 - 0.35, y + h - 2.2, z0 - 0.3, x0 + 0.25, y + cao, z1 + 0.3);
      hop(M.TRON, nhan, x0 - 0.42, y + cao - 0.45, z0 - 0.38, x0 + 0.32, y + cao, z1 + 0.38);
      const co = Math.min(1.7, (z1 - z0) / 13);
      chu.ve(tho, Math.floor(ngau() * chu.so), nhan, x0 - 0.45, y + h - 1.9 + (cao - h) * 0.35, z0 + 2.2, co);
    }
    const yc = y + h * 0.6;
    for (const z of [z0, z1]) cuaSo(false, z, x0 + 2, x1 - 2, y + 2, 1.4, 7.5, 3.4);
    for (const z of [z0, z1]) hop(M.CUON, 0xaab2b6, x0 + 3, yc, z - 0.05, x1 - 3, yc + 0.9, z + 0.05);
    cuaSo(true, x1, z0 + 2, z1 - 2, y + 2, 1.4, 7.5, 3.4);
    if (kho) {
      const n = Math.max(2, Math.floor((z1 - z0 - 6) / 5.4));
      hop(M.TRON, nhan, x0 - 3, y + 4.9, z0 + 2.5, x0, y + 5.15, z1 - 2.5);
      for (let i = 0; i < n; i++) {
        const z = z0 + 3 + ((i + 0.5) * (z1 - z0 - 6)) / n;
        cuaCuon(x0, z, 3.2, 4.2);
        if (ngau() < 0.45) xeThung(x0 - 0.7, z, chon(THUNG));
      }
    } else {
      for (let i = 0; i < cong; i++) cuaCuon(x0, z0 + ((i + 0.5) * (z1 - z0)) / cong, 4.4, 4.8, nhan);
      if (truoc) cuaSo(true, x0, z0 + 1, z1 - 1, y + 6, 1.1, 6, 2.6);
    }
    return { tuong, nhan };
  };

  /** Nhà văn phòng, nhà máy mái bằng: h chia tầng 3,6 m. */
  const vanPhong = (x0, z0, x1, z1, tang, { kieu = ngau(), nhan = chon(NHAN), ten = true } = {}) => {
    const t = 3.6,
      h = tang * t,
      tuong = chon(TUONG);
    hop(M.TRON, tuong, x0, y, z0, x1, y + h + 0.9, z1, M.SAN, 0xa9aba9);
    const e = 0.14;
    if (kieu < 0.35) {
      // Vách kính lớn mặt trước, hai bên cửa sổ băng
      hop(M.KINH, KINH, x0 - e, y + 0.5, z0 + 1.2, x0 + 0.1, y + h - 0.1, z1 - 1.2);
      for (let i = 1; i < tang; i++) hop(M.TRON, TRANG, x0 - e - 0.1, y + i * t - 0.18, z0 + 1, x0, y + i * t + 0.18, z1 - 1);
      for (let i = 0; i < tang; i++) for (const z of [z0, z1]) cuaSo(false, z, x0 + 1, x1 - 1, y + i * t + 1, 1.7, 3.8, 2.4);
    } else if (kieu < 0.7) {
      for (let i = 0; i < tang; i++) {
        hop(M.KINH, KINH, x0 - e, y + i * t + 1, z0 - e, x1 + e, y + i * t + 2.75, z1 + e);
        hop(M.TRON, TRANG, x0 - 0.4, y + i * t + 2.85, z0 - 0.4, x1 + 0.4, y + i * t + 3.05, z1 + 0.4);
      }
    } else
      for (let i = 0; i < tang; i++) {
        cuaSo(true, x0, z0 + 0.6, z1 - 0.6, y + i * t + 1, 1.75, 3.3, 2);
        cuaSo(true, x1, z0 + 0.6, z1 - 0.6, y + i * t + 1, 1.75, 3.3, 2);
        for (const z of [z0, z1]) cuaSo(false, z, x0 + 0.6, x1 - 0.6, y + i * t + 1, 1.75, 3.3, 2);
      }
    hop(M.TRON, nhan, x0 - 0.2, y + h + 0.5, z0 - 0.2, x1 + 0.2, y + h + 0.95, z1 + 0.2, M.SAN, 0xa9aba9);
    // Sảnh vào
    const zc = (z0 + z1) / 2;
    hop(M.KINH, KINH, x0 - 0.25, y, zc - 2.2, x0 + 0.1, y + 3, zc + 2.2);
    hop(M.TRON, TRANG, x0 - 3, y + 3.1, zc - 3.4, x0, y + 3.4, zc + 3.4);
    for (const d of [-3.1, 3.1]) hop(M.TRON, TRANG, x0 - 2.8, y, zc + d - 0.15, x0 - 2.5, y + 3.1, zc + d + 0.15);
    // Máy lạnh, bồn nước trên mái
    const w = x1 - x0,
      l = z1 - z0,
      dinh = y + h + 0.95;
    for (let i = 0; i < Math.min(8, (w * l) / 90); i++) {
      const x = x0 + 1.5 + ngau() * (w - 4.5),
        z = z0 + 1.5 + ngau() * (l - 4.5);
      hop(M.CUON, 0xc4c8c9, x, dinh - 0.3, z, x + 1.8, dinh + 1.1, z + 1.3);
    }
    for (const d of [0, 2]) tru(0xd3d8da, x1 - 2, z1 - 2 - d, 0.75, dinh - 0.3, dinh + 1.7, 0.3, 12);
    if (ten && l > 16) chu.ve(tho, Math.floor(ngau() * chu.so), 0xffffff, x0 - 0.22, y + h - 0.9, z0 + 1.6, 1.15);
  };

  const bon = (x, z, r, h) => {
    tru(0xe1e4e4, x, z, r, y, y + h, r * 0.2, 24);
    for (const u of [0.33, 0.66, 0.99]) tru(0xb9bec0, x, z, r + 0.06, y + h * u - 0.12, y + h * u, 0, 24);
    hop(M.TRON, SAT, x - r - 0.5, y, z - 0.3, x - r, y + h + 1, z + 0.3);
  };

  const thungHang = (x, z, tang, doc) => {
    for (let i = 0; i < tang; i++) hop(M.TON, chon(THUNG), x, y + i * 2.6, z, x + (doc ? 12.2 : 2.44), y + i * 2.6 + 2.56, z + (doc ? 2.44 : 12.2), M.TON);
  };

  /** Tường rào quanh lô, mặt đường là trụ và song sắt, chừa cổng rộng 9 m ở zc; nhà bảo vệ cạnh cổng. */
  const rao = (sau, dai, zc) => {
    const g = 4.5;
    for (const z of [0.1, dai - 0.3]) hop(M.RAO, 0xd9d5ca, 0, y, z, sau, y + 2, z + 0.2);
    hop(M.RAO, 0xd9d5ca, sau - 0.3, y, 0, sau - 0.1, y + 2, dai);
    for (const [a, b] of [
      [0, zc - g],
      [zc + g, dai],
    ]) {
      // prettier-ignore
      hop(M.TRON, 0xd0cbbf, 0, y, a, 0.22, y + 0.6, b);
      for (const q of [0.9, 1.75]) hop(M.TRON, SAT, 0.08, y + q, a, 0.14, y + q + 0.06, b);
      for (let z = a + 0.4; z < b; z += 0.4) hop(M.TRON, SAT, 0.095, y + 0.6, z, 0.125, y + 1.9, z + 0.03);
      for (let z = a; z <= b + 0.01; z += (b - a) / Math.max(1, Math.round((b - a) / 4))) hop(M.TRON, 0xe6e1d6, -0.08, y, z - 0.2, 0.32, y + 2.15, z + 0.2);
    }
    for (const z of [zc - g, zc + g]) hop(M.TRON, 0xe6e1d6, -0.35, y, z - 0.4, 0.5, y + 2.9, z + 0.4);
    hop(M.TRON, 0xd9dcdc, 0.05, y + 0.1, zc - g + 0.4, 0.15, y + 1.6, zc - 1.5); // cánh cổng kéo hé
    const b = zc + g + 0.8;
    hop(M.TRON, 0xefece3, 1.4, y, b, 4.4, y + 2.8, b + 3);
    hop(M.KINH, KINH, 1.34, y + 1, b - 0.06, 4.46, y + 2.1, b + 2.2);
    hop(M.TRON, 0xc9c4b8, 1, y + 2.8, b - 0.4, 4.8, y + 3, b + 3.4);
  };

  return { xuong, vanPhong, bon, thungHang, xeThung, rao, chon };
}
