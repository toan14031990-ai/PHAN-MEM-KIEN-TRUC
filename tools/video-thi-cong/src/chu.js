// Bảng ngày thi công và việc đang làm ở góc trên bên trái.
import { kep } from './chung.js';

const NEN = 'rgba(12,24,38,.8)',
  XANH = '#4dbe48',
  RANH = 'rgb(62,80,97)',
  PHU = 'rgb(170,190,206)',
  NHAT = 'rgb(200,214,226)';
const phong = (co, dam) => `${dam} ${co}px Inter, "Segoe UI", Roboto, "Noto Sans", Arial, sans-serif`;

/** x: ngữ cảnh 2D cỡ W × H; vẽ theo khung 1080 dòng rồi phóng theo cỡ thật. */
export function veChu(x, H, L, o, mo) {
  if (mo <= 0) return;
  const hop = (a, b, c, d, r, m) => {
    x.fillStyle = m;
    x.beginPath();
    x.roundRect(a, b, c - a, d - b, r);
    x.fill();
  };
  const chu = (s, a, b, co, dam, m, rong) => {
    x.font = phong(co, dam);
    x.fillStyle = m;
    // Tên việc dài thì ép chữ cho vừa, không đè lên số phần trăm.
    if (rong) x.fillText(s, a, b, rong);
    else x.fillText(s, a, b);
    return x.measureText(s).width;
  };
  const thanh = (y, cao, p) => {
    hop(72, y, 456, y + cao, cao / 2, RANH);
    hop(72, y, 72 + Math.max(cao, 384 * p), y + cao, cao / 2, XANH);
  };
  x.save();
  x.scale(H / 1080, H / 1080);
  x.globalAlpha = kep(mo);
  x.textBaseline = 'alphabetic';
  const n = L.ngay(o),
    xong = n >= L.tongNgay - 0.01;
  hop(48, 44, 480, 196, 14, NEN);
  chu('NGÀY THI CÔNG (DỰ KIẾN)', 72, 79, 19, 600, PHU);
  const w = chu(String(Math.floor(n)), 72, 148, 62, 700, '#fff');
  chu(`/ ${L.tongNgay} ngày`, 84 + w, 148, 25, 600, NHAT);
  thanh(170, 8, n / L.tongNgay);

  const dang = L.viec.filter((v) => v.o[0] <= o && o < v.o[1]).slice(-3);
  hop(48, 208, 480, 274 + Math.max(1, dang.length) * 62, 14, NEN);
  chu(dang.length ? 'ĐANG THI CÔNG' : xong ? 'HOÀN THÀNH' : 'CHUẨN BỊ', 72, 245, 19, 600, PHU);
  if (!dang.length) chu(xong ? 'Bàn giao công trình' : 'Tập kết máy, vật tư', 72, 292, 30, 700, '#fff');
  dang.forEach((v, i) => {
    const y = 258 + i * 62,
      p = kep((o - v.o[0]) / (v.o[1] - v.o[0])),
      s = `${Math.floor(p * 100)}%`;
    x.font = phong(21, 500);
    const rong = x.measureText(s).width;
    chu(s, 456 - rong, y + 24, 21, 500, NHAT);
    chu(v.ten, 72, y + 24, 25, 600, '#fff', 384 - rong - 14);
    thanh(y + 38, 7, p);
  });
  x.restore();
}
