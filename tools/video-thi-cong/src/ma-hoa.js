// Mã hoá từng khung hình thành MP4 bằng bộ mã hoá có sẵn của Chrome (dùng card màn hình nếu có).
import { Muxer, ArrayBufferTarget } from 'mp4-muxer';

const LOAI = [
  ['avc1.640033', 'avc'],
  ['avc1.640028', 'avc'],
  ['avc1.4d0028', 'avc'],
  ['avc1.42002a', 'avc'],
  ['vp09.00.41.08', 'vp9'],
];

/** nhac: kết quả của taoNhac, null thì phim không tiếng. nhanh: phim chạy nhanh gấp mấy lần bản gốc; càng nhanh hình đổi càng nhiều, cần nhiều dữ liệu hơn để không vỡ ô. */
export async function taoBoMaHoa(W, H, fps, nhanh = 1, nhac = null) {
  if (!('VideoEncoder' in window)) throw new Error('Trình duyệt này không ghi được video. Cập nhật Google Chrome lên bản mới rồi xuất lại.');
  let chon = null;
  for (const [codec, loai] of LOAI) {
    const c = {
      codec,
      width: W,
      height: H,
      framerate: fps,
      bitrate: Math.round(((W * H * fps) / 3.9) * Math.sqrt(Math.min(3, Math.max(1, nhanh)))),
      latencyMode: 'quality',
    };
    if (loai === 'avc') c.avc = { format: 'avc' };
    const k = await VideoEncoder.isConfigSupported(c).catch(() => null);
    if (k?.supported) {
      chon = [c, loai];
      break;
    }
  }
  if (!chon) throw new Error('Máy này không có bộ mã hoá video cho Chrome. Cập nhật Google Chrome lên bản mới rồi xuất lại.');
  const dich = new ArrayBufferTarget();
  const mux = new Muxer({
    target: dich,
    video: { codec: chon[1], width: W, height: H, frameRate: fps },
    ...(nhac && { audio: { codec: nhac.loai, sampleRate: nhac.hz, numberOfChannels: 2 } }),
    fastStart: 'in-memory',
  });
  for (const [c, m] of nhac?.manh ?? []) mux.addAudioChunk(c, m);
  let loi = null;
  const bo = new VideoEncoder({
    output: (c, m) => mux.addVideoChunk(c, m),
    error: (e) => (loi = e),
  });
  bo.configure(chon[0]);
  return {
    async them(nguon, i) {
      if (loi) throw loi;
      const f = new VideoFrame(nguon, {
        timestamp: Math.round((i * 1e6) / fps),
        duration: Math.round(1e6 / fps),
      });
      bo.encode(f, { keyFrame: i % (fps * 2) === 0 });
      f.close();
      // Không để hàng đợi phình, máy yếu sẽ hết bộ nhớ.
      while (bo.encodeQueueSize > 6 && !loi) await new Promise((x) => bo.addEventListener('dequeue', x, { once: true }));
    },
    async xong() {
      await bo.flush();
      if (loi) throw loi;
      mux.finalize();
      return new Blob([dich.buffer], { type: 'video/mp4' });
    },
  };
}
