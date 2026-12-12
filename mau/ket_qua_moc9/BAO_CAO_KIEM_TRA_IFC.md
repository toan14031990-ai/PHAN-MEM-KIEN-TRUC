# BÁO CÁO KIỂM TRA IFC – MỐC 9 LUỒNG A

> THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký trước khi phát hành.

**Đầu vào:** mô hình đã thiết kế của mốc 8 (`mau/ket_qua_moc8/<mau>_KC_A1_DA-THIET-KE.json`, tiết diện thép / BTCT / móng ĐÃ TÍNH).
**Lệnh:** `nhaxuong ifc <tep.json> --xuat <mau>.ifc --kiem-tra --ngay 12/12/2026`.

**Cách kiểm tra (độc lập với mã C#):** `tools/kiem_tra_ifc.py` mở lại tệp IFC bằng IfcOpenShell, chạy bộ kiểm tra schema
(`ifcopenshell.validate`, gồm cả luật WHERE của IFC4), dựng hình học từng phần tử bằng nhân hình học IfcOpenShell (OpenCASCADE) rồi so với
`<mau>_KIEM-TRA-IFC.json` – bảng giá trị kỳ vọng tính thẳng từ mô hình (toạ độ, tiết diện), không qua placement IFC. Sai số cho phép 1 mm
(thanh tròn: thêm 3 % đường kính do IfcOpenShell đa giác hoá đường tròn). Ngoài hộp bao còn kiểm tra liên hệ hình học: cột đứng trên cổ móng,
đầu kèo nằm đúng mặt cột, cửa lấp lỗ của đúng tường chủ, nền ±0.000, mặt mái thuộc IfcRoof, xà gồ tựa lên mặt trên kèo.

## Tổng hợp

| Mẫu | Tệp | Cao độ | Trục | Cột | Dầm / kèo | Thanh (xà gồ, giằng) | Tường | Cửa đi / sổ | Sàn, mái | Móng / cọc | Kết luận |
|---|---|---|---|---:|---:|---:|---:|---|---|---|---|
| 1. Thép 1 nhịp 24×72, cầu trục 5 T | `mau1_thep_1nhip_24x72.ifc` (835 KB) | 4 | 15 | 32 | 112 | 138 | 9 | 11 / 22 | 3 (trong đó mái 2) | 32 / 0 | **ĐẠT** |
| 2. Thép 2 nhịp 2×30×120, cầu trục 10 T | `mau2_thep_2nhip_2x30x120.ifc` (3,216 KB) | 4 | 24 | 78 | 340 | 374 | 6 | 12 / 44 | 5 (trong đó mái 4) | 75 / 552 | **ĐẠT** |
| 3. BTCT 18×54 + văn phòng 2 tầng | `mau3_btct_18x54_van_phong.ifc` (729 KB) | 4 | 14 | 30 | 63 | 127 | 27 | 18 / 29 | 4 (trong đó mái 2) | 26 / 0 | **ĐẠT** |

Ảnh phối cảnh để soát bằng mắt (render từ chính tệp IFC bằng IfcOpenShell + matplotlib, `tools/ve_ifc_png.py`): `<mau>_3D.png` (toàn bộ, bỏ nền) và `<mau>_3D-KET-CAU.png` (bỏ tường, sàn, mái, cửa).

## Chi tiết từng mẫu

### mau1_thep_1nhip_24x72.ifc

Công trình: Xưởng cơ khí số 1 – khung Thep, tiết diện ĐÃ TÍNH; IfcOpenShell 0.9.0.post1; 2659 đối tượng gốc; 4.5 s.

| Lớp IFC | Số lượng |
|---|---:|
| IfcBeam | 112 |
| IfcColumn | 32 |
| IfcDoor | 11 |
| IfcFooting | 32 |
| IfcGrid | 1 |
| IfcMember | 138 |
| IfcOpeningElement | 43 |
| IfcRoof | 1 |
| IfcSlab | 3 |
| IfcWall | 9 |
| IfcWindow | 22 |

| Kiểm tra | Kết quả | Chi tiết |
|---|---|---|
| Schema IFC4 | ĐẠT | IFC4 |
| ifcopenshell.validate: kiểu, số lượng, thuộc tính bắt buộc + luật WHERE của schema IFC4 | ĐẠT | 0 lỗi |
| GlobalId duy nhất, 22 ký tự | ĐẠT | 2659 GlobalId, trùng 0 |
| Mọi phần tử nằm trong đúng một tầng (mặt mái thuộc IfcRoof) | ĐẠT | 361 phần tử, lỗi 0 |
| Cao độ: 4 IfcBuildingStorey đúng Elevation + placement | ĐẠT |  |
| Lưới trục: 15 trục, đúng tên + toạ độ | ĐẠT |  |
| Số lượng theo lớp IFC = số phần tử mô hình | ĐẠT |  |
| Từng phần tử đúng lớp IFC + PredefinedType | ĐẠT |  |
| Từng phần tử đúng tầng (IfcRelContainedInSpatialStructure) | ĐẠT |  |
| Từng phần tử có vật liệu đúng (IfcRelAssociatesMaterial) | ĐẠT |  |
| Mọi phần tử dựng được hình học (IfcOpenShell) | ĐẠT | 402 hình; thiếu:  |
| Hộp bao hình học khớp mô hình (≤ 1 mm; thanh tròn theo đa giác hoá) | ĐẠT | lệch lớn nhất (trừ thanh tròn) 0.005 mm |
| Cột đứng trên cổ móng (chân cột = mặt cổ móng, tâm cột trong cổ móng): 32 cột | ĐẠT |  |
| Kèo gối đúng mặt cột (đầu kèo tại mặt cột, dưới đỉnh cột): 26 đầu kèo | ĐẠT |  |
| Cửa lấp lỗ của đúng tường chủ, nằm trong tường: 33 cửa, 43 lỗ | ĐẠT |  |
| Nền xưởng: mặt trên ±0.000 | ĐẠT |  |
| Mặt mái (2) thuộc IfcRoof | ĐẠT |  |
| Xà gồ mái tựa lên mặt trên kèo (22 xà gồ) | ĐẠT | 0 xà gồ lệch |

Lệch hộp bao lớn nhất theo nhóm (mm): Cot 0.000, CotHoi 0.003, CuaDi 0.000, CuaSo 0.005, DamCauTruc 0.000, GiangCot 0.005, GiangMai 0.696, GiangMong 0.000, Keo 0.005, MaiTon 0.000, Mong 0.000, NenXuong 0.000, ThanhChong 0.416, ThanhChongXaGo 0.043, TuongTam 0.000, TuongXay 0.000, VachNgan 0.000, XaGoMai 0.004, XaGoTuong 0.000

Chưa xuất sang IFC: Máng xối, sênô, ống thoát nước mái. Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn). Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), cầu trục. Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).


