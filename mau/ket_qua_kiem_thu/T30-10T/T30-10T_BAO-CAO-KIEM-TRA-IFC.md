### T30-10T.ifc

Công trình: Nhà xưởng 30 × 90 m – khung Thep, tiết diện ĐÃ TÍNH; IfcOpenShell 0.9.0.post1; 2875 đối tượng gốc; 4.0 s.

| Lớp IFC | Số lượng |
|---|---:|
| IfcBeam | 112 |
| IfcColumn | 32 |
| IfcDoor | 8 |
| IfcFooting | 32 |
| IfcGrid | 1 |
| IfcMember | 172 |
| IfcOpeningElement | 40 |
| IfcRoof | 1 |
| IfcSlab | 3 |
| IfcWall | 8 |
| IfcWindow | 24 |

| Kiểm tra | Kết quả | Chi tiết |
|---|---|---|
| Schema IFC4 | ĐẠT | IFC4 |
| ifcopenshell.validate: kiểu, số lượng, thuộc tính bắt buộc + luật WHERE của schema IFC4 | ĐẠT | 0 lỗi |
| GlobalId duy nhất, 22 ký tự | ĐẠT | 2875 GlobalId, trùng 0 |
| Mọi phần tử nằm trong đúng một tầng (mặt mái thuộc IfcRoof) | ĐẠT | 393 phần tử, lỗi 0 |
| Cao độ: 4 IfcBuildingStorey đúng Elevation + placement | ĐẠT |  |
| Lưới trục: 15 trục, đúng tên + toạ độ | ĐẠT |  |
| Số lượng theo lớp IFC = số phần tử mô hình | ĐẠT |  |
| Từng phần tử đúng lớp IFC + PredefinedType | ĐẠT |  |
| Từng phần tử đúng tầng (IfcRelContainedInSpatialStructure) | ĐẠT |  |
| Từng phần tử có vật liệu đúng (IfcRelAssociatesMaterial) | ĐẠT |  |
| Mọi phần tử dựng được hình học (IfcOpenShell) | ĐẠT | 431 hình; thiếu:  |
| Hộp bao hình học khớp mô hình (≤ 1 mm; thanh tròn theo đa giác hoá) | ĐẠT | lệch lớn nhất (trừ thanh tròn) 0.005 mm |
| Cột đứng trên cổ móng (chân cột = mặt cổ móng, tâm cột trong cổ móng): 32 cột | ĐẠT |  |
| Kèo gối đúng mặt cột (đầu kèo tại mặt cột, dưới đỉnh cột): 26 đầu kèo | ĐẠT |  |
| Cửa lấp lỗ của đúng tường chủ, nằm trong tường: 32 cửa, 40 lỗ | ĐẠT |  |
| Nền xưởng: mặt trên ±0.000 | ĐẠT |  |
| Mặt mái (2) thuộc IfcRoof | ĐẠT |  |
| Xà gồ mái tựa lên mặt trên kèo (28 xà gồ) | ĐẠT | 0 xà gồ lệch |

Lệch hộp bao lớn nhất theo nhóm (mm): Cot 0.000, CotHoi 0.001, CuaDi 0.000, CuaSo 0.005, DamCauTruc 0.000, GiangCot 0.005, GiangMai 0.846, GiangMong 0.000, Keo 0.004, MaiTon 0.000, Mong 0.000, NenXuong 0.000, ThanhChong 0.416, ThanhChongXaGo 0.043, TuongTam 0.000, TuongXay 0.000, XaGoMai 0.003, XaGoTuong 0.000

Chưa xuất sang IFC: Máng xối, sênô, ống thoát nước mái. Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), cầu trục. Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).

