import * as T from 'three';
import { dungNha } from './nha.js';
import { datMay, hauKy } from './hinh.js';
import { veChu, veNguon } from './chu.js';
import { taoBoMaHoa } from './ma-hoa.js';
import { taoNhac } from './nhac.js';
import { sg } from './chung.js';

const FPS = 30;
const $ = (id) => document.getElementById(id);
const bao = (chu, phu = '') => {
  $('chu').textContent = chu;
  $('phu').textContent = phu;
};
const gui = (viec, than = '') => fetch(viec, { method: 'POST', body: than });
/** Nhường cho trang vẽ lại; không dùng setTimeout, requestAnimationFrame vì Chrome hãm hai hàm này khi trang nằm sau cửa sổ khác. */
const nhuong = () =>
  new Promise((x) => {
    const c = new MessageChannel();
    c.port1.onmessage = () => {
      c.port1.close();
      x();
    };
    c.port2.postMessage(0);
  });

async function chuanBi(C) {
  const r = new T.WebGLRenderer({
    antialias: false,
    preserveDrawingBuffer: true,
    powerPreference: 'high-performance',
  });
  r.shadowMap.enabled = true;
  r.shadowMap.type = T.PCFShadowMap;
  r.toneMapping = T.NoToneMapping;
  r.outputColorSpace = T.SRGBColorSpace;
  const { rong: W, cao: H, coChu, giay } = C;
  const N = await dungNha(r, C);
  const ve3D = hauKy(r, W, H);
  const cv = $('hinh');
  cv.width = W;
  cv.height = H;
  const x = cv.getContext('2d', { alpha: false });
  const nhanh = N.L.dai / giay; // phim dài ngắn theo yêu cầu, cảnh giữ nguyên
  return {
    N,
    cv,
    soKhung: Math.round(giay * FPS),
    ve(i) {
      const t = i / FPS,
        o = N.L.gio(t * nhanh);
      N.dat(o, t * nhanh);
      ve3D(N, datMay(N, o, W / H), Math.min(1, (t + 1 / FPS) / 0.6, (giay - t) / 0.9), N.L.troi(o).mua, t);
      if (r.getContext().isContextLost()) throw new Error('Card màn hình ngừng giữa chừng. Đóng bớt chương trình rồi xuất lại.');
      x.drawImage(r.domElement, 0, 0);
      if (N.coMauXe) veNguon(x, W, H, Math.min((t - giay + 3.4) / 0.5, 1));
      if (coChu) veChu(x, H, N.L, o, Math.min(t / 0.8, 1 - sg(o, 38.5 + N.L.d, 39.6 + N.L.d)));
    },
  };
}

const phut = (s) => (s < 60 ? `${Math.max(1, Math.round(s))} giây` : `${Math.round(s / 60)} phút`);

async function chay() {
  bao('Đang dựng cảnh…');
  const C = await (await fetch('canh.json')).json();
  document.title = `Video thi công - ${C.ten}`;
  $('ten').textContent = C.ten;
  const thu = new URLSearchParams(location.search).has('dung');
  let nhac = null;
  if (C.coNhac && !thu) {
    bao('Đang đọc nhạc nền…');
    const k = await fetch('nhac');
    if (!k.ok) throw new Error('Không mở được tệp nhạc. Chọn lại tệp rồi xuất lại.');
    nhac = await taoNhac(await k.arrayBuffer(), C.giay);
    bao('Đang dựng cảnh…');
  }
  const P = await chuanBi(C);
  window.phim = P; // để kiểm thử xem từng khung hình
  if (thu) return bao('Đã dựng xong cảnh.');
  const bo = await taoBoMaHoa(C.rong, C.cao, FPS, P.N.L.dai / C.giay, nhac);
  const dau = performance.now();
  let cu = -1;
  for (let i = 0; i < P.soKhung; i++) {
    P.ve(i);
    await bo.them(P.cv, i);
    await nhuong();
    const p = Math.floor(((i + 1) * 100) / P.soKhung);
    if (p !== cu) {
      cu = p;
      $('thanh').style.width = p + '%';
      const con = ((performance.now() - dau) / 1000 / (i + 1)) * (P.soKhung - i - 1);
      bao(`Đang quay ${p}%`, i > 45 ? `Còn khoảng ${phut(con)}` : '');
      gui('tien-do?' + p).catch(() => {});
    }
  }
  bao('Đang ghi tệp…');
  luu(await bo.xong(), C.ten);
}

async function luu(phim, ten) {
  const url = URL.createObjectURL(phim);
  $('xem').src = url;
  document.body.classList.add('xong');
  const tai = $('tai');
  tai.href = url;
  tai.download = `${ten || 'nha_xuong'} - thi cong.mp4`;
  const thu = async () => {
    try {
      const k = await gui('video', phim);
      if (k.ok) {
        $('lai').hidden = true;
        return bao('Đã lưu video', await k.text());
      }
      bao('Chưa lưu được video', (await k.text()) || 'Đóng tệp video cũ nếu đang mở, rồi bấm Lưu lại.');
    } catch {
      bao('Phần mềm đã đóng nên chưa lưu được video', 'Bấm Tải về để lưu vào thư mục Tải xuống.');
    }
    $('lai').hidden = false;
  };
  $('lai').onclick = thu;
  await thu();
}

chay().catch((e) => {
  console.error(e);
  const s = e?.message || String(e);
  bao('Không quay được video', s);
  document.body.classList.add('loi');
  gui('loi', s).catch(() => {});
});
