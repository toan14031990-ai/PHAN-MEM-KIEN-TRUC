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

