# Kiểm thử toàn quy trình – bảng mã thoát

Mã thoát: 0 đạt; 3 đã xuất nhưng tự kiểm tra có mục cần xem; 1/2 lỗi lệnh/dữ liệu; khác: lỗi chương trình.

| Bước | TK18 | T30-10T | T2x24-VP3 | B24-5T | MOTA-48x96 |
|---|---|---|---|---|---|
| 1 Nhập | 0 (0.6 s) | 0 (0.7 s) | 0 (0.8 s) | 0 (0.7 s) | 0 (0.8 s) |
| 2a Vẽ KT (DXF) | 0 (1.1 s) | 0 (1.2 s) | 0 (1.4 s) | 0 (1.2 s) | 0 (1.4 s) |
| 2b Hồ sơ KT (PDF) | 0 (1.5 s) | 0 (1.6 s) | 0 (2.1 s) | 0 (1.5 s) | 0 (2.0 s) |
| 3 Vẽ KC sơ bộ | 0 (1.0 s) | 0 (1.1 s) | 0 (1.3 s) | 0 (1.1 s) | 0 (1.2 s) |
| 4a Tải trọng | 0 (0.8 s) | 0 (0.8 s) | 0 (1.1 s) | 0 (0.8 s) | 0 (2.4 s) |
| 4b Nội lực | 0 (0.9 s) | 0 (0.9 s) | 0 (1.1 s) | 0 (0.9 s) | 0 (2.3 s) |
| 5 Tính + thuyết minh + KC (hosokc) | 0 (4.2 s) | 0 (8.9 s) | 0 (27.8 s) | 0 (9.4 s) | 0 (37.7 s) |
| 5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế) | 0 (1.5 s) | 0 (1.6 s) | 0 (2.2 s) | 0 (1.5 s) | 0 (2.0 s) |
| 6 Rà soát | 0 (1.2 s) | 0 (1.2 s) | 0 (1.5 s) | 0 (1.2 s) | 3 (1.4 s) |
| 7 Dự toán | 0 (2.1 s) | 0 (2.1 s) | 0 (2.3 s) | 0 (2.0 s) | 0 (2.3 s) |
| 8 ETABS .e2k | 0 (1.2 s) | 0 (2.1 s) | 0 (4.6 s) | 0 (1.9 s) | 0 (19.7 s) |
| 8b Kiểm chứng e2k (PyNite) | 0 (5.0 s) | 0 (8.9 s) | 0 (17.3 s) | 0 (6.9 s) | 0 (19.7 s) |
| 9 IFC (+IfcOpenShell) | 0 (4.3 s) | 0 (5.0 s) | 0 (6.8 s) | 0 (4.5 s) | 0 (7.1 s) |
| 10 Kế hoạch Revit | 0 (0.7 s) | 0 (0.7 s) | 0 (0.7 s) | 0 (0.7 s) | 0 (0.8 s) |
| 11 Đối chiếu chéo đầu ra | 0 (1.1 s) | 0 (1.4 s) | 0 (2.2 s) | 0 (1.3 s) | 0 (2.2 s) |

## TK18 – Thép 1 nhịp 18 m, không cầu trục (kho)
Nguồn: `TK18-6-7`

