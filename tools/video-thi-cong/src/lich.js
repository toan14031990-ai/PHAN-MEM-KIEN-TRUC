// Kịch bản: mỗi bước thi công chiếm một khoảng "giờ phim" o. Các khoảng dựng theo loại khung và số tầng; ngày hiện trên hình lấy từ tiến độ của phần mềm.
import { cong, em, kep, sg } from './chung.js';

const CK = 4.3; // giờ phim cho một tầng khung bê tông

/**
 * @param {{btct:boolean, soTang:number, coc:?object, keoThep:boolean, vanPhong:boolean, tienDo:object}} x
 *   soTang: số tầng xưởng; keoThep: khung bê tông nhưng kèo thép; vanPhong: có sàn văn phòng trong xưởng một tầng;
 *   coc: { ten: tên việc ép cọc hiện trên hình, tron: cọc tròn }, null là không dùng cọc.
 */
export function lapLich(x) {
  const n = x.soTang;
  // Bước sau khi dựng xong khung lùi hay sớm bao nhiêu so với nhà 3 tầng.
  const cotCuoi = 5.5 + CK * (n - 1);
  const d = x.btct ? cotCuoi - 14.1 : n > 1 ? 2.2 * (n - 3) : -2.6;
  const dau = x.coc ? -21 : -5.75,
    cuoi = 42 + d;

  // Khung bê tông: từng tầng cột, rồi cây chống, cốt thép, đổ bê tông sàn tầng trên.
  const cot = [],
    san = [];
  if (x.btct)
    for (let i = 0; i < n; i++) {
      const c = 5.5 + CK * i;
      cot.push({ thep: c, van: c + 0.45, do_: c + 0.85, thao: c + 1.55 });
      if (i < n - 1)
        san.push({
          lap: [c + 1.6, c + 3],
          thep: [c + 2.6, c + 3.8],
          do_: [c + 3.6, c + 4.9],
          thao: [Math.min(c + 9.2, cotCuoi + 3.6), Math.min(c + 10.4, cotCuoi + 4.5)],
        });
      else if (!x.keoThep)
        san.push({
          mai: true,
          lap: [c + 1.1, c + 2.4],
          thep: null,
          do_: [c + 2.1, c + 3.4],
          thao: [c + 4.3, c + 5.2],
        });
    }

  // Cọc: lúc ép, lúc đập đầu cọc theo sau máy đào.
  const coc = { ep: [-19.4, -6.9], dap: [-4.6, 0.55] };

  const D = (a, b) => [a + d, b + d];
  const S = (a, b, ...c) => [a + d, b + d, ...c];
  // [từ, tới, kiểu hiện, tham số]: 0 bay vào theo véc tơ, 1 mọc từ chân lên, 2 lan ra từ nhà, 3 chạy từ cuối nhà ra mặt tiền, 4 cột bê tông dâng theo tầng.
  const hien = {
    Cọc: 0,
    Móng: [0.6, 4.6, 1, 0],
    'Chân cột, bu lông neo': [3.6, 6.4, 0, 0.6],
    Cột: x.btct ? [6.5, 16, 4, 0] : [5.8, 9, 0, 6],
    'Cột phụ': x.btct ? [cotCuoi + 0.6, cotCuoi + 2.4, 1, 0] : [6.2, 9.2, 0, 5],
    'Dầm cầu trục': S(9.5, 12.5, 0, 5),
    'Kèo, dầm mái': x.btct ? (x.keoThep ? [cotCuoi + 1.8, cotCuoi + 3.4, 0, 6] : [cotCuoi + 2.1, cotCuoi + 3.4, 3, 0]) : S(10, 13.6, 0, 7),
    Giằng: x.btct ? S(17.4, 18.6, 0, 3) : S(11.8, 14.6, 0, 2),
    'Xà gồ': x.btct ? S(17.8, 19.4, 0, 4) : S(12.4, 16.6, 0, 4),
    'Kết cấu khác': x.btct ? S(17.6, 19, 0, 3) : S(12, 14, 0, 3),
    Nền: x.btct ? S(16.4, 18.6, 3, 0) : S(14.8, 17.4, 3, 0),
    'Dốc xe': S(16, 18.4, 1, 0),
    'Cầu thang': x.btct ? S(16.4, 18.4, 1, 0) : S(15.6, 17.8, 1, 0),
    'Tường bao': x.btct ? S(18.6, 20.4, 1, 0) : S(17, 19.4, 1, 0),
    'Tường ngăn': S(17, 20, 1, 0),
    'Vách WC': S(17.6, 20, 1, 0),
    'Panel tường': S(19.4, 24, 1, 0),
    'Tôn tường': S(19.4, 24, 1, 0),
    Cửa: S(22, 25.8, 0, 'ngoai'),
    'Ốp mặt ngoài': S(23, 27.6, 0, 'ngoai'),
    'Mái hiên': S(26.4, 28.4, 0, 'ngoai'),
    'Tôn mái': x.btct ? S(19, 21.8, 0, 6) : S(17, 20.6, 0, 6),
    'Cửa trời': S(19.6, 21, 0, 3),
    'Nóc gió': x.btct ? S(20.4, 22, 0, 4) : S(19.2, 21.4, 0, 4),
    'Thoát nước mái': S(24, 26, 0, 2),
    'Thang lên mái': S(27.6, 29, 0, 'ngoai'),
    Sân: S(27.6, 30.2, 2, 9),
    'Ram dốc, tam cấp': S(28.4, 29.8, 0, -0.4),
    'Cảnh quan': S(28.4, 31.6, 2, 140),
    'Hàng rào, nhà bảo vệ': S(28.6, 32, 1, 0, 'ra'),
    xe: S(30.6, 32.4, 0, 2),
    '*': S(27, 29, 0, 3),
  };
  /** Dầm sàn và sàn: tầng = 2 là mặt sàn tầng 2; 0 là sàn văn phòng trong xưởng một tầng. */
  const hienSan = (loai, tang) => {
    if (tang === 0 && x.btct) return loai === 'Sàn' ? [cotCuoi + 2.6, cotCuoi + 4.2, 3, 0] : [cotCuoi + 1.8, cotCuoi + 3.2, 3, 0];
    if (tang === 0) return loai === 'Sàn' ? S(13, 15.4, 3, 0) : S(10.6, 13.2, 0, 4);
    if (x.btct) return [...san[tang - 2].do_, 3, 0];
    return loai === 'Sàn' ? S(13.6, 16.6, 3, 0) : [7.6, 12.4 + d, 0, 5, 'cao'];
  };

  // Mưa rơi vào lúc đào đất, buộc cốt thép sàn, làm tường: tránh lúc đổ bê tông và lợp mái. Đoạn cuối luôn nắng.
  const dotMua = x.coMua === false ? [] : [[-4.2, -2.2], ...san.filter((v) => v.thep).map((v) => [v.thep[0] - 0.4, v.thep[1] - 0.2]), D(22.4, 24.8)];
  if (dotMua.length > 1 && !(x.btct && n > 1)) dotMua.splice(1, 0, x.btct ? D(17.4, 18.8) : D(11.4, 13.6));
  /** Thời tiết: mây kéo tới trước mưa, đất còn ướt một lúc sau khi tạnh. Mỗi giá trị 0..1. */
  const troi = (o) => {
    const k = { mua: 0, may: 0, uot: 0 };
    for (const [a, b] of dotMua) {
      k.mua = Math.max(k.mua, em(sg(o, a, a + 0.35)) * (1 - em(sg(o, b - 0.35, b))));
      k.may = Math.max(k.may, em(sg(o, a - 0.7, a + 0.1)) * (1 - em(sg(o, b - 0.2, b + 0.7))));
      k.uot = Math.max(k.uot, em(sg(o, a + 0.1, a + 0.8)) * (1 - em(sg(o, b + 0.2, b + 2.2))));
    }
    return k;
  };

  const viec = ganNgay(x, { d, dau, coc, cot, san, D, cotCuoi });
  const tongNgay = x.tienDo.tongNgay;
  const moc = [[dau, 1]];
  for (const v of [...viec].sort((p, q) => p.o[0] - q.o[0])) {
    const m = moc[moc.length - 1];
    if (v.o[0] > m[0] + 0.3 && v.a > m[1]) moc.push([v.o[0], v.a]);
  }
  moc.push([36 + d, tongNgay]);
  const ngay = (o) => {
    for (let i = 1; i < moc.length; i++) {
      const [a, p] = moc[i - 1],
        [b, q] = moc[i];
      if (o <= b) return p + (q - p) * kep((o - a) / (b - a));
    }
    return tongNgay;
  };

  // Giờ phim theo giây thật: chậm ở đoạn móng và đoạn cuối, nhanh ở giữa.
  const giay = [[0, dau]];
  const them = (dt, o) => giay.push([giay[giay.length - 1][0] + dt, o]);
  if (x.coc) them(16, -5.5);
  them(x.coc ? 7 : 6.4, 0);
  them(6, 5);
  them((11.6 + d) * 1.165, 16.6 + d);
  them(5, 21 + d);
  them(10.5, 30 + d);
  them(13.5, cuoi);
  const dai = giay[giay.length - 1][0];
  return {
    troi,
    khoiCong: x.tienDo.khoiCong,
    d,
    dau,
    coc,
    cuoi,
    cotCuoi,
    cot,
    san,
    hien,
    hienSan,
    viec,
    tongNgay,
    ngay,
    dai,
    gio: (t) => cong(t, giay),
  };
}

