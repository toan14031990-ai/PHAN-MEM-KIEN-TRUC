module NhaXuongDung
  MM = 1.0 / 25.4
  # Đường dẫn SketchUp đưa vào là UTF-8 nhưng có thể mang nhãn mã khác.
  THU_MUC = File.dirname(__FILE__.dup.force_encoding('UTF-8'))

  def self.diem(vong)
    kq = []
    vong.each_slice(3) { |x, y, z| kq << Geom::Point3d.new(x * MM, y * MM, z * MM) }
    kq
  end

  def self.them_mat(ents, vong, vat_lieu, tron_anh = false)
    ngoai = diem(vong[0])
    mat = ents.add_face(ngoai)
    return 0 if mat.nil?
    vong[1..-1].each do |lo|
      f = ents.add_face(diem(lo))
      f.erase! if f && f.valid? && f != mat
    end
    # add_face có thể lật mặt: so với pháp tuyến của vòng ngoài.
    n = phap_tuyen(ngoai)
    mat.reverse! if mat.normal.dot(n) < 0
    mat.material = vat_lieu
    mat.back_material = vat_lieu
    if tron_anh && vat_lieu.texture
      goc = [[0, 1], [0, 0], [1, 0], [1, 1]].map { |u, v| Geom::Point3d.new(u, v, 1) }
      [true, false].each { |truoc| thu { mat.position_material(vat_lieu, ngoai.zip(goc).flatten(1), truoc) } }
    end
    1
  end

  # Lưới nhiều tam giác (xe, thân cây): đưa vào một lần, nhanh hơn thêm từng mặt nhiều lần.
  def self.them_luoi(ents, mat, vat_lieu)
    luoi = Geom::PolygonMesh.new(mat.length * 2, mat.length)
    mat.each { |v| luoi.add_polygon(diem(v[0])) }
    ents.fill_from_mesh(luoi, true, 0, vat_lieu, vat_lieu)
  end

  def self.phap_tuyen(d)
    x = y = z = 0.0
    d.each_with_index do |a, i|
      b = d[(i + 1) % d.length]
      x += (a.y - b.y) * (a.z + b.z)
      y += (a.z - b.z) * (a.x + b.x)
      z += (a.x - b.x) * (a.y + b.y)
    end
    Geom::Vector3d.new(x, y, z)
  end

  def self.lam_mem(ents)
    ents.grep(Sketchup::Edge).each do |e|
      next unless e.faces.length == 2
      goc = e.faces[0].normal.angle_between(e.faces[1].normal)
      if goc < 1.1
        e.soft = true
        e.smooth = true
      end
    end
  end

  def self.phep_dat(t)
    Geom::Transformation.axes(
      Geom::Point3d.new(t[9] * MM, t[10] * MM, t[11] * MM),
      Geom::Vector3d.new(t[0], t[1], t[2]), Geom::Vector3d.new(t[3], t[4], t[5]), Geom::Vector3d.new(t[6], t[7], t[8])
    )
  end

  # Ảnh vân nằm sẵn trong tệp này; ghi ra thư mục tạm để SketchUp nạp vào mô hình.
  def self.ghi_van(ds)
    ds.map do |ten, ma|
      begin
        tep = File.join(Sketchup.temp_dir, "nhaxuong_#{ten}.#{ma.start_with?('iVBOR') ? 'png' : 'jpg'}")
        File.binwrite(tep, ma.unpack1('m'))
        tep
      rescue StandardError => e
        puts "NhaXuong: không ghi được vân #{ten}: #{e.message}"
        nil
      end
    end
  end

  def self.dung(model)
    d = NhaXuongDuLieu
    loi = 0
    model.start_operation('Dựng nhà xưởng', true)
    van = ghi_van(d::VAN)
    vat_lieu = d::VAT_LIEU.map do |ten, r, g, b, duc, nham, kim_loai, so_van, co_van, nhuom|
      m = model.materials.add(ten)
      m.color = Sketchup::Color.new(r, g, b)
      if so_van >= 0 && van[so_van]
        thu do
          m.texture = [van[so_van], co_van * MM, co_van * MM]
          m.color = Sketchup::Color.new(r, g, b) if nhuom
        end
      end
      m.alpha = duc if duc < 1
      # Độ nhám, kim loại có từ SketchUp 2025; D5 Render đọc tiếp các số này.
      if m.respond_to?(:roughness_enabled=)
        thu do
          m.roughness_enabled = true
          m.roughness_factor = nham
          if kim_loai > 0
            m.metalness_enabled = true
            m.metallic_factor = kim_loai
          end
        end
      end
      m
    end
    # Khuôn con luôn đứng trước khuôn chứa nó.
    khuon = []
    d::KHUON.each do |ten, mo_ta, khoi, con|
      k = model.definitions.add(ten)
      k.description = mo_ta
      khoi.each do |ten_khoi, vl, net, mat|
        if khoi.length == 1 && con.empty?
          ents = k.entities
        else
          nhom = k.entities.add_group
          nhom.name = ten_khoi
          ents = nhom.entities
        end
        if net == 3
          them_luoi(ents, mat, vat_lieu[vl])
        else
          mat.each { |v| loi += 1 if them_mat(ents, v, vat_lieu[vl], net == 4) == 0 }
        end
        lam_mem(ents) if net == 1 || net == 3
        ents.grep(Sketchup::Edge).each { |e| e.hidden = true } if net >= 2
      end
      con.each { |i, ten_con, t| k.entities.add_instance(khuon[i], phep_dat(t)).name = ten_con }
      khuon << k
    end
    tag = {}
    d::BAN_SAO.each do |i, ten, t, nhan|
      tag[nhan] ||= model.layers.add(nhan)
      b = model.active_entities.add_instance(khuon[i], phep_dat(t))
      b.name = ten
      b.layer = tag[nhan]
    end
    # Hình cắt minh hoạ trùng chỗ với vật thật: chỉ bật ở góc nhìn cần tới.
    d::TAG_TAT_SAN.each { |t| tag[t].visible = false if tag[t] }
    dat_nang(model)
    dat_goc_nhin(model, tag)
    model.commit_operation
    puts "NhaXuong: #{khuon.length} component, #{d::BAN_SAO.length} bản sao, #{loi} mặt lỗi."
    loi
  end

  # Hướng nắng để mặt có sáng tối, không đổ bóng (bật ở View > Shadows); trời, đất; nét viền mảnh màu ghi.
  def self.dat_nang(model)
    thang, gio, phut, bac = NhaXuongDuLieu::NANG
    si = model.shadow_info
    # Toạ độ giữa miền Nam, múi giờ 7. SketchUp hiểu giờ UTC của ShadowTime là giờ tại chỗ.
    { 'Latitude' => 10.8, 'Longitude' => 106.7, 'TZOffset' => 7.0, 'NorthAngle' => bac,
      'ShadowTime' => Time.utc(2026, thang, 21, gio, phut), 'Light' => 80, 'Dark' => 45,
      'UseSunForAllShading' => true, 'DisplayShadows' => false }.each { |k, v| thu { si[k] = v } }
    ro = model.rendering_options
    { 'DrawHorizon' => true, 'SkyColor' => Sketchup::Color.new(150, 190, 225), 'BackgroundColor' => Sketchup::Color.new(240, 244, 247),
      'DrawGround' => true, 'GroundColor' => Sketchup::Color.new(176, 184, 160), 'DrawSilhouettes' => false, 'EdgeColorMode' => 1, 'ForegroundColor' => Sketchup::Color.new(88, 94, 100), 'DrawDepthQue' => false,
      'ExtendLines' => false, 'JitterEdges' => false }.each { |k, v| thu { ro[k] = v } }
  end

  # Tên tuỳ chọn khác nhau giữa các đời SketchUp: thiếu cái nào bỏ qua cái đó, không dừng việc dựng.
  def self.thu
    yield
  rescue StandardError => e
    puts "NhaXuong: bỏ qua #{e.message}"
  end

  def self.dat_goc_nhin(model, tag)
    vi = model.active_view
    NhaXuongDuLieu::GOC_NHIN.each do |ten, m, goc_mo, an, hien|
      mat, dich = diem(m)
      thu do
        tat = an.map { |t| tag[t] }.compact.select(&:visible?)
        tat.each { |t| t.visible = false }
        bat = hien.map { |t| tag[t] }.compact
        bat.each { |t| t.visible = true }
        cam = Sketchup::Camera.new(mat, dich, Geom::Vector3d.new(0, 0, 1))
        cam.perspective = true
        cam.fov = goc_mo
        vi.camera = cam
        model.pages.add(ten)
        tat.each { |t| t.visible = true }
        bat.each { |t| t.visible = false }
      end
    end
    dau = model.pages[0]
    model.pages.selected_page = dau if dau
  end

  # SketchUp 2025 có lúc báo lưu được mà tệp trên đĩa rỗng: chỉ tin khi tệp có nội dung, và không để lại tệp rỗng.
  def self.luu_tep(model, skp)
    2.times { return true if model.save(skp) && File.size?(skp) }
    File.delete(skp) if File.zero?(skp)
    false
  rescue SystemCallError
    false
  end

  def self.chay
    model = Sketchup.active_model
    # Mở bằng tệp .bat: đợi người dùng chọn mẫu ở màn hình chào rồi mới dựng.
    return UI.start_timer(1, false) { chay } if model.nil?
    loi = dung(model)
    model.active_view.zoom_extents if NhaXuongDuLieu::GOC_NHIN.empty?
    # Lưu .skp cạnh tệp .rb này. NHAXUONG_LUU: 1 = lưu nếu chưa có tệp, GHI_DE = người dùng đã đồng ý thay tệp cũ; không có thì không lưu.
    luu = ENV.delete('NHAXUONG_LUU')
    tin = "Đã dựng xong mô hình #{NhaXuongDuLieu::TEN}."
    if luu
      skp = File.join(THU_MUC, "#{NhaXuongDuLieu::TEN_TEP}.skp")
      if File.size?(skp) && luu != 'GHI_DE'
        tin += " Tệp #{skp} đã có sẵn nên chưa lưu, hãy chọn File > Save As."
      elsif luu_tep(model, skp)
        tin += " Đã lưu #{skp}."
      else
        tin += " SketchUp chưa lưu được tệp .skp, hãy chọn File > Save As để giữ mô hình."
      end
    end
    tin += " Có #{loi} mặt không dựng được." if loi > 0
    QuayVideo.them_thuc_don
    tin += "\n\nQuay video xoay quanh nhà: thực đơn Extensions > NT quay video." unless NhaXuongDuLieu::QUAY.empty?
    UI.messagebox(tin)
  end
end

UI.start_timer(1, false) { NhaXuongDung.chay }
