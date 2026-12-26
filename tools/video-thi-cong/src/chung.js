export const kep = (x, a = 0, b = 1) => Math.min(b, Math.max(a, x));
/** Phần đã đi của o trong khoảng a..b, 0..1. */
export const sg = (o, a, b) => kep((o - a) / (b - a));
export const em = (u) => u * u * (3 - 2 * u);
export const lp = (a, b, u) => a + (b - a) * u;

/** Đường cong trơn qua các mốc [t, giá trị] (Hermite, không gãy ở mốc). */
export function cong(t, K) {
  const n = K.length;
  if (n === 1) return K[0][1];
  let i = 0;
  while (i < n - 2 && t > K[i + 1][0]) i++;
  const g = (j) => K[Math.max(0, Math.min(n - 1, j))];
  const [a, b, c, d] = [g(i - 1), g(i), g(i + 1), g(i + 2)];
  const h = c[0] - b[0],
    u = kep((t - b[0]) / h),
    u2 = u * u,
    u3 = u2 * u;
  const m0 = i === 0 ? (c[1] - b[1]) / h : (c[1] - a[1]) / (c[0] - a[0]);
  const m1 = i === n - 2 ? (c[1] - b[1]) / h : (d[1] - b[1]) / (d[0] - b[0]);
  return (2 * u3 - 3 * u2 + 1) * b[1] + (u3 - 2 * u2 + u) * h * m0 + (-2 * u3 + 3 * u2) * c[1] + (u3 - u2) * h * m1;
}

/** Đường đi qua các điểm [x, z], bo tròn góc; trả về [x, z, góc quay] theo phần đường đã đi. */
export function duong(P) {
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

/** Tới nơi thì chậm dần; rời đi thì nhanh dần. */
export const vao = (o, a, b) => 1 - Math.pow(1 - sg(o, a, b), 1.55);
export const ra = (o, a, b) => Math.pow(sg(o, a, b), 1.55);
export const dat = (o, p) => {
  o.g.position.x = p[0];
  o.g.position.z = p[1];
  o.g.rotation.y = p[2];
};