/** Các việc hiện trên hình, mỗi việc gom một nhóm công việc của tiến độ. Tiến độ không có nhóm nào thì bỏ việc đó. */
function ganNgay(x, { d, dau, coc, cot, san, D, cotCuoi }) {
  const ds = [];
  const co = x.tienDo.viec;
  const them = (ten, o, ma, tang) => {
    const v = co.filter((c) => ma.includes(c.ma) && (tang === undefined || c.tang === 0 || c.tang === tang));
    if (v.length)
      ds.push({
        ten,
        o,
        a: Math.min(...v.map((c) => c.a)),
        b: Math.max(...v.map((c) => c.b)),
      });
  };
  if (x.coc) {
    them('Định vị tim, chở cọc tới', [dau + 0.1, coc.ep[0] + 0.6], ['CB_DV']);
    them(x.coc.ten, [coc.ep[0], -5.6], ['COC_EP', 'COC_LT']);
  }
  them('Đào đất móng', [-5.7, -0.2], ['DAO']);
  if (x.coc) them(x.coc.tron ? 'Cắt đầu cọc, đặt lồng thép' : 'Đập đầu cọc', [coc.dap[0] - 0.3, coc.dap[1]], ['DAUCOC', 'LONGCOC']);
  them('Bê tông móng, giằng móng', [0.4, 4.7], ['LOT', 'MONG', 'GIANG']);
  them('Lấp đất móng', [4.7, 6], ['LAP']);
  if (x.btct) {
    cot.forEach((c, i) => them(cot.length > 1 ? `Cột bê tông tầng ${i + 1}` : 'Cột bê tông', [c.thep, c.thao + 0.95], ['COT_CT', 'COT_BT'], i + 1));
    san.forEach((s, i) => {
      if (s.mai) {
        them('Cốp pha dầm mái', s.lap, ['DS_VK'], i + 2);
        them(cot.length > 1 ? 'Đổ bê tông dầm mái' : 'Dầm mái bê tông', s.do_, cot.length > 1 ? ['SAN', 'DAM_BT'] : ['DAM_BT'], i + 2);
      } else {
        them(`Cốp pha sàn tầng ${i + 2}`, s.lap, ['DS_VK'], i + 2);
        them(`Cốt thép sàn tầng ${i + 2}`, s.thep, ['DS_CT'], i + 2);
        them(`Đổ bê tông sàn tầng ${i + 2}`, s.do_, ['SAN'], i + 2);
      }
    });
    if (x.keoThep) them('Lắp kèo thép', [cotCuoi + 1.8, cotCuoi + 3.4], ['LD_KEO']);
    them('Lắp giằng, xà gồ mái', D(17.4, 19.4), ['LD_GIANG', 'LD_XG']);
    them('Lợp mái, nóc gió', D(19, 22), ['MAI']);
  } else {
    them('Lắp cột thép', [6, 9], ['LD_COT']);
    if (x.soTang > 1) them('Lắp dầm sàn thép', [8, 12.4 + d], ['LD_DAM']);
    them('Lắp kèo, xà gồ', D(10.4, 16.6), ['LD_KEO', 'LD_GIANG', 'LD_XG']);
    if (x.soTang > 1) them('Sàn các tầng, cầu thang', D(13.6, 17.4), ['SAN', 'THANG']);
    else if (x.vanPhong) them('Khung, sàn văn phòng', D(10.6, 15.4), ['COT_BT', 'DAM_BT', 'SAN', 'THANG']);
    them('Lợp mái, nóc gió', D(17, 21.4), ['MAI']);
    them('Lắp dàn giáo ngoài', D(17.8, 20.4), ['GIAO_LAP']);
  }
  them('Lắp tường bao che', D(19.6, 24), ['VACH']);
  if (co.some((c) => c.ma === 'MATTIEN')) them('Vách kính, mặt tiền', D(x.btct ? 23 : 22.4, 27.6), ['MATTIEN']);
  else them('Lắp cửa', D(22.4, 27), ['CUA']);
  them('Tháo dàn giáo', D(25.2, 28.8), ['GIAO_THAO']);
  them('Sân đường, hàng rào', D(27.8, 32), ['NGOAI']);
  them('Hoàn thiện, nghiệm thu', D(32, 36), ['VESINH', 'CHAYTHU', 'BANGIAO']);
  return ds;
}
