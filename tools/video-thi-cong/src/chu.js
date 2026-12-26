// Bảng ngày thi công và việc đang làm ở góc trên bên trái.
import { kep } from './chung.js';

const NEN = 'rgba(12,24,38,.8)',
  XANH = '#4dbe48',
  RANH = 'rgb(62,80,97)',
  PHU = 'rgb(170,190,206)',
  NHAT = 'rgb(200,214,226)';
const phong = (co, dam) => `${dam} ${co}px Inter, "Segoe UI", Roboto, "Noto Sans", Arial, sans-serif`;

const THU = ['Chủ nhật', 'Thứ Hai', 'Thứ Ba', 'Thứ Tư', 'Thứ Năm', 'Thứ Sáu', 'Thứ Bảy'];
/** Ngày thứ n của công trình theo lịch; khởi công là ngày 1. */
function ngayLich(khoiCong, n) {
  const d = new Date(khoiCong + 'T00:00:00Z');
  d.setUTCDate(d.getUTCDate() + n - 1);
  const hai = (v) => String(v).padStart(2, '0');
  return `${THU[d.getUTCDay()]} ${hai(d.getUTCDate())}/${hai(d.getUTCMonth() + 1)}/${d.getUTCFullYear()}`;
}

/** Hình mặt trời, chuyển dần sang đám mây có hạt mưa. */
function veTroi(x, a, b, may) {
  x.save();
  x.translate(a, b);
  const mo = x.globalAlpha;
  x.globalAlpha = mo * (1 - may);
  x.fillStyle = x.strokeStyle = '#ffc83d';
  x.lineWidth = 4;
  x.lineCap = 'round';
  x.beginPath();
  x.arc(0, 0, 13, 0, 7);
  x.fill();
  x.beginPath();
  for (let i = 0; i < 8; i++) {
    const c = Math.cos((i * Math.PI) / 4),
      s = Math.sin((i * Math.PI) / 4);
    x.moveTo(c * 20, s * 20);
    x.lineTo(c * 26, s * 26);
  }
  x.stroke();
  x.globalAlpha = mo * may;
  x.fillStyle = '#d5e0ea';
  for (const [p, q, r] of [
    [-12, 0, 11],
    [3, -8, 15],
    [17, 1, 10],
  ]) {
    // prettier-ignore
    x.beginPath();
    x.arc(p, q, r, 0, 7);
    x.fill();
  }
  x.fillRect(-12, 0, 29, 11);
  x.strokeStyle = '#6fb7f2';
  x.beginPath();
  for (const i of [-10, 2, 14]) {
    x.moveTo(i, 18);
    x.lineTo(i - 4, 27);
  }
  x.stroke();
  x.restore();
}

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
  const so = xong ? L.tongNgay : Math.floor(n),
    troi = L.troi(o);
  const phai = (s, b, m) => {
    x.font = phong(19, 500);
    chu(s, 456 - x.measureText(s).width, b, 19, 500, m);
  };
  hop(48, 44, 480, 236, 14, NEN);
  chu('CÒN LẠI (DỰ KIẾN)', 72, 79, 19, 600, PHU);
  const w = chu(String(L.tongNgay - so), 72, 148, 62, 700, '#fff');
  chu('ngày', 84 + w, 148, 25, 600, NHAT);
  veTroi(x, 424, 90, troi.may);
  phai(troi.mua > 0.4 ? 'Mưa' : troi.may > 0.5 ? 'Nhiều mây' : 'Nắng', 150, NHAT);
  chu(ngayLich(L.khoiCong, so), 72, 192, 22, 600, '#fff');
  phai(`Ngày ${so}/${L.tongNgay}`, 192, NHAT);
  thanh(212, 8, n / L.tongNgay);

  const dang = L.viec.filter((v) => v.o[0] <= o && o < v.o[1]).slice(-3);
  hop(48, 248, 480, 314 + Math.max(1, dang.length) * 62, 14, NEN);
  chu(dang.length ? 'ĐANG THI CÔNG' : xong ? 'HOÀN THÀNH' : 'CHUẨN BỊ', 72, 285, 19, 600, PHU);
  if (!dang.length) chu(xong ? 'Bàn giao công trình' : 'Tập kết máy, vật tư', 72, 332, 30, 700, '#fff');
  dang.forEach((v, i) => {
    const y = 298 + i * 62,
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

/** Dòng ghi nguồn mẫu xe ở mấy giây cuối: giấy phép CC BY 4.0 buộc phải ghi. */
export function veNguon(x, W, H, mo) {
  if (mo <= 0) return;
  x.save();
  x.globalAlpha = 0.75 * kep(mo);
  x.font = phong(Math.round(H / 64), 500);
  x.textAlign = 'right';
  x.shadowColor = 'rgba(0,0,0,.7)';
  x.shadowBlur = H / 180;
  x.fillStyle = '#fff';
  x.fillText('Mẫu xe: asam-openx-assets, Persival GmbH, CC BY 4.0', W - H / 45, H - H / 45);
  x.restore();
}
