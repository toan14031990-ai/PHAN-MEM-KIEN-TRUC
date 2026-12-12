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

