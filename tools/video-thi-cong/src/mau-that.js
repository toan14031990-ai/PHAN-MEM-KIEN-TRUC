// Xe, cây, vật mẫu 3D có ảnh thật: bản sao nào trong mô hình có mã trong ngoặc vuông ở tên, ví dụ "Cây bóng mát [cay_bang]", thì thay hình bằng tệp mau/cay_bang.glb.
// Tệp GLB: mét, y hướng lên, gốc ở mặt đất, đầu xe hướng +x.
import * as T from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { em, sg } from './chung.js';

export const maMau = (ten) => /\[([a-z0-9_]+)\]/.exec(ten)?.[1];

/** Đọc các tệp mẫu cần dùng; thiếu tệp nào thì bỏ qua, bản sao đó giữ hình trong mô hình. */
export async function taiMau(ds) {
  const doc = new GLTFLoader(),
    kq = new Map();
  await Promise.all(
    [...new Set(ds)].map(async (ma) => {
      const k = await fetch(`mau/${ma}.glb`);
      if (!k.ok) return;
      const { scene } = await doc.parseAsync(await k.arrayBuffer(), '');
      scene.updateMatrixWorld(true);
      kq.set(ma, scene);
    }),
  );
  return kq;
}

/**
 * Đặt các mẫu vào cảnh s.
 * @param mau kết quả của taiMau
 * @param ds [{ ma, M: ma trận đặt trong cảnh, tu, den: lúc hiện, cay: mọc lên từ gốc }]
 * @param bong có đổ bóng vào bản đồ bóng của nắng không
 * @returns hàm vẽ (o, r)
 */
export function dungMau(s, mau, ds, bong = true) {
  const gio = { value: 0 },
    nhom = [];
  for (const [ma, canh] of mau) {
    const l = ds.filter((v) => v.ma === ma);
    if (!l.length) continue;
    const ve = [];
    canh.traverse((m) => {
      if (!m.isMesh) return;
      const vl = m.material;
      if (vl.name === 'kinh') Object.assign(vl, { roughness: 0.06, metalness: 0.75 }); // kính xe tối, soi trời
      const la = vl.transparent || vl.alphaTest > 0;
      if (la && vl.map) {
        // Lá: cắt theo ảnh, không pha trong suốt, để đúng trước sau và có bóng; gió đưa nhẹ phần cao.
        Object.assign(vl, { transparent: false, depthWrite: true, alphaTest: vl.alphaTest || 0.4, alphaToCoverage: true, side: T.DoubleSide });
        vl.onBeforeCompile = (sh) => {
          sh.uniforms.gio = gio;
          // Pháp tuyến của lá đã hướng ra ngoài tán: không lật ở mặt sau, nếu không nửa số lá bị đen.
          sh.fragmentShader = sh.fragmentShader.replace('#include <normal_fragment_begin>', T.ShaderChunk.normal_fragment_begin.replace(/float faceDirection = [^;]+;/, 'float faceDirection = 1.0;'));
          sh.vertexShader = sh.vertexShader
            .replace('#include <common>', '#include <common>\nuniform float gio;')
            .replace('#include <begin_vertex>', '#include <begin_vertex>\n{vec3 g=(instanceMatrix*vec4(position,1.)).xyz;transformed+=vec3(sin(gio*1.7+g.x*.6+g.y),0.,cos(gio*1.3+g.z*.6+g.y))*.012*max(position.y,0.)*.6;}');
        };
      }
      if (vl.map) vl.map.anisotropy = 8;
      const a = new T.InstancedMesh(m.geometry, vl, l.length);
      a.castShadow = bong && !vl.transparent;
      a.receiveShadow = true;
      a.frustumCulled = false;
      s.add(a);
      ve.push([a, m.matrixWorld.clone()]);
    });
    nhom.push({ l, ve });
  }
  const M = new T.Matrix4(),
    S = new T.Matrix4();
  return (o, r) => {
    gio.value = r;
    for (const { l, ve } of nhom) {
      const hien = l.some((v) => o > v.tu);
      for (const [a, goc] of ve) {
        a.visible = hien;
        if (!hien) continue;
        l.forEach((v, i) => {
          const k = em(sg(o, v.tu, v.den));
          const ngang = Math.max(1e-4, v.cay ? k * (0.4 + 0.6 * k) : k); // cây vươn cao trước, tán nở sau
          S.makeScale(ngang, Math.max(1e-4, k), ngang);
          a.setMatrixAt(i, M.copy(v.M).multiply(S).multiply(goc));
        });
        a.instanceMatrix.needsUpdate = true;
      }
    }
  };
}
