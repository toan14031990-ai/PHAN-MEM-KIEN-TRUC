// Nhạc nền: đọc tệp người dùng chọn, nối lặp cho đủ độ dài phim, chỉnh âm lượng đều, nhỏ dần ở cuối; mã hoá bằng bộ mã hoá có sẵn của Chrome.
const HZ = 48000;
const LOAI = [
  ['mp4a.40.2', 'aac', 192000],
  ['opus', 'opus', 160000],
];

async function chonLoai() {
  if ('AudioEncoder' in window)
    for (const [codec, loai, bitrate] of LOAI) {
      const c = { codec, sampleRate: HZ, numberOfChannels: 2, bitrate };
      if ((await AudioEncoder.isConfigSupported(c).catch(() => null))?.supported) return [c, loai];
    }
  throw new Error('Trình duyệt này không ghi được tiếng. Cập nhật Google Chrome, hoặc xuất lại với ô nhạc nền để trống.');
}

/** Âm lượng trung bình của bài đưa về mức nhạc nền, không để đỉnh vỡ tiếng. */
function mucTo(goc) {
  let tong = 0,
    dinh = 0,
    n = 0;
  for (let k = 0; k < goc.numberOfChannels; k++) {
    const d = goc.getChannelData(k);
    for (let i = 0; i < d.length; i += 3, n++) {
      tong += d[i] * d[i];
      dinh = Math.max(dinh, Math.abs(d[i]));
    }
  }
  const tb = Math.sqrt(tong / Math.max(1, n));
  if (dinh < 1e-4) throw new Error('Tệp nhạc không có tiếng. Chọn tệp khác rồi xuất lại.');
  return Math.min(0.12 / tb, 0.89 / dinh);
}

/** Tiếng của cả phim dài giay giây, hai kênh. Bài ngắn hơn phim thì phát lại, chỗ nối hoà vào nhau. */
async function dungTieng(tep, giay) {
  let goc;
  try {
    goc = await new OfflineAudioContext(2, 1, HZ).decodeAudioData(tep);
  } catch {
    throw new Error('Không đọc được tệp nhạc. Chọn tệp MP3, M4A hoặc WAV khác rồi xuất lại.');
  }
  const x = new OfflineAudioContext(2, Math.round(giay * HZ), HZ),
    chung = x.createGain(),
    to = mucTo(goc),
    noi = Math.min(1.2, goc.duration / 5),
    buoc = goc.duration - noi;
  chung.connect(x.destination);
  chung.gain.setValueAtTime(0, 0);
  chung.gain.linearRampToValueAtTime(to, 0.4);
  chung.gain.setValueAtTime(to, giay - 2.6);
  chung.gain.linearRampToValueAtTime(0, giay - 0.05);
  for (let t = 0, i = 0; t < giay && i < 2000; t += buoc, i++) {
    const s = x.createBufferSource(),
      g = x.createGain();
    s.buffer = goc;
    s.connect(g).connect(chung);
    if (i) {
      g.gain.setValueAtTime(0, t);
      g.gain.linearRampToValueAtTime(1, t + noi);
    }
    if (t + goc.duration < giay) {
      g.gain.setValueAtTime(1, t + buoc);
      g.gain.linearRampToValueAtTime(0, t + goc.duration);
    }
    s.start(t);
  }
  return x.startRendering();
}

/** Đọc và mã hoá nhạc xong trước khi quay, để tệp hỏng thì báo ngay. Trả về { loai, manh } cho taoBoMaHoa. */
export async function taoNhac(tep, giay) {
  const [cauHinh, loai] = await chonLoai(),
    tieng = await dungTieng(tep, giay),
    manh = [];
  let loi = null;
  const bo = new AudioEncoder({ output: (c, m) => manh.push([c, m]), error: (e) => (loi = e) });
  bo.configure(cauHinh);
  const L = tieng.getChannelData(0),
    R = tieng.getChannelData(1);
  for (let i = 0; i < L.length && !loi; i += 4800) {
    const n = Math.min(4800, L.length - i),
      d = new Float32Array(2 * n);
    d.set(L.subarray(i, i + n));
    d.set(R.subarray(i, i + n), n);
    const a = new AudioData({ format: 'f32-planar', sampleRate: HZ, numberOfFrames: n, numberOfChannels: 2, timestamp: Math.round((i * 1e6) / HZ), data: d });
    bo.encode(a);
    a.close();
  }
  await bo.flush();
  if (loi) throw loi;
  return { loai, hz: HZ, manh };
}