### mau2_thep_2nhip_2x30x120.ifc

Công trình: Xưởng sản xuất kết cấu thép – khung Thep, tiết diện ĐÃ TÍNH; IfcOpenShell 0.9.0.post1; 10613 đối tượng gốc; 9.5 s.

| Lớp IFC | Số lượng |
|---|---:|
| IfcBeam | 340 |
| IfcColumn | 78 |
| IfcDoor | 12 |
| IfcFooting | 75 |
| IfcGrid | 1 |
| IfcMember | 374 |
| IfcOpeningElement | 64 |
| IfcPile | 552 |
| IfcRoof | 1 |
| IfcSlab | 5 |
| IfcWall | 6 |
| IfcWindow | 44 |

| Kiểm tra | Kết quả | Chi tiết |
|---|---|---|
| Schema IFC4 | ĐẠT | IFC4 |
| ifcopenshell.validate: kiểu, số lượng, thuộc tính bắt buộc + luật WHERE của schema IFC4 | ĐẠT | 0 lỗi |
| GlobalId duy nhất, 22 ký tự | ĐẠT | 10613 GlobalId, trùng 0 |
| Mọi phần tử nằm trong đúng một tầng (mặt mái thuộc IfcRoof) | ĐẠT | 1488 phần tử, lỗi 0 |
| Cao độ: 4 IfcBuildingStorey đúng Elevation + placement | ĐẠT |  |
| Lưới trục: 24 trục, đúng tên + toạ độ | ĐẠT |  |
| Số lượng theo lớp IFC = số phần tử mô hình | ĐẠT |  |
| Từng phần tử đúng lớp IFC + PredefinedType | ĐẠT |  |
| Từng phần tử đúng tầng (IfcRelContainedInSpatialStructure) | ĐẠT |  |
| Từng phần tử có vật liệu đúng (IfcRelAssociatesMaterial) | ĐẠT |  |
| Mọi phần tử dựng được hình học (IfcOpenShell) | ĐẠT | 1550 hình; thiếu:  |
| Hộp bao hình học khớp mô hình (≤ 1 mm; thanh tròn theo đa giác hoá) | ĐẠT | lệch lớn nhất (trừ thanh tròn) 0.004 mm |
| Cột đứng trên cổ móng (chân cột = mặt cổ móng, tâm cột trong cổ móng): 78 cột | ĐẠT |  |
| Kèo gối đúng mặt cột (đầu kèo tại mặt cột, dưới đỉnh cột): 88 đầu kèo | ĐẠT |  |
| Cửa lấp lỗ của đúng tường chủ, nằm trong tường: 56 cửa, 64 lỗ | ĐẠT |  |
| Nền xưởng: mặt trên ±0.000 | ĐẠT |  |
| Mặt mái (4) thuộc IfcRoof | ĐẠT |  |
| Xà gồ mái tựa lên mặt trên kèo (44 xà gồ) | ĐẠT | 0 xà gồ lệch |

