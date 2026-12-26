// Máy quay và hậu kỳ (bóng khe, tông màu, tối góc).
import * as T from 'three';
import { cong, kep, lp, sg } from './chung.js';

const RAD = Math.PI / 180,
  FOV = 30;
const vs = 'varying vec2 v;void main(){v=uv;gl_Position=vec4(position.xy,0.,1.);}';

/** Góc quay theo giờ phim: vòng quanh nhà trong lúc dựng, kết ở mặt tiền. */
export function datMay(N, o, tiLe) {
  const { d, cuoi } = N.L;
  // Mốc của nhà 3 tầng, đoạn sau móng co giãn theo lịch của nhà.
  const o3 = o <= 5 ? o : o >= 21 + d ? o - d : 5 + ((o - 5) * 16) / (16 + d);
  const c = (...K) => cong(o3, K);
  const a = c([-21, 2], [-10, 18], [-5.5, 26], [0, 44], [6, 82], [16, 165], [24, 238], [31, 304], [36, 322], [42, 334]) * RAD;
  const e = c([-21, 13], [-16, 17], [-10, 23], [-5.5, 22], [0, 28], [8, 24], [16, 21], [24, 19], [31, 15.5], [36, 11.5], [42, 8]) * RAD;
  const le = c([0, 0.84], [16, 0.84], [28, 0.8], [34, 0.82], [42, 0.9]);
  const yMin = c([0, -1.5], [18, -1], [30, -0.2], [42, -0.2]);
  const san = Math.max(0, c([0, 0], [26, 0], [33, 1], [42, 0.8]));
  const cao = Math.max(0, N.thap ? c([4, 0], [7, 17], [21, 17], [23.4, 0]) : c([4, 0], [7, 13], [20, 13], [23, 0]));
  const gan = Math.max(0, c([-21, 1], [-16.5, 0.93], [-12.5, 0.12], [-9, 0.12], [-6, 0.72], [-3, 0.38], [0.6, 0]));
  N.datNang(c([-10, -35], [0, -15], [8, 45], [16, 110], [24, 185], [31, 262], [36, 305], [42, 322]) * RAD, c([-10, 34], [0, 38], [14, 52], [28, 46], [42, 36]) * RAD);

  const { hop, lo, nen } = N;
  const huong = new T.Vector3(-Math.cos(a) * Math.cos(e), Math.sin(e), Math.sin(a) * Math.cos(e));
  const P = [];
  for (const x of [hop.min.x, hop.max.x]) for (const y of [yMin, hop.max.y]) for (const z of [hop.min.z, hop.max.z]) P.push(new T.Vector3(x, y, z));
  const dich = hop.getCenter(new T.Vector3());
  if (cao > 0) P.push(dich.clone().setY(hop.max.y + cao));
  if (san > 0) for (const u of [-1, 1]) P.push(new T.Vector3(hop.min.x - (hop.min.x - lo[0]) * san, 0, dich.z + u * kep((hop.max.z - hop.min.z) * 0.45, 13, 26)));
  // Lùi vừa khít rồi canh giữa hình chiếu của nhà.
  const f = huong.clone().negate(),
    phai = f
      .clone()
      .cross(new T.Vector3(0, 1, 0))
      .normalize(),
    len = phai.clone().cross(f);
  const tv = Math.tan((FOV * RAD) / 2),
    th = tv * tiLe;
  let D = 60;
  for (let it = 0; it < 30; it++) {
    let x0 = 9, x1 = -9, y0 = 9, y1 = -9; // prettier-ignore
    const mat = dich.clone().addScaledVector(huong, D);
    for (const p of P) {
      const q = p.clone().sub(mat),
        z = Math.max(1, q.dot(f)),
        x = q.dot(phai) / z / th,
        y = q.dot(len) / z / tv;
      x0 = Math.min(x0, x);
      x1 = Math.max(x1, x);
      y0 = Math.min(y0, y);
      y1 = Math.max(y1, y);
    }
    dich.addScaledVector(phai, ((x0 + x1) / 2) * th * D).addScaledVector(len, ((y0 + y1) / 2) * tv * D);
    D *= 1 + (Math.max((x1 - x0) / 2 / le, (y1 - y0) / 2 / (le * 0.86)) - 1) * 0.7;
  }
  // Nhà nhỏ: vẫn đứng ngoài đường, không chui vào sân làm cụt xe và nhà bảo vệ.
  if (san > 0) D = Math.max(D, lp(D, (dich.x - lo[0] + 36) / Math.max(0.3, -huong.x), sg(o3, 31, 37)));
  if (gan > 0) {
    // Mở đầu đứng gần máy ép cọc, rồi máy đào ở góc trước.
    const ep = 1 - sg(o3, -13, -9);
    D += (Math.min(D, lp(58, 47, ep)) - D) * gan;
    dich.lerp(new T.Vector3(nen.min.x + Math.min(lp(14, 4, ep), (nen.max.x - nen.min.x) / 2), lp(2, 5, ep), nen.max.z - Math.min(17, (nen.max.z - nen.min.z) / 2)), gan);
  }
  // Gần xong thì lướt sát tường hông: thấy cửa sổ và dấu lối vào từ trên cao cho chữa cháy.
  const hong = N.thap || hop.max.y > 9 ? Math.max(0, c([30.5, 0], [33.4, 0.93], [34.4, 0.93], [37.4, 0])) : 0;
  if (hong > 0) {
    D += (Math.min(D, 34) - D) * hong;
    dich.lerp(new T.Vector3(nen.min.x + Math.min(15, (nen.max.x - nen.min.x) / 2), hop.max.y * 0.55, nen.min.z), hong);
  }
  return { mat: dich.clone().addScaledVector(huong, D), dich };
}

