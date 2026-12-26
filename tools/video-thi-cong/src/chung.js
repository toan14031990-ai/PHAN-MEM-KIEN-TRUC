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
