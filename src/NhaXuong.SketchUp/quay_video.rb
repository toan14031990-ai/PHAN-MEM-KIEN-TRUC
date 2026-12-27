module NhaXuongDung
  # Quay video: máy quay đi một vòng quanh nhà; tuỳ chọn hiện dần từng nhóm từ móng tới mái trong 60 % đầu của vòng.
  # Chạy theo đồng hồ nên máy chậm thì ít khung hình hơn chứ không dài thêm.
  module QuayVideo
    PHAN_DUNG_DAN = 0.6
    SO_CANH = 36
    DAU_TEN_CANH = 'Video '

    # Vị trí máy quay ở phần k (0..1) của vòng. Đường quay tính cho khung 16:9; khung hẹp hơn thì lùi thêm lui lần để nhà không bị cắt hai bên.
    def self.may(k, lui = 1.0)
      mo, *mau = NhaXuongDuLieu::QUAY
      v = k * (mau.length - 1)
      i = [v.floor, mau.length - 2].min
      v -= i
      x, y, z, a, b, c = mau[i].zip(mau[i + 1]).map { |p, q| p + (q - p) * v }
      d = NhaXuongDung.diem([a + (x - a) * lui, b + (y - b) * lui, c + (z - c) * lui, a, b, c])
      cam = Sketchup::Camera.new(d[0], d[1], Geom::Vector3d.new(0, 0, 1))
      cam.perspective = true
      cam.fov = mo
      cam
    end

    def self.lui(view)
      [16.0 / 9 * view.vpheight / view.vpwidth, 1.0].max
    end

    # Số bước dựng đã hiện ở phần k của vòng.
    def self.so_buoc(k)
      n = NhaXuongDuLieu::BUOC_DUNG.length
      [n, (k / PHAN_DUNG_DAN * n + 1e-9).floor + 1].min
    end

    # Bật các tag của n bước đầu, tắt các tag của bước sau và các tag mà n bước đầu đã che khuất.
    def self.hien_buoc(model, n)
      hien = []
      NhaXuongDuLieu::BUOC_DUNG.first(n).each { |_, them, bot| hien = (hien | them) - bot }
      NhaXuongDuLieu::BUOC_DUNG.flat_map { |b| b[1] | b[2] }.uniq.each { |t| dat_tag(model, t, hien.include?(t)) }
    end

    def self.dat_tag(model, ten, hien)
      t = model.layers[ten]
      t.visible = hien if t && t.visible? != hien
    end

    # Mọi tag đang bật tắt ra sao, để trả lại sau khi quay.
    def self.trang_thai(model)
      model.layers.map { |t| [t, t.visible?] }
    end

    def self.tra_tag(tt)
      tt.each { |t, v| t.visible = v if t.valid? && t.visible? != v }
    end

    def self.mot_lenh(model, ten)
      model.start_operation(ten, true)
      yield
      model.commit_operation
    end

    # Vừa là hoạt cảnh vừa là công cụ: Esc hoặc bấm công cụ khác thì dừng.
    class HoatCanh
      def initialize(model, giay, dung_dan)
        @model = model
        @giay = giay.to_f
        @dung_dan = dung_dan
        @buoc = 0
        @tag = QuayVideo.trang_thai(model)
        c = model.active_view.camera
        @cam = [c.eye, c.target, c.up, c.perspective?, c.perspective? ? c.fov : c.height]
        # Cả vòng nhìn từ ngoài: tắt phần chìm dưới nền và hình cắt.
        QuayVideo.mot_lenh(model, 'Quay video') { QuayVideo.hien_buoc(model, NhaXuongDuLieu::BUOC_DUNG.length) } unless dung_dan
      end

      def nextFrame(view)
        return false if @xong
        @t0 ||= Time.now
        k = [(Time.now - @t0) / @giay, 1.0].min
        if @dung_dan && (n = QuayVideo.so_buoc(k)) != @buoc
          QuayVideo.mot_lenh(@model, 'Quay video') { QuayVideo.hien_buoc(@model, n) }
          @buoc = n
        end
        view.camera = QuayVideo.may(k, QuayVideo.lui(view))
        view.show_frame
        return true if k < 1
        # Không đổi view.animation ngay trong nextFrame: để SketchUp kết thúc khung này đã.
        UI.start_timer(0, false) { QuayVideo.dung(self) }
        false
      end

      def stop
        tra_lai
        UI.start_timer(0, false) { QuayVideo.dung(self) }
      end

      def onCancel(_ly_do, _view)
        UI.start_timer(0, false) { QuayVideo.dung(self) }
      end

      def deactivate(_view)
        UI.start_timer(0, false) { QuayVideo.dung(self) }
      end

      def tra_lai
        return if @xong
        @xong = true
        QuayVideo.mot_lenh(@model, 'Quay video xong') { QuayVideo.tra_tag(@tag) }
        mat, dich, len, phoi, co = @cam
        c = Sketchup::Camera.new(mat, dich, len)
        c.perspective = phoi
        phoi ? c.fov = co : c.height = co
        @model.active_view.camera = c
      end
    end

    def self.chay(giay, dung_dan)
      dung
      model = Sketchup.active_model
      return UI.messagebox('Mô hình đang mở không phải mô hình vừa dựng.') unless dung_mo_hinh?(model)
      @hoat_canh = HoatCanh.new(model, giay, dung_dan)
      model.select_tool(@hoat_canh)
      model.active_view.animation = @hoat_canh
    end

    # Lệnh dừng hẹn giờ của lần quay trước không được dừng lần quay mới, nên chỉ dừng đúng hoạt cảnh h.
    def self.dung(h = @hoat_canh)
      return if h.nil? || !h.equal?(@hoat_canh)
      @hoat_canh = nil
      model = Sketchup.active_model
      model.active_view.animation = nil
      h.tra_lai
      model.select_tool(nil)
    end

    def self.dung_mo_hinh?(model)
      model && NhaXuongDuLieu::BUOC_DUNG.any? { |b| b[1].any? { |t| model.layers[t] } }
    end

    # Thêm cảnh để SketchUp tự ghi MP4 (File > Export > Animation). Chỉ các cảnh này vào video; cảnh có sẵn vẫn giữ.
    def self.them_canh(dung_dan)
      dung
      model = Sketchup.active_model
      return UI.messagebox('Mô hình đang mở không phải mô hình vừa dựng.') unless dung_mo_hinh?(model)
      xoa_canh
      giay = (dung_dan ? 60.0 : 20.0) / SO_CANH
      tt = trang_thai(model)
      cu = model.active_view.camera
      mot_lenh(model, 'Thêm cảnh quay video') do
        model.pages.each { |p| p.include_in_animation = false }
        (0..SO_CANH).each do |i|
          k = i.to_f / SO_CANH
          hien_buoc(model, dung_dan ? so_buoc(k) : NhaXuongDuLieu::BUOC_DUNG.length)
          model.active_view.camera = may(k)
          p = model.pages.add(format('%s%02d', DAU_TEN_CANH, i))
          p.transition_time = giay
          p.delay_time = 0
        end
        tra_tag(tt)
        model.active_view.camera = cu
      end
      UI.messagebox("Đã thêm #{SO_CANH + 1} cảnh \"#{DAU_TEN_CANH}00\" tới \"#{DAU_TEN_CANH}#{SO_CANH}\". Chọn File > Export > Animation để ghi tệp MP4. Xong thì chọn \"Xoá cảnh quay video\".")
    end

    def self.xoa_canh
      model = Sketchup.active_model
      cu = model.pages.select { |p| p.name =~ /\A#{DAU_TEN_CANH}\d\d\z/ }
      return if cu.empty?
      mot_lenh(model, 'Xoá cảnh quay video') do
        cu.each { |p| model.pages.erase(p) }
        model.pages.each { |p| p.include_in_animation = true }
      end
    end

    def self.them_thuc_don
      return if @co_thuc_don || NhaXuongDuLieu::QUAY.empty?
      @co_thuc_don = true
      m = UI.menu('Plugins').add_submenu('NT quay video')
      m.add_item('Xoay một vòng (20 giây)') { chay(20, false) }
      m.add_item('Xoay chậm một vòng (40 giây)') { chay(40, false) }
      m.add_item('Vừa xoay vừa dựng dần từ móng tới mái (60 giây)') { chay(60, true) }
      m.add_item('Dừng (Esc)') { dung }
      m.add_separator
      m.add_item('Thêm cảnh xoay một vòng để xuất MP4') { them_canh(false) }
      m.add_item('Thêm cảnh dựng dần để xuất MP4') { them_canh(true) }
      m.add_item('Xoá cảnh quay video') { xoa_canh }
    end
  end
end