- **5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế)** (mã 0, `5b_5b_H_s_KT_c_p_nh_t_t_m_h_nh_thi_t_k_.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **7 Dự toán** (mã 0, `7_7_D_to_n.log`)
  - Công việc: 44 | đã gán mã: 28 | CẦN CHỌN (đang tạm tính): 16 | THIẾU MÃ: 0 | dòng THIẾU GIÁ: 0
- **8 ETABS .e2k** (mã 0, `8_8_ETABS_e2k.log`)
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
- **9 IFC (+IfcOpenShell)** (mã 0, `9_9_IFC_IfcOpenShell_.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **10 Kế hoạch Revit** (mã 0, `10_10_K_ho_ch_Revit.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.

## T30-10T – Thép 1 nhịp 30 m, bước 7,5 m, cầu trục 10 T
Nguồn: `T30-7.5-10-10T`

- **4a Tải trọng** (mã 0, `4a_4a_T_i_tr_ng.log`)
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 1 (10 T, Lk = 28 m) chưa có catalogue: dùng số liệu tham khảo G = 250,2 kN, Gxe = 39,2 kN → Pmax = 118,9 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **4b Nội lực** (mã 0, `4b_4b_N_i_l_c.log`)
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 1 (10 T, Lk = 28 m) chưa có catalogue: dùng số liệu tham khảo G = 250,2 kN, Gxe = 39,2 kN → Pmax = 118,9 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế)** (mã 0, `5b_5b_H_s_KT_c_p_nh_t_t_m_h_nh_thi_t_k_.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **7 Dự toán** (mã 0, `7_7_D_to_n.log`)
  - Công việc: 49 | đã gán mã: 32 | CẦN CHỌN (đang tạm tính): 17 | THIẾU MÃ: 0 | dòng THIẾU GIÁ: 0
- **8 ETABS .e2k** (mã 0, `8_8_ETABS_e2k.log`)
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
- **9 IFC (+IfcOpenShell)** (mã 0, `9_9_IFC_IfcOpenShell_.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **10 Kế hoạch Revit** (mã 0, `10_10_K_ho_ch_Revit.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.

## T2x24-VP3 – Thép 2 nhịp 24 m, cầu trục 5 T nhịp 2, văn phòng 3 tầng
Nguồn: `T2x24-7.5-10.5-5T-VP3`

- **2b Hồ sơ KT (PDF)** (mã 0, `2b_2b_H_s_KT_PDF_.log`)
  - [CẢNH BÁO] MẶT BẰNG KIẾN TRÚC: không vừa một tờ A1 ở tỷ lệ 1:100/1:150/1:200; vẽ 1:200 và tách sang nhiều tờ.
- **4a Tải trọng** (mã 0, `4a_4a_T_i_tr_ng.log`)
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 2 (5 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 143,9 kN, Gxe = 21,6 kN → Pmax = 64,3 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **4b Nội lực** (mã 0, `4b_4b_N_i_l_c.log`)
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 2 (5 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 143,9 kN, Gxe = 21,6 kN → Pmax = 64,3 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế)** (mã 0, `5b_5b_H_s_KT_c_p_nh_t_t_m_h_nh_thi_t_k_.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [CẢNH BÁO] MẶT BẰNG KIẾN TRÚC: không vừa một tờ A1 ở tỷ lệ 1:100/1:150/1:200; vẽ 1:200 và tách sang nhiều tờ.
- **6 Rà soát** (mã 0, `6_6_R_so_t.log`)
  - [CẢNH BÁO] TN-09 Khối văn phòng – tầng 2 – sát trục 2, giữa trục A–B, Tầng 2: 1 (yêu cầu ≥ 2 (hoặc 1 theo 3.2.6.2)) – QCVN 06:2022/BXD, 3.2.6.1 a), 3.2.6.2
  - [CẢNH BÁO] TN-10 Khối văn phòng – tầng 2 – sát trục 1, sát trục A, Tầng 2: 27,5 m (yêu cầu ≤ 25 m) – QCVN 06:2022/BXD, 3.3.2, Phụ lục G (bảng cho nhà nhóm F4)
  - [CẢNH BÁO] TN-09 Khối văn phòng – tầng 3 – sát trục 2, giữa trục A–B, Tầng 3: 1 (yêu cầu ≥ 2 (hoặc 1 theo 3.2.6.2)) – QCVN 06:2022/BXD, 3.2.6.1 a), 3.2.6.2
- **7 Dự toán** (mã 0, `7_7_D_to_n.log`)
  - Công việc: 71 | đã gán mã: 47 | CẦN CHỌN (đang tạm tính): 24 | THIẾU MÃ: 0 | dòng THIẾU GIÁ: 0
- **8 ETABS .e2k** (mã 0, `8_8_ETABS_e2k.log`)
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
- **9 IFC (+IfcOpenShell)** (mã 0, `9_9_IFC_IfcOpenShell_.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **10 Kế hoạch Revit** (mã 0, `10_10_K_ho_ch_Revit.log`)
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.

## B24-5T – BTCT 1 nhịp 24 m, cầu trục 5 T
Nguồn: `B24-6-9-5T`

- **2a Vẽ KT (DXF)** (mã 0, `2a_2a_V_KT_DXF_.log`)
  - [THÔNG TIN] Ô 'khoiNha.kheNhiet': Chiều dài nhà 72 m vượt 48 m: tự đặt khe nhiệt tại trục 7.
- **2b Hồ sơ KT (PDF)** (mã 0, `2b_2b_H_s_KT_PDF_.log`)
  - [THÔNG TIN] Ô 'khoiNha.kheNhiet': Chiều dài nhà 72 m vượt 48 m: tự đặt khe nhiệt tại trục 7.
- **3 Vẽ KC sơ bộ** (mã 0, `3_3_V_KC_s_b_.log`)
  - [THÔNG TIN] Ô 'khoiNha.kheNhiet': Chiều dài nhà 72 m vượt 48 m: tự đặt khe nhiệt tại trục 7.
- **4a Tải trọng** (mã 0, `4a_4a_T_i_tr_ng.log`)
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 1 (5 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 143,9 kN, Gxe = 21,6 kN → Pmax = 64,3 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **4b Nội lực** (mã 0, `4b_4b_N_i_l_c.log`)
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 1 (5 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 143,9 kN, Gxe = 21,6 kN → Pmax = 64,3 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **5 Tính + thuyết minh + KC (hosokc)** (mã 0, `5_5_T_nh_thuy_t_minh_KC_hosokc_.log`)
  - [ĐIỀU CHỈNH] Cầu trục 1 (nhịp 1, 5 T): tiết diện đã tính làm thiếu khe hở cầu trục – hạ đỉnh ray +6,600 → +6,400; tăng λ 1000 → 1250 mm (Lk 22 → 21,5 m); đã thiết kế lại với vị trí ray mới. Kỹ sư xác nhận với catalogue cầu trục.
  - [ĐIỀU CHỈNH] Cầu trục 1 (nhịp 1, 5 T): tiết diện đã tính làm thiếu khe hở cầu trục – hạ đỉnh ray +6,600 → +6,400; tăng λ 1000 → 1250 mm (Lk 22 → 21,5 m); đã thiết kế lại với vị trí ray mới. Kỹ sư xác nhận với catalogue cầu trục.
- **5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế)** (mã 0, `5b_5b_H_s_KT_c_p_nh_t_t_m_h_nh_thi_t_k_.log`)
  - [THÔNG TIN] Ô 'khoiNha.kheNhiet': Chiều dài nhà 72 m vượt 48 m: tự đặt khe nhiệt tại trục 7.
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **7 Dự toán** (mã 0, `7_7_D_to_n.log`)
  - Công việc: 52 | đã gán mã: 37 | CẦN CHỌN (đang tạm tính): 15 | THIẾU MÃ: 0 | dòng THIẾU GIÁ: 0
- **8 ETABS .e2k** (mã 0, `8_8_ETABS_e2k.log`)
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
- **9 IFC (+IfcOpenShell)** (mã 0, `9_9_IFC_IfcOpenShell_.log`)
  - [THÔNG TIN] Ô 'khoiNha.kheNhiet': Chiều dài nhà 72 m vượt 48 m: tự đặt khe nhiệt tại trục 7.
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **10 Kế hoạch Revit** (mã 0, `10_10_K_ho_ch_Revit.log`)
  - [THÔNG TIN] Ô 'khoiNha.kheNhiet': Chiều dài nhà 72 m vượt 48 m: tự đặt khe nhiệt tại trục 7.
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.

## MOTA-48x96 – Nhập bằng chữ: thép 2 nhịp 24 m, cầu trục 10 T, văn phòng 2 tầng
Nguồn: `xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi`

- **1 Nhập** (mã 0, `1_1_Nh_p.log`)
  - [CẢNH BÁO] Ô 'viTriVanPhong': Khối văn phòng 2 tầng (cao 7,2 m) nằm trong nhịp 1 có cầu trục, đỉnh ray +6,1: đường chạy cầu trục phải dừng trước trục 3 (có chặn cuối ray), hoặc chuyển văn phòng sang nhịp không có cầu trục / ra ngoài nhà. Mô hình hiện CHƯA thể hiện ray dừng giữa nhà (ray chạy suốt), nên lệnh rasoat sẽ báo lỗi CT-03; kỹ sư kiểm tra điểm dừng ray và chặn cuối ray khi triển khai.
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **2a Vẽ KT (DXF)** (mã 0, `2a_2a_V_KT_DXF_.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **2b Hồ sơ KT (PDF)** (mã 0, `2b_2b_H_s_KT_PDF_.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [CẢNH BÁO] MẶT BẰNG KIẾN TRÚC: không vừa một tờ A1 ở tỷ lệ 1:100/1:150/1:200; vẽ 1:200 và tách sang nhiều tờ.
- **3 Vẽ KC sơ bộ** (mã 0, `3_3_V_KC_s_b_.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **4a Tải trọng** (mã 0, `4a_4a_T_i_tr_ng.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 1 (10 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 192,5 kN, Gxe = 39,2 kN → Pmax = 103,9 kN. Khai báo pMax/pMin theo nhà cung cấp.
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[1]': Cầu trục nhịp 2 (10 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 192,5 kN, Gxe = 39,2 kN → Pmax = 103,9 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **4b Nội lực** (mã 0, `4b_4b_N_i_l_c.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[0]': Cầu trục nhịp 1 (10 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 192,5 kN, Gxe = 39,2 kN → Pmax = 103,9 kN. Khai báo pMax/pMin theo nhà cung cấp.
  - [CẢNH BÁO] Ô 'taiTrong.cauTruc[1]': Cầu trục nhịp 2 (10 T, Lk = 22 m) chưa có catalogue: dùng số liệu tham khảo G = 192,5 kN, Gxe = 39,2 kN → Pmax = 103,9 kN. Khai báo pMax/pMin theo nhà cung cấp.
- **5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế)** (mã 0, `5b_5b_H_s_KT_c_p_nh_t_t_m_h_nh_thi_t_k_.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [CẢNH BÁO] MẶT BẰNG KIẾN TRÚC: không vừa một tờ A1 ở tỷ lệ 1:100/1:150/1:200; vẽ 1:200 và tách sang nhiều tờ.
- **6 Rà soát** (mã 3, `6_6_R_so_t.log`)
  - [LỖI] CT-03 Cầu trục 10 T (cauTruc[0]) – sát trục 2, giữa trục A–B, Gian xưởng: -1100 mm (yêu cầu ≥ 500 mm) – Yêu cầu an toàn cầu trục (TCVN 4244:2005), khoảng cách an toàn dưới cầu trục
  - [CẢNH BÁO] TN-09 Khối văn phòng – tầng 2 – sát trục 2, giữa trục A–B, Tầng 2: 1 (yêu cầu ≥ 2 (hoặc 1 theo 3.2.6.2)) – QCVN 06:2022/BXD, 3.2.6.1 a), 3.2.6.2
  - [CẢNH BÁO] TN-10 Khối văn phòng – tầng 2 – sát trục 1, sát trục A, Tầng 2: 28 m (yêu cầu ≤ 25 m) – QCVN 06:2022/BXD, 3.3.2, Phụ lục G (bảng cho nhà nhóm F4)
- **7 Dự toán** (mã 0, `7_7_D_to_n.log`)
  - Công việc: 71 | đã gán mã: 47 | CẦN CHỌN (đang tạm tính): 24 | THIẾU MÃ: 0 | dòng THIẾU GIÁ: 0
- **8 ETABS .e2k** (mã 0, `8_8_ETABS_e2k.log`)
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
  - Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).
- **9 IFC (+IfcOpenShell)** (mã 0, `9_9_IFC_IfcOpenShell_.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
- **10 Kế hoạch Revit** (mã 0, `10_10_K_ho_ch_Revit.log`)
  - [CẢNH BÁO] Ô 'khoiNha.chiaBuoc.buocMongMuon': Bước 8 m lệch các bước quy chuẩn hay dùng (6 m; 7,5 m; 9 m; 12 m).
  - [CẢNH BÁO] Ô 'ketCau.diaChat.sucChiuTai': Chưa nhập sức chịu tải nền R; móng sơ bộ tính với R = 150 kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.
  - [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.