Lệch hộp bao lớn nhất theo nhóm (mm): Coc 0.000, Cot 0.000, CotHoi 0.001, CuaDi 0.000, CuaSo 0.000, DamCauTruc 0.000, GiangCot 0.002, GiangMai 0.953, GiangMong 0.000, Keo 0.004, MaiTon 0.000, Mong 0.000, NenXuong 0.000, ThanhChong 0.416, ThanhChongXaGo 0.043, TuongTam 0.000, TuongXay 0.000, XaGoMai 0.003, XaGoTuong 0.000

Chưa xuất sang IFC: Cửa trời / mái thông gió trên nóc (chỉ có trên bản vẽ mặt bằng mái, mặt cắt). Máng xối, sênô, ống thoát nước mái. Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn). Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), cầu trục. Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).


### mau3_btct_18x54_van_phong.ifc

Công trình: Xưởng chế biến gỗ – khung Btct, tiết diện ĐÃ TÍNH; IfcOpenShell 0.9.0.post1; 2485 đối tượng gốc; 3.8 s.

| Lớp IFC | Số lượng |
|---|---:|
| IfcBeam | 63 |
| IfcColumn | 30 |
| IfcDoor | 18 |
| IfcFooting | 26 |
| IfcGrid | 1 |
| IfcMember | 127 |
| IfcOpeningElement | 71 |
| IfcRoof | 1 |
| IfcSlab | 4 |
| IfcWall | 27 |
| IfcWindow | 29 |

| Kiểm tra | Kết quả | Chi tiết |
|---|---|---|
| Schema IFC4 | ĐẠT | IFC4 |
| ifcopenshell.validate: kiểu, số lượng, thuộc tính bắt buộc + luật WHERE của schema IFC4 | ĐẠT | 0 lỗi |
| GlobalId duy nhất, 22 ký tự | ĐẠT | 2485 GlobalId, trùng 0 |
| Mọi phần tử nằm trong đúng một tầng (mặt mái thuộc IfcRoof) | ĐẠT | 326 phần tử, lỗi 0 |
| Cao độ: 4 IfcBuildingStorey đúng Elevation + placement | ĐẠT |  |
| Lưới trục: 14 trục, đúng tên + toạ độ | ĐẠT |  |
| Số lượng theo lớp IFC = số phần tử mô hình | ĐẠT |  |
| Từng phần tử đúng lớp IFC + PredefinedType | ĐẠT |  |
| Từng phần tử đúng tầng (IfcRelContainedInSpatialStructure) | ĐẠT |  |
| Từng phần tử có vật liệu đúng (IfcRelAssociatesMaterial) | ĐẠT |  |
| Mọi phần tử dựng được hình học (IfcOpenShell) | ĐẠT | 395 hình; thiếu:  |
| Hộp bao hình học khớp mô hình (≤ 1 mm; thanh tròn theo đa giác hoá) | ĐẠT | lệch lớn nhất (trừ thanh tròn) 0.005 mm |
| Cột đứng trên cổ móng (chân cột = mặt cổ móng, tâm cột trong cổ móng): 30 cột | ĐẠT |  |
| Kèo gối đúng mặt cột (đầu kèo tại mặt cột, dưới đỉnh cột): 22 đầu kèo | ĐẠT |  |
| Cửa lấp lỗ của đúng tường chủ, nằm trong tường: 47 cửa, 71 lỗ | ĐẠT |  |
| Nền xưởng: mặt trên ±0.000 | ĐẠT |  |
| Mặt mái (2) thuộc IfcRoof | ĐẠT |  |
| Xà gồ mái tựa lên mặt trên kèo (18 xà gồ) | ĐẠT | 0 xà gồ lệch |

Lệch hộp bao lớn nhất theo nhóm (mm): Cot 0.000, CotHoi 0.003, CotVanPhong 0.000, CuaDi 0.000, CuaSo 0.005, DamVanPhong 0.000, GiangCot 0.062, GiangMai 0.705, GiangMong 0.000, Keo 0.002, MaiTon 0.003, Mong 0.000, NenXuong 0.000, SanVanPhong 0.000, ThanhChong 0.416, ThanhChongXaGo 0.040, TuongTam 0.000, TuongXay 0.000, VachNgan 0.000, XaGoMai 0.004, XaGoTuong 0.000

Chưa xuất sang IFC: Máng xối, sênô, ống thoát nước mái. Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn). Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).


