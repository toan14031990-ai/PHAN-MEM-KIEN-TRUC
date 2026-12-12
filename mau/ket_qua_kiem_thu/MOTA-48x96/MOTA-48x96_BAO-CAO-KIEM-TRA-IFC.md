### MOTA-48x96.ifc

Công trình: Nhà xưởng 48 × 96 m – khung Thep, tiết diện ĐÃ TÍNH; IfcOpenShell 0.9.0.post1; 5545 đối tượng gốc; 5.9 s.

| Lớp IFC | Số lượng |
|---|---:|
| IfcBeam | 226 |
| IfcColumn | 51 |
| IfcDoor | 21 |
| IfcFooting | 51 |
| IfcGrid | 1 |
| IfcMember | 298 |
| IfcOpeningElement | 70 |
| IfcPile | 36 |
| IfcRoof | 1 |
| IfcSlab | 7 |
| IfcWall | 31 |
| IfcWindow | 38 |

| Kiểm tra | Kết quả | Chi tiết |
|---|---|---|
| Schema IFC4 | ĐẠT | IFC4 |
| ifcopenshell.validate: kiểu, số lượng, thuộc tính bắt buộc + luật WHERE của schema IFC4 | ĐẠT | 0 lỗi |
| GlobalId duy nhất, 22 ký tự | ĐẠT | 5545 GlobalId, trùng 0 |
| Mọi phần tử nằm trong đúng một tầng (mặt mái thuộc IfcRoof) | ĐẠT | 761 phần tử, lỗi 0 |
| Cao độ: 6 IfcBuildingStorey đúng Elevation + placement | ĐẠT |  |
| Lưới trục: 16 trục, đúng tên + toạ độ | ĐẠT |  |
| Số lượng theo lớp IFC = số phần tử mô hình | ĐẠT |  |
| Từng phần tử đúng lớp IFC + PredefinedType | ĐẠT |  |
| Từng phần tử đúng tầng (IfcRelContainedInSpatialStructure) | ĐẠT |  |
| Từng phần tử có vật liệu đúng (IfcRelAssociatesMaterial) | ĐẠT |  |
| Mọi phần tử dựng được hình học (IfcOpenShell) | ĐẠT | 829 hình; thiếu:  |
| Hộp bao hình học khớp mô hình (≤ 1 mm; thanh tròn theo đa giác hoá) | ĐẠT | lệch lớn nhất (trừ thanh tròn) 0.005 mm |
| Cột đứng trên cổ móng (chân cột = mặt cổ móng, tâm cột trong cổ móng): 51 cột | ĐẠT |  |
| Kèo gối đúng mặt cột (đầu kèo tại mặt cột, dưới đỉnh cột): 52 đầu kèo | ĐẠT |  |
| Cửa lấp lỗ của đúng tường chủ, nằm trong tường: 59 cửa, 70 lỗ | ĐẠT |  |
| Nền xưởng: mặt trên ±0.000 | ĐẠT |  |
| Mặt mái (4) thuộc IfcRoof | ĐẠT |  |
| Xà gồ mái tựa lên mặt trên kèo (44 xà gồ) | ĐẠT | 0 xà gồ lệch |

Lệch hộp bao lớn nhất theo nhóm (mm): Coc 0.000, Cot 0.000, CotHoi 0.003, CuaDi 0.000, CuaSo 0.005, DamCauTruc 0.000, DamVanPhong 0.000, GiangCot 0.005, GiangMai 0.666, GiangMong 0.000, Keo 0.005, MaiTon 0.000, Mong 0.000, NenXuong 0.000, SanVanPhong 0.000, ThanhChong 0.416, ThanhChongXaGo 0.043, TuongTam 0.000, TuongXay 0.000, VachNgan 0.000, XaGoMai 0.003, XaGoTuong 0.000

Chưa xuất sang IFC: Máng xối, sênô, ống thoát nước mái. Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn). Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), cầu trục. Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).