export function hauKy(r, W, H) {
  r.setPixelRatio(1);
  r.setSize(W, H, false);
  const rt = new T.WebGLRenderTarget(W, H, {
    type: T.HalfFloatType,
    samples: 4,
  });
  rt.depthTexture = new T.DepthTexture(W, H, T.FloatType);
  const ao = new T.WebGLRenderTarget(W >> 1, H >> 1),
    ao2 = new T.WebGLRenderTarget(W >> 1, H >> 1);
  const qs = new T.Scene(),
    qc = new T.OrthographicCamera(-1, 1, 1, -1, 0, 1),
    qm = new T.Mesh(new T.PlaneGeometry(2, 2));
  qs.add(qm);
  const mAO = new T.ShaderMaterial({
    vertexShader: vs,
    depthTest: false,
    uniforms: {
      d: { value: rt.depthTexture },
      iP: { value: new T.Matrix4() },
      P: { value: new T.Matrix4() },
      px: { value: new T.Vector2(1 / W, 1 / H) },
    },
    fragmentShader: `varying vec2 v;uniform sampler2D d;uniform mat4 iP,P;uniform vec2 px;
 vec3 vp(vec2 u){float z=texture2D(d,u).r;vec4 q=iP*vec4(vec3(u,z)*2.-1.,1.);return q.xyz/q.w;}
 void main(){float z=texture2D(d,v).r;if(z>.99999){gl_FragColor=vec4(1.);return;}vec3 p=vp(v);vec3 dx1=vp(v+vec2(px.x,0.))-p,dx2=p-vp(v-vec2(px.x,0.)),dy1=vp(v+vec2(0.,px.y))-p,dy2=p-vp(v-vec2(0.,px.y));vec3 dx=abs(dx1.z)<abs(dx2.z)?dx1:dx2,dy=abs(dy1.z)<abs(dy2.z)?dy1:dy2;vec3 n=normalize(cross(dx,dy));
 float r0=fract(52.9829189*fract(dot(gl_FragCoord.xy,vec2(.06711056,.00583715))))*6.2831;float o=0.;const float R=2.6;float sc=R*P[1][1]*.5/-p.z;
 for(int i=0;i<11;i++){float a=(float(i)+.5)/11.;float g=r0+float(i)*2.39996;vec2 u=v+vec2(cos(g)*px.x/px.y,sin(g))*sc*sqrt(a);vec3 q=vp(u)-p;float l=length(q);o+=max(dot(q,n)/(l+.001)-.06,0.)*smoothstep(R*1.6,0.,l);}
 gl_FragColor=vec4(vec3(clamp(1.-o/11.*2.1,0.,1.)),1.);}`,
  });
  const mMo = new T.ShaderMaterial({
    vertexShader: vs,
    depthTest: false,
    uniforms: {
      a: { value: ao.texture },
      px: { value: new T.Vector2(2 / W, 2 / H) },
    },
    fragmentShader: 'varying vec2 v;uniform sampler2D a;uniform vec2 px;void main(){float s=0.;for(int i=-2;i<2;i++)for(int j=-2;j<2;j++)s+=texture2D(a,v+(vec2(i,j)+.5)*px).r;gl_FragColor=vec4(vec3(s/16.),1.);}',
  });
  const mMau = new T.ShaderMaterial({
    vertexShader: vs,
    depthTest: false,
    uniforms: {
      c: { value: rt.texture },
      a: { value: ao2.texture },
      mo: { value: 1 },
      mua: { value: 0 },
      t: { value: 0 },
      tl: { value: W / H },
      px: { value: new T.Vector2(1 / W, 1 / H) },
    },
    fragmentShader: `varying vec2 v;uniform sampler2D c,a;uniform float mo,mua,t,tl;uniform vec2 px;
 float hs(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
 float giot(vec2 u,float n,float v){u.x+=u.y*.07;u*=vec2(n,n*.09);float c=floor(u.x);u.y+=t*v+hs(vec2(c,n))*17.;vec2 i=vec2(c,floor(u.y)),f=fract(u);float k=hs(i+n);return step(.45,k)*smoothstep(.16,.0,abs(f.x-.2-.6*hs(i.yx+n)))*smoothstep(.0,.55,f.y)*smoothstep(1.,.8,f.y);}
 vec3 aces(vec3 x){x*=.62;return clamp((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0.,1.);}
 void main(){vec3 k=texture2D(c,v).rgb;vec3 lx=min(k,vec3(4.)),lc=(min(texture2D(c,v+vec2(px.x,0.)).rgb,vec3(4.))+min(texture2D(c,v-vec2(px.x,0.)).rgb,vec3(4.))+min(texture2D(c,v+vec2(0.,px.y)).rgb,vec3(4.))+min(texture2D(c,v-vec2(0.,px.y)).rgb,vec3(4.)))*.25;k=max(k*.6,min(k*1.5,k+(lx-lc)*.42));k*=mix(1.,texture2D(a,v).r,.8)*.92;k*=vec3(1.035,1.,.955);k=aces(k*1.35);float l=dot(k,vec3(.3,.59,.11));k=mix(vec3(l),k,1.16);k=pow(k,vec3(1./2.2));k=mix(k,k*k*(3.-2.*k),.22);if(mua>0.){vec2 w=vec2(v.x*tl,v.y);float g=giot(w,58.,5.5)*.30+giot(w+3.1,105.,7.5)*.24;k=mix(k,vec3(.70,.74,.78),(g+.09)*mua);}vec2 q=v-.5;k*=1.-dot(q,q)*.22;gl_FragColor=vec4(k*mo,1.);}`,
  });
  const cam = new T.PerspectiveCamera(FOV, W / H, 0.8, 4000);
  const qua = (m, o) => {
    qm.material = m;
    r.setRenderTarget(o);
    r.render(qs, qc);
  };
  /** Vẽ một khung hình; mo: độ sáng khi mở và kết phim; mua 0..1, t: giây thật để hạt mưa rơi. */
  return (N, may, mo, mua, t) => {
    cam.far = Math.max(2600, 1600 * Math.max(1, N.s.fog.near / 300) + may.mat.distanceTo(may.dich) * 1.2);
    cam.near = Math.max(0.8, may.mat.distanceTo(may.dich) * 0.08); // gần quá thì các mặt sát nhau ở xa chớp nháy
    cam.position.copy(may.mat);
    cam.lookAt(may.dich);
    cam.updateProjectionMatrix();
    cam.updateMatrixWorld();
    r.setRenderTarget(rt);
    r.render(N.s, cam);
    r.shadowMap.autoUpdate = false;
    mAO.uniforms.iP.value.copy(cam.projectionMatrixInverse);
    mAO.uniforms.P.value.copy(cam.projectionMatrix);
    qua(mAO, ao);
    qua(mMo, ao2);
    mMau.uniforms.mo.value = kep(mo);
    mMau.uniforms.mua.value = mua;
    mMau.uniforms.t.value = t;
    qua(mMau, null);
    r.shadowMap.autoUpdate = true;
  };
}
