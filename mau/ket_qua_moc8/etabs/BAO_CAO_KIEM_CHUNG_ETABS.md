# BÁO CÁO KIỂM CHỨNG XUẤT ETABS (.e2k) – MỐC 8, LUỒNG B

> **CẢNH BÁO: THIẾT KẾ SƠ BỘ – KỸ SƯ KẾT CẤU PHẢI KIỂM TRA VÀ KÝ.** Tệp .e2k là mô hình phục vụ đối chiếu; mọi kết quả phải được kỹ sư có chứng chỉ hành nghề kiểm tra lại trước khi sử dụng.

Ngày lập: 12/12/2026. Nguồn mô hình: `mau/ket_qua_moc8/<mẫu>_KC_A1_DA-THIET-KE.json` (tiết diện ĐÃ TÍNH ở mốc 7, bản cuối của luồng A).

## 1. Tệp bàn giao (mỗi mẫu)

| Tệp | Nội dung |
|---|---|
| `<mẫu>.e2k` | Mô hình **không gian** toàn nhà: mọi khung ngang + dầm cầu trục, xà gồ mái, xà gồ tường (dọc nhà và tường hồi), thanh chống, giằng mái, giằng cột, dầm dọc văn phòng. Dùng để xem tổng thể và chạy phân tích 3D. |
| `<mẫu>_KHUNG-PHANG.e2k` | Chỉ các khung ngang, mỗi nút khóa chuyển vị và xoay ngoài mặt phẳng khung (RESTRAINT "UX RY RZ") – **đúng sơ đồ mà phần mềm đã giải ở mốc 6**. Dùng để đối chiếu số liệu chính xác. |
| `<mẫu>*_KY-VONG.json` | Giá trị kỳ vọng do phần mềm tự tính: nội lực đầu thanh từng trường hợp tải, bao TTGH1, chuyển vị, phản lực, tổng tải, hệ số tổ hợp. |
| `<mẫu>*_BANG-TEN.csv` | Bảng tra tên: phần tử sơ đồ ↔ tên thanh ETABS (C…) ↔ điểm/tầng. |
| `<mẫu>_nhat_ky.txt` | Nhật ký lệnh xuất + kết quả kiểm tra cấu trúc. |

Lệnh sinh: `nhaxuong etabs <mẫu>_KC_A1_DA-THIET-KE.json --xuat <mẫu>.e2k --khung-phang` (thêm `--pham-vi khung-phang` để chỉ xuất bản khung phẳng).

## 2. Nội dung tệp .e2k

- Đơn vị `KN M C`. Lưới trục X/Y theo trục kiến trúc; mỗi cao độ nút khác nhau là một tầng (gộp trong 0,1 mm, MERGETOL 0.0001).
- Vật liệu: thép CCT38 (E = 210 000 MPa, fy = 240 MPa, fu = 380 MPa); bê tông tra theo E (mẫu 3: B20, E = 27 500 MPa).
- Tiết diện: chữ I tổ hợp, đoạn vát nách chia nhiều đoạn I, chữ C, ống, thép góc/đôi góc, chữ nhật BTCT (tiền tố `BT`).
- Liên kết: cột ngàm/khớp chân theo mô hình; cấu kiện phụ (xà gồ, giằng, thanh chống, dầm cầu trục, dầm dọc) khớp hai đầu; khớp cột hồi, khớp đỉnh cột BTCT theo sơ đồ.
- Tải trọng: giá trị **tiêu chuẩn** từng trường hợp (TT1 đã gồm tải bản thân → `SELFWEIGHT 0`), hướng tổng thể theo chiều dài thật; hệ số γf × ψ nằm trong tổ hợp.
- Tổ hợp: toàn bộ tổ hợp của mốc 6 (`Linear Add`) + hai bao `BAO-TTGH1`, `BAO-TTGH2` (`Envelope`).

## 3. Phương pháp kiểm chứng (thực hiện trên đám mây)

1. **Kiểm tra cấu trúc** (`KiemTraE2k`, chạy kèm lệnh xuất): đủ các mục, tham chiếu tên hợp lệ, chiều cao tầng, không trùng, chỉ ký tự ASCII, dựng lại tọa độ mọi điểm và so với mô hình (lệch 0,000 mm), tổng tải từng pattern đọc từ tệp = tổng tải sơ đồ.
2. **Giải lại độc lập** (`tools/kiem_chung_e2k.py`): đọc **chính tệp .e2k** bằng bộ đọc riêng, dựng mô hình 3D trong PyNite (thư viện PTHH độc lập, không dùng chung mã với phần mềm), giải từng load pattern rồi so với KY-VONG.json: cân bằng, chuyển vị, phản lực, N, V, M.
3. **Đối chiếu nội lực thiết kế mốc 7**: tổ hợp lại kết quả PyNite theo hệ số tổ hợp ghi trong tệp, so với nội lực đã dùng để chọn tiết diện (KIEM-CHUNG-THEP.json cho thép, bảng TIET-DIEN-BTCT.xlsx cho BTCT).
4. **Đối chiếu tiết diện**: tiết diện đã chọn trong DA-THIET-KE.json phải có mặt và được gán trong tệp.
5. Bản không gian: chỉ kiểm tra ổn định + cân bằng và báo mức chênh nội lực so với sơ đồ phẳng (khác nhau là đương nhiên vì có làm việc không gian).

Kết quả chi tiết ở mục 6. **Tóm tắt: cả 3 mẫu ĐẠT** – bản khung phẳng trùng kết quả phần mềm tới ~1e-8 (tương đối); nội lực thiết kế thép trùng tới 5e-5 (do số liệu thiết kế làm tròn 4 chữ số); BTCT lệch ≤ 0,45 (làm tròn 2 chữ số trong bảng).

## 4. Cách đối chiếu khi mở trong ETABS (người dùng tự làm trên máy)

1. ETABS → **File › Import › ETABS .e2k Text File…** → chọn `<mẫu>_KHUNG-PHANG.e2k` (đối chiếu chính xác) hoặc `<mẫu>.e2k` (tổng thể).
2. Kiểm tra đơn vị góc dưới phải là **kN, m, C**.
3. Xem nhanh: số điểm/thanh trong *Display › Show Tables › Model Definition* so với dòng "Đọc lại tệp" ở mục 6; *Display › Load Assigns* để thấy tải.
4. **Analyze › Run Analysis** (không cần chỉnh Analysis Options; bản khung phẳng đã tự khóa ngoài mặt phẳng bằng gối tựa từng nút).
5. Kiểm tra tổng tải: *Display › Show Tables › Analysis Results › Base Reactions* – tổng FZ từng pattern bằng `tongTai` trong KY-VONG.json (và bảng tổng tải đầu mục 6).
6. Chọn khung điển hình (bảng mục 6 ghi số trục), *Display › Frame Forces › M33* với load case TT1, rồi với `BAO-TTGH1` → so với **bảng "Giá trị so tay trong ETABS"** ở mục 6 (cột ETABS line là tên thanh trong ETABS; tra thêm ở BANG-TEN.csv). Có thể xuất bảng *Element Forces – Frames* ra Excel để so hàng loạt với KY-VONG.json.
7. Quy ước dấu ETABS: P âm = nén (giống bảng); M3 dương căng thớ dưới theo trục 2 của thanh. Cột có ANG 90 nên M3 nằm trong mặt phẳng khung.
8. Mức chênh chấp nhận: ETABS mặc định kể biến dạng cắt và chia thanh tự động → chênh **≤ 1–2 %** là bình thường. Chênh lớn hơn ở một vài thanh: kiểm tra Release và tiết diện đoạn vát của thanh đó.

## 5. Điểm chưa chắc chắn và giới hạn

- **Cú pháp chưa thử trên ETABS thật** (trên đám mây không có ETABS và không tải được tệp mẫu chính thức). Các dòng ít chắc nhất: `SHAPE "Double Angle"` (tham số DIS), chữ C không có mép (`Channel`), dòng `$ PROGRAM INFORMATION`/phiên bản 21.0.0. Nếu ETABS báo lỗi ở dòng nào, gửi lại thông báo lỗi để sửa.
- Tải trùng trên cùng thanh/pattern đã được **cộng gộp thành một dòng** (tránh trường hợp ETABS "thay thế" thay vì "cộng thêm").
- Mô hình có nhiều "tầng" nhỏ (mỗi cao độ nút một tầng) – chỉ là cách biểu diễn hình học, không ảnh hưởng nội lực; không dùng các kết quả theo tầng (drift, story shear) của ETABS.
- Tải cầu trục được đặt lên **mọi khung đồng thời** như sơ đồ phẳng mốc 6 (mỗi khung tính riêng). Trong bản không gian điều này làm lực hãm dọc/ngang cộng dồn qua giằng – chỉ dùng bản khung phẳng để đối chiếu tải cầu trục.
- Bản không gian lệch so với sơ đồ phẳng ở khung đầu hồi và khung hai bên khe nhiệt (xà gồ tường hồi làm thanh chống trong mặt phẳng; giằng mái liên kết các khung) – xem bảng mục 6. Đây là khác biệt mô hình, không phải lỗi xuất.
- **Không xuất**: thanh chống xà gồ (sag rod), sàn/tấm, móng, tính chất "chỉ chịu kéo" của giằng (giằng xuất như thanh thường), tải động/động đất.

## 6. Kết quả kiểm chứng chi tiết

### Mẫu: mau1_thep_1nhip_24x72

### `mau1_thep_1nhip_24x72_KHUNG-PHANG.e2k` – phạm vi KHUNG PHẲNG

Đọc lại tệp: 16 tầng, 251 điểm, 387 nút, 374 thanh, 8 tiết diện, 387 nút có gối/ràng buộc, 15 load pattern, 364 tải nút, 5536 tải thanh, 596 tổ hợp.
Giải PyNite 15 trường hợp: 4.5 s; kiểm tra ổn định (ma trận độ cứng): đạt.

So 11220 cặp đầu thanh × trường hợp, 387 nút khung × 15 trường hợp:

| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |
|---|---|---|---|
| Cân bằng tổng thể ΣR + ΣF (kN) | 2.36e-10 | +0.0000 | 1.0000 |
| Chuyển vị nút uY (mm) | 4.27e-09 | -0.0000 | -0.1701 |
| Chuyển vị nút uZ (mm) | 9.64e-10 | -0.0000 | 1.7663 |
| Phản lực RY (kN) | 7.54e-09 | +0.0000 | 0.1932 |
| Phản lực RZ (kN) | 4.84e-09 | -0.0000 | 0.2980 |
| Phản lực M (kNm) | 3.44e-09 | -0.0000 | 4.4599 |
| Lực dọc N (kN) | 4.95e-09 | +0.0000 | -0.2980 |
| |Lực cắt V| (kN) | 7.62e-09 | +0.0000 | 0.1932 |
| |Mô men M| (kNm) | 8.09e-09 | -0.0000 | -2.3198 |

**Kết luận: ĐẠT** – ngưỡng sai số tương đối 1e-06 (so với max(1, |giá trị|)).

**Đối chiếu nội lực thiết kế mốc 7** – nguồn: KIEM-CHUNG-THEP.json (mốc 7 luồng A: nội lực các tổ hợp nguy hiểm tại các điểm kiểm tra trùng đầu thanh); bỏ qua K-A-B (thiết kế đánh vị trí theo cấu kiện gộp, không trùng đầu thanh sơ đồ – đã so qua nội lực đầu thanh ở bảng trên).

430 bộ (điểm × tổ hợp) – N, M, V tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: sai số tương đối lớn nhất 4.38e-05 (K-1 C-A s=5.6 THCB272, N: thiết kế -0.279, từ .e2k -0.279).
- K-1 C-A s=0 THCB024: thiết kế N = -9.81 kN, M = 58.13 kNm → từ .e2k N = -9.81 kN, M = 58.14 kNm
- K-1 C-A s=0 THCB025: thiết kế N = -18.52 kN, M = 47.32 kNm → từ .e2k N = -18.52 kN, M = 47.32 kNm
- K-1 C-A s=0 THCB026: thiết kế N = 12.19 kN, M = 40.00 kNm → từ .e2k N = 12.19 kN, M = 40.00 kNm
- Ngưỡng 0.0001 (tương đối; số liệu thiết kế ghi 4 chữ số thập phân): **ĐẠT**

**Đối chiếu tiết diện** với tiết diện đã chọn trong `mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json` (mục ketCau):

| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |
|---|---|---|---|
| Cột biên | I400x250x6x12 | có, được gán cho thanh | ĐẠT |
| Cột hồi | I300x150x6x8 | có, được gán cho thanh | ĐẠT |
| Kèo | I550x150x5x8 | có, được gán cho thanh | ĐẠT |
| Nách (đầu vát) | I800x150x5x8 | đoạn vát h = 581.25, 643.75, 680.755, 712.005, 768.75 mm (trong khoảng 550–800) | ĐẠT |
| Dầm cầu trục | I350x200x8x12 | chỉ có trong bản không gian | – |

**Giá trị để so khi mở trong ETABS – khung điển hình trục 7** (bộ giải phần mềm; N kéo +, kN; M trong mặt phẳng khung, kNm, so trị tuyệt đối với M3 của ETABS vì dấu phụ thuộc trục địa phương). Đường ETABS và đầu thanh tra theo nhãn trong tệp; "I" là đầu dưới (cột) / đầu có Y nhỏ hơn hoặc thấp hơn (kèo).

| Cấu kiện | Đường ETABS | Đầu | N TT1 | M TT1 | N GIO1 | M GIO1 | Bao TTGH I: M max (tổ hợp) | M min (tổ hợp) |
|---|---|---|---|---|---|---|---|---|
| C-A-1 | C64 | 118@Base | -23.33 | 21.53 | 45.98 | -131.80 | 125.95 (THCB161) | -249.13 (THCL001) |
| C-A-1 | C66 | 118@Z5000 | -18.51 | -17.03 | 45.98 | 63.76 | 112.49 (THCL001) | -111.34 (THCB035) |
| C-A-2 | C67 | 118@Z5000 | -13.71 | -13.19 | 45.98 | 63.76 | 152.95 (THCB038) | -62.73 (THCB001) |
| C-A-2 | C68 | 118@Z7743_6 | -10.76 | -33.34 | 45.98 | 142.82 | 262.83 (THCB038) | -150.20 (THCB033) |
| C-B-1 | C69 | 134@Base | -23.33 | -21.53 | 38.65 | 19.17 | 249.13 (THCL003) | -125.95 (THCB135) |
| C-B-1 | C71 | 134@Z5000 | -18.51 | 17.03 | 38.65 | -47.49 | 111.34 (THCB036) | -112.49 (THCL003) |
| C-B-2 | C72 | 134@Z5000 | -13.71 | 13.19 | 38.65 | -47.49 | 62.73 (THCB001) | -152.95 (THCB049) |
| C-B-2 | C73 | 134@Z7743_6 | -10.76 | 33.34 | 38.65 | -106.26 | 150.20 (THCB030) | -262.83 (THCB049) |
| K1-VM | D111 | 117@Z7673_6 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB180) | 0.00 (THCB046) |
| K1-VM | D111 | 118@Z7743_6 | 0.03 | -0.10 | 0.00 | 1.38 | 2.73 (THCL001) | -0.80 (THCB030) |
| K-A-B-1 | D112 | 118@Z7743_6 | -8.32 | -33.44 | 29.44 | 144.20 | 265.51 (THCB038) | -151.00 (THCB033) |
| K-A-B-1 | D116 | 123@Z8003_6 | -8.10 | -11.82 | 29.44 | 58.06 | 114.17 (THCB038) | -57.48 (THCB033) |
| K-A-B-2 | D117 | 123@Z8003_6 | -8.10 | -11.82 | 29.44 | 58.06 | 114.17 (THCB038) | -57.48 (THCB033) |
| K-A-B-2 | D119 | 126@Z8923_6 | -7.31 | 17.91 | 29.44 | -66.63 | 78.21 (THCB001) | -117.43 (THCB038) |
| K-A-B-3 | D120 | 126@Z8923_6 | -7.31 | 17.91 | 29.10 | -66.63 | 78.21 (THCB001) | -117.43 (THCB038) |
| K-A-B-3 | D122 | 129@Z8003_6 | -8.10 | -11.82 | 29.10 | 30.00 | 114.17 (THCB049) | -57.48 (THCB030) |
| K-A-B-4 | D123 | 129@Z8003_6 | -8.10 | -11.82 | 29.10 | 30.00 | 114.17 (THCB049) | -57.48 (THCB030) |
| K-A-B-4 | D127 | 134@Z7743_6 | -8.32 | -33.44 | 29.10 | 107.06 | 265.51 (THCB049) | -151.00 (THCB030) |
| K2-VM | D128 | 134@Z7743_6 | 0.03 | -0.10 | 0.00 | 0.79 | 2.73 (THCL003) | -0.80 (THCB030) |
| K2-VM | D128 | 135@Z7673_6 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB001) | 0.00 (THCB042) |


### `mau1_thep_1nhip_24x72.e2k` – phạm vi KHÔNG GIAN

Đọc lại tệp: 36 tầng, 481 điểm, 791 nút, 1318 thanh, 15 tiết diện, 32 nút có gối/ràng buộc, 15 load pattern, 364 tải nút, 11338 tải thanh, 596 tổ hợp.
Giải PyNite 15 trường hợp: 4.1 s; kiểm tra ổn định (ma trận độ cứng): đạt.

So 11220 cặp đầu thanh × trường hợp, 387 nút khung × 15 trường hợp:

| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |
|---|---|---|---|
| Cân bằng tổng thể ΣR + ΣF (kN) | 6.09e-10 | -0.0000 | 1.0000 |
| Chuyển vị nút uY (mm) | 4.13e-01 | -0.4128 | 0.6978 |
| Chuyển vị nút uZ (mm) | 1.26e-01 | +0.1260 | 0.1484 |
| Phản lực RY (kN) | 1.04e+00 | +1.0417 | -0.0000 |
| Phản lực RZ (kN) | 6.09e-01 | -0.6089 | 0.2980 |
| Phản lực M (kNm) | 8.88e-01 | -2.3868 | 2.6871 |
| Lực dọc N (kN) | 1.68e+00 | +2.7549 | 1.6378 |
| |Lực cắt V| (kN) | 2.75e+00 | +2.7487 | 0.8272 |
| |Mô men M| (kNm) | 2.41e+00 | +2.4063 | 0.1566 |

Phạm vi không gian: lệch là ảnh hưởng không gian thật (xà gồ, thanh chống, giằng nối các khung) – không phải lỗi tệp; cân bằng tổng thể phải đạt. Bảng trên chia cho max(1, |giá trị|) nên phóng đại lệch ở giá trị nhỏ; bảng dưới chia cho giá trị lớn nhất của cùng đại lượng trong cùng khung, cùng trường hợp (|Δ| / max|·|):

| Đại lượng | Khung điển hình 7 – lớn nhất | Mọi khung – trung vị | Mọi khung – lớn nhất (khung, trường hợp) |
|---|---|---|---|
| Mô men M | 0.0 % | 0.0 % | 48.3 % (13, GIO8) |
| Lực dọc N | 0.0 % | 0.0 % | 92.5 % (13, CT1-HT) |
| Chuyển vị nút | 0.0 % | 0.0 % | 59.5 % (1, GIO8) |

**Kết luận: ĐẠT** – mô hình ổn định, cân bằng tổng thể sai số 6.1e-10.

**Đối chiếu nội lực thiết kế mốc 7** – nguồn: KIEM-CHUNG-THEP.json (mốc 7 luồng A: nội lực các tổ hợp nguy hiểm tại các điểm kiểm tra trùng đầu thanh); bỏ qua K-A-B (thiết kế đánh vị trí theo cấu kiện gộp, không trùng đầu thanh sơ đồ – đã so qua nội lực đầu thanh ở bảng trên).

430 bộ (điểm × tổ hợp) – N, M, V tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: sai số tương đối lớn nhất 1.00e+01 (K-1 C-A s=5.6 THCB266, V: thiết kế -1.033, từ .e2k 11.360).
- K-1 C-A s=0 THCB024: thiết kế N = -9.81 kN, M = 58.13 kNm → từ .e2k N = -9.67 kN, M = 57.41 kNm
- K-1 C-A s=0 THCB025: thiết kế N = -18.52 kN, M = 47.32 kNm → từ .e2k N = -17.54 kN, M = 51.80 kNm
- K-1 C-A s=0 THCB026: thiết kế N = 12.19 kN, M = 40.00 kNm → từ .e2k N = 8.93 kN, M = 20.27 kNm
- Phạm vi không gian (chỉ để biết): |ΔM| / max|M| của các điểm thiết kế: trung vị 0.8 %, lớn nhất 11.2 %. Thiết kế mốc 7 dùng khung phẳng; so sánh đúng là bản KHUNG PHẲNG.

**Đối chiếu tiết diện** với tiết diện đã chọn trong `mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json` (mục ketCau):

| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |
|---|---|---|---|
| Cột biên | I400x250x6x12 | có, được gán cho thanh | ĐẠT |
| Cột hồi | I300x150x6x8 | có, được gán cho thanh | ĐẠT |
| Kèo | I550x150x5x8 | có, được gán cho thanh | ĐẠT |
| Nách (đầu vát) | I800x150x5x8 | đoạn vát h = 581.25, 643.75, 680.755, 712.005, 768.75 mm (trong khoảng 550–800) | ĐẠT |
| Dầm cầu trục | I350x200x8x12 | có, được gán cho thanh | ĐẠT |


### Mẫu: mau2_thep_2nhip_2x30x120

### `mau2_thep_2nhip_2x30x120_KHUNG-PHANG.e2k` – phạm vi KHUNG PHẲNG

Đọc lại tệp: 25 tầng, 866 điểm, 1318 nút, 1340 thanh, 11 tiết diện, 1318 nút có gối/ràng buộc, 20 load pattern, 792 tải nút, 18698 tải thanh, 8144 tổ hợp.
Giải PyNite 20 trường hợp: 23.9 s; kiểm tra ổn định (ma trận độ cứng): đạt.

So 53600 cặp đầu thanh × trường hợp, 1318 nút khung × 20 trường hợp:

| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |
|---|---|---|---|
| Cân bằng tổng thể ΣR + ΣF (kN) | 6.56e-10 | -0.0000 | 1.0000 |
| Chuyển vị nút uY (mm) | 2.36e-09 | +0.0000 | 1.4846 |
| Chuyển vị nút uZ (mm) | 2.66e-09 | -0.0000 | -2.9772 |
| Phản lực RY (kN) | 3.25e-09 | -0.0000 | -2.3792 |
| Phản lực RZ (kN) | 2.58e-09 | +0.0000 | 6.7499 |
| Phản lực M (kNm) | 3.11e-08 | +0.0000 | -0.5919 |
| Lực dọc N (kN) | 8.14e-09 | +0.0000 | -0.4847 |
| |Lực cắt V| (kN) | 4.80e-09 | -0.0000 | 0.8148 |
| |Mô men M| (kNm) | 3.07e-08 | -0.0000 | 0.5919 |

**Kết luận: ĐẠT** – ngưỡng sai số tương đối 1e-06 (so với max(1, |giá trị|)).

**Đối chiếu nội lực thiết kế mốc 7** – nguồn: KIEM-CHUNG-THEP.json (mốc 7 luồng A: nội lực các tổ hợp nguy hiểm tại các điểm kiểm tra trùng đầu thanh); bỏ qua K-A-B (thiết kế đánh vị trí theo cấu kiện gộp, không trùng đầu thanh sơ đồ – đã so qua nội lực đầu thanh ở bảng trên).

874 bộ (điểm × tổ hợp) – N, M, V tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: sai số tương đối lớn nhất 4.65e-05 (K-1 C-A s=7.1 THCB3439, M: thiết kế 0.594, từ .e2k 0.594).
- K-1 C-A s=0 THCB232: thiết kế N = 15.48 kN, M = -135.77 kNm → từ .e2k N = 15.48 kN, M = -135.77 kNm
- K-1 C-A s=0 THCB236: thiết kế N = -122.14 kN, M = -114.55 kNm → từ .e2k N = -122.14 kN, M = -114.55 kNm
- K-1 C-A s=0 THCB238: thiết kế N = -121.03 kN, M = -110.17 kNm → từ .e2k N = -121.03 kN, M = -110.17 kNm
- Ngưỡng 0.0001 (tương đối; số liệu thiết kế ghi 4 chữ số thập phân): **ĐẠT**

**Đối chiếu tiết diện** với tiết diện đã chọn trong `mau2_thep_2nhip_2x30x120_KC_A1_DA-THIET-KE.json` (mục ketCau):

| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |
|---|---|---|---|
| Cột biên | I550x300x8x12 | có, được gán cho thanh | ĐẠT |
| Cột giữa | I500x250x8x10 | có, được gán cho thanh | ĐẠT |
| Cột hồi | I400x150x6x12 | có, được gán cho thanh | ĐẠT |
| Kèo | I750x200x6x8 | có, được gán cho thanh | ĐẠT |
| Nách (đầu vát) | I950x200x6x8 | đoạn vát h = 775, 818.044, 825, 843.044, 875, 925 mm (trong khoảng 750–950) | ĐẠT |
| Dầm cầu trục | I350x200x10x20 | chỉ có trong bản không gian | – |

**Giá trị để so khi mở trong ETABS – khung điển hình trục 9** (bộ giải phần mềm; N kéo +, kN; M trong mặt phẳng khung, kNm, so trị tuyệt đối với M3 của ETABS vì dấu phụ thuộc trục địa phương). Đường ETABS và đầu thanh tra theo nhãn trong tệp; "I" là đầu dưới (cột) / đầu có Y nhỏ hơn hoặc thấp hơn (kèo).

| Cấu kiện | Đường ETABS | Đầu | N TT1 | M TT1 | N GIO1 | M GIO1 | Bao TTGH I: M max (tổ hợp) | M min (tổ hợp) |
|---|---|---|---|---|---|---|---|---|
| C-A-1 | C151 | 318@Base | -36.64 | 42.07 | 54.70 | -208.62 | 208.02 (THCB1743) | -414.00 (THCB232) |
| C-A-1 | C153 | 318@Z6500 | -28.33 | -27.62 | 54.70 | 85.12 | 148.66 (THCB1795) | -174.47 (THCB159) |
| C-A-2 | C154 | 318@Z6500 | -21.13 | -22.40 | 54.70 | 85.12 | 215.85 (THCB2341) | -104.52 (THCB088) |
| C-A-2 | C155 | 318@Z10150_6 | -16.22 | -60.09 | 54.70 | 207.69 | 373.86 (THCB2365) | -243.60 (THCB107) |
| C-B-1 | C156 | 336@Base | -56.47 | 0.00 | 99.82 | -51.59 | 205.51 (THCB1939) | -205.51 (THCB1836) |
| C-B-1 | C157 | 336@Z6500 | -51.51 | 0.00 | 99.82 | 10.56 | 155.26 (THCB2965) | -155.26 (THCB3046) |
| C-B-2 | C158 | 336@Z6500 | -37.11 | 0.00 | 99.82 | 10.56 | 158.21 (THCB3013) | -158.21 (THCB2998) |
| C-B-2 | C159 | 336@Z10123_1 | -34.35 | 0.00 | 99.82 | 43.91 | 222.17 (THCB644) | -222.17 (THCB875) |
| C-C-1 | C160 | 354@Base | -36.64 | -42.07 | 45.73 | 34.11 | 414.00 (THCB279) | -208.02 (THCB1653) |
| C-C-1 | C162 | 354@Z6500 | -28.33 | 27.62 | 45.73 | -63.16 | 174.47 (THCB175) | -148.66 (THCB1908) |
| C-C-2 | C163 | 354@Z6500 | -21.13 | 22.40 | 45.73 | -63.16 | 104.52 (THCB111) | -215.85 (THCB2505) |
| C-C-2 | C164 | 354@Z10150_6 | -16.22 | 60.09 | 45.73 | -152.06 | 243.60 (THCB116) | -373.86 (THCB2553) |
| K1-VM | D341 | 317@Z10073_1 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB2548) | 0.00 (THCB2442) |
| K1-VM | D341 | 318@Z10150_6 | 0.03 | -0.13 | 0.00 | 1.59 | 3.13 (THCL001) | -0.97 (THCB149) |
| K-A-B-1 | D342 | 318@Z10150_6 | -11.80 | -60.22 | 34.36 | 209.28 | 376.93 (THCB2365) | -244.58 (THCB107) |
| K-A-B-1 | D346 | 323@Z10478_1 | -11.45 | -19.02 | 34.36 | 79.28 | 156.31 (THCB2371) | -86.45 (THCB107) |
| K-A-B-2 | D347 | 323@Z10478_1 | -11.45 | -19.02 | 34.36 | 79.28 | 156.31 (THCB2371) | -86.45 (THCB107) |
| K-A-B-2 | D350 | 328@Z11623_1 | -10.08 | 33.16 | 30.17 | -99.10 | 149.94 (THCB088) | -190.22 (THCB1935) |
| K-A-B-3 | D351 | 328@Z11623_1 | -10.22 | 33.16 | 30.42 | -99.10 | 149.94 (THCB088) | -190.22 (THCB1935) |
| K-A-B-3 | D353 | 332@Z10448_1 | -11.62 | -38.15 | 29.40 | 99.65 | 236.21 (THCB299) | -150.92 (THCB136) |
| K-A-B-4 | D354 | 332@Z10448_1 | -11.62 | -38.15 | 29.40 | 99.65 | 236.21 (THCB299) | -150.92 (THCB136) |
| K-A-B-4 | D357 | 336@Z10123_1 | -11.97 | -84.43 | 29.40 | 230.19 | 474.13 (THCB299) | -326.52 (THCB136) |
| K-B-C-1 | D358 | 336@Z10123_1 | -11.97 | -84.43 | 39.02 | 274.10 | 474.13 (THCB236) | -326.52 (THCB135) |
| K-B-C-1 | D361 | 340@Z10448_1 | -11.62 | -38.15 | 39.02 | 131.69 | 236.21 (THCB236) | -150.92 (THCB135) |
| K-B-C-2 | D362 | 340@Z10448_1 | -11.62 | -38.15 | 39.02 | 131.69 | 236.21 (THCB236) | -150.92 (THCB135) |
| K-B-C-2 | D364 | 344@Z11623_1 | -10.22 | 33.16 | 34.83 | -102.32 | 149.94 (THCB111) | -190.22 (THCB1768) |
| K-B-C-3 | D365 | 344@Z11623_1 | -10.08 | 33.16 | 34.29 | -102.32 | 149.94 (THCB111) | -190.22 (THCB1768) |
| K-B-C-3 | D368 | 349@Z10478_1 | -11.45 | -19.02 | 33.27 | 37.09 | 156.31 (THCB2547) | -86.45 (THCB116) |
| K-B-C-4 | D369 | 349@Z10478_1 | -11.45 | -19.02 | 33.27 | 37.09 | 156.31 (THCB2547) | -86.45 (THCB116) |
| K-B-C-4 | D373 | 354@Z10150_6 | -11.80 | -60.22 | 33.27 | 152.99 | 376.93 (THCB2553) | -244.58 (THCB116) |
| K4-VM | D374 | 354@Z10150_6 | 0.03 | -0.13 | 0.00 | 0.93 | 3.13 (THCL003) | -0.97 (THCB115) |
| K4-VM | D374 | 355@Z10073_1 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB113) | 0.00 (THCB248) |
| CTD1-T | C165 | 327@Z11473_1 | -0.76 | 0.00 | 8.22 | 0.00 | 0.00 (THCB001) | 0.00 (THCB001) |
| CTD1-T | C165 | 327@Z13076_5 | -0.76 | -0.20 | 8.22 | 3.90 | 7.85 (THCL001) | -3.35 (THCB2031) |
| CTD1-P | C166 | 329@Z11473_1 | -0.76 | 0.00 | 5.56 | 0.00 | 0.00 (THCB001) | 0.00 (THCB001) |
| CTD1-P | C166 | 329@Z13076_5 | -0.76 | 0.20 | 5.56 | 0.09 | 3.36 (THCB1887) | -7.86 (THCL003) |
| CTM1-T | D375 | 326@Z13051_5 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB676) | 0.00 (THCB1800) |
| CTM1-T | D376 | 328@Z13201_5 | -0.12 | 0.24 | 2.15 | -2.00 | 1.81 (THCB088) | -3.79 (THCL001) |
| CTM1-P | D377 | 328@Z13201_5 | -0.12 | 0.24 | 1.93 | -2.00 | 1.81 (THCB088) | -3.79 (THCL001) |
| CTM1-P | D378 | 330@Z13051_5 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB2616) | 0.00 (THCB2662) |
| CTD2-T | C167 | 343@Z11473_1 | -0.76 | 0.00 | 8.22 | 0.00 | 0.00 (THCB001) | 0.00 (THCB001) |
| CTD2-T | C167 | 343@Z13076_5 | -0.76 | -0.20 | 8.22 | 3.90 | 7.86 (THCL001) | -3.36 (THCB2032) |
| CTD2-P | C168 | 345@Z11473_1 | -0.76 | 0.00 | 5.56 | 0.00 | 0.00 (THCB001) | 0.00 (THCB001) |
| CTD2-P | C168 | 345@Z13076_5 | -0.76 | 0.20 | 5.56 | 0.08 | 3.35 (THCB1888) | -7.85 (THCL003) |
| CTM2-T | D379 | 342@Z13051_5 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB922) | 0.00 (THCB1840) |
| CTM2-T | D380 | 344@Z13201_5 | -0.12 | 0.24 | 2.16 | -2.00 | 1.81 (THCB111) | -3.79 (THCL003) |
| CTM2-P | D381 | 344@Z13201_5 | -0.12 | 0.24 | 1.93 | -2.00 | 1.81 (THCB111) | -3.79 (THCL003) |
| CTM2-P | D382 | 346@Z13051_5 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB1881) | 0.00 (THCB1924) |


### `mau2_thep_2nhip_2x30x120.e2k` – phạm vi KHÔNG GIAN

Đọc lại tệp: 55 tầng, 1738 điểm, 2678 nút, 4320 thanh, 17 tiết diện, 78 nút có gối/ràng buộc, 20 load pattern, 792 tải nút, 37150 tải thanh, 8144 tổ hợp.
Giải PyNite 20 trường hợp: 20.9 s; kiểm tra ổn định (ma trận độ cứng): đạt.

So 53600 cặp đầu thanh × trường hợp, 1318 nút khung × 20 trường hợp:

| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |
|---|---|---|---|
| Cân bằng tổng thể ΣR + ΣF (kN) | 5.17e-08 | +0.0000 | 1.0000 |
| Chuyển vị nút uY (mm) | 2.73e+00 | +2.8099 | 1.0299 |
| Chuyển vị nút uZ (mm) | 1.57e+00 | +1.5658 | 0.7377 |
| Phản lực RY (kN) | 2.67e+00 | +2.6675 | -0.0000 |
| Phản lực RZ (kN) | 2.08e+00 | -2.2406 | -1.0750 |
| Phản lực M (kNm) | 6.00e+00 | -6.0048 | -0.5919 |
| Lực dọc N (kN) | 8.48e+00 | +8.4829 | -0.6608 |
| |Lực cắt V| (kN) | 3.10e+00 | +3.1029 | 0.0000 |
| |Mô men M| (kNm) | 6.00e+00 | +6.0048 | 0.5919 |

Phạm vi không gian: lệch là ảnh hưởng không gian thật (xà gồ, thanh chống, giằng nối các khung) – không phải lỗi tệp; cân bằng tổng thể phải đạt. Bảng trên chia cho max(1, |giá trị|) nên phóng đại lệch ở giá trị nhỏ; bảng dưới chia cho giá trị lớn nhất của cùng đại lượng trong cùng khung, cùng trường hợp (|Δ| / max|·|):

| Đại lượng | Khung điển hình 9 – lớn nhất | Mọi khung – trung vị | Mọi khung – lớn nhất (khung, trường hợp) |
|---|---|---|---|
| Mô men M | 0.0 % | 0.0 % | 160.4 % (11 (trái khe), CT2-HT) |
| Lực dọc N | 0.0 % | 0.0 % | 375.1 % (11 (trái khe), CT1-HT) |
| Chuyển vị nút | 0.0 % | 0.0 % | 259.7 % (11 (trái khe), CT2-HP) |

**Kết luận: ĐẠT** – mô hình ổn định, cân bằng tổng thể sai số 5.2e-08.

**Đối chiếu nội lực thiết kế mốc 7** – nguồn: KIEM-CHUNG-THEP.json (mốc 7 luồng A: nội lực các tổ hợp nguy hiểm tại các điểm kiểm tra trùng đầu thanh); bỏ qua K-A-B (thiết kế đánh vị trí theo cấu kiện gộp, không trùng đầu thanh sơ đồ – đã so qua nội lực đầu thanh ở bảng trên).

874 bộ (điểm × tổ hợp) – N, M, V tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: sai số tương đối lớn nhất 1.15e+01 (K-1 C-A s=10.4006 THCB256, V: thiết kế 0.328, từ .e2k -11.852).
- K-1 C-A s=0 THCB232: thiết kế N = 15.48 kN, M = -135.77 kNm → từ .e2k N = 14.64 kN, M = -115.88 kNm
- K-1 C-A s=0 THCB236: thiết kế N = -122.14 kN, M = -114.55 kNm → từ .e2k N = -123.08 kN, M = -105.31 kNm
- K-1 C-A s=0 THCB238: thiết kế N = -121.03 kN, M = -110.17 kNm → từ .e2k N = -122.54 kN, M = -103.80 kNm
- Phạm vi không gian (chỉ để biết): |ΔM| / max|M| của các điểm thiết kế: trung vị 0.9 %, lớn nhất 9.5 %. Thiết kế mốc 7 dùng khung phẳng; so sánh đúng là bản KHUNG PHẲNG.

**Đối chiếu tiết diện** với tiết diện đã chọn trong `mau2_thep_2nhip_2x30x120_KC_A1_DA-THIET-KE.json` (mục ketCau):

| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |
|---|---|---|---|
| Cột biên | I550x300x8x12 | có, được gán cho thanh | ĐẠT |
| Cột giữa | I500x250x8x10 | có, được gán cho thanh | ĐẠT |
| Cột hồi | I400x150x6x12 | có, được gán cho thanh | ĐẠT |
| Kèo | I750x200x6x8 | có, được gán cho thanh | ĐẠT |
| Nách (đầu vát) | I950x200x6x8 | đoạn vát h = 775, 818.044, 825, 843.044, 875, 925 mm (trong khoảng 750–950) | ĐẠT |
| Dầm cầu trục | I350x200x10x20 | có, được gán cho thanh | ĐẠT |


### Mẫu: mau3_btct_18x54_van_phong

### `mau3_btct_18x54_van_phong_KHUNG-PHANG.e2k` – phạm vi KHUNG PHẲNG

Đọc lại tệp: 10 tầng, 139 điểm, 219 nút, 211 thanh, 5 tiết diện, 219 nút có gối/ràng buộc, 15 load pattern, 242 tải nút, 2799 tải thanh, 194 tổ hợp.
Giải PyNite 15 trường hợp: 2.4 s; kiểm tra ổn định (ma trận độ cứng): đạt.

So 6330 cặp đầu thanh × trường hợp, 219 nút khung × 15 trường hợp:

| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |
|---|---|---|---|
| Cân bằng tổng thể ΣR + ΣF (kN) | 1.70e-09 | -0.0000 | 1.0000 |
| Chuyển vị nút uY (mm) | 2.30e-09 | -0.0000 | -0.6037 |
| Chuyển vị nút uZ (mm) | 1.16e-09 | -0.0000 | -0.8064 |
| Phản lực RY (kN) | 8.32e-10 | +0.0000 | 0.8594 |
| Phản lực RZ (kN) | 2.94e-09 | +0.0000 | 2.5052 |
| Phản lực M (kNm) | 1.44e-09 | -0.0000 | -1.1551 |
| Lực dọc N (kN) | 7.84e-09 | -0.0000 | -0.7438 |
| |Lực cắt V| (kN) | 7.80e-08 | +0.0000 | 0.1010 |
| |Mô men M| (kNm) | 2.85e-09 | +0.0000 | 0.0026 |

**Kết luận: ĐẠT** – ngưỡng sai số tương đối 1e-06 (so với max(1, |giá trị|)).

**Đối chiếu nội lực thiết kế mốc 7** – nguồn: TIET-DIEN-BTCT.xlsx cột "Chi phối" (mốc 7 luồng B, giá trị làm tròn 1 kN / 1 kNm).

3 bộ (điểm × tổ hợp) – N, M tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: lệch tuyệt đối lớn nhất 0.450 kN / kNm (K-7 C-A z=0 THCL002, M: thiết kế -107.000, từ .e2k -107.450).
- K-7 C-A z=0 THCL002: thiết kế N = -60.00 kN, M = -107.00 kNm → từ .e2k N = -60.28 kN, M = -107.45 kNm
- K-1 CH-A' z=0 THCB012: thiết kế N = -209.00 kN, M = 0.00 kNm → từ .e2k N = -208.56 kN, M = 0.00 kNm
- K-2 CVP-A' z=4.1 THCB086: thiết kế N = -357.00 kN, M = 23.00 kNm → từ .e2k N = -357.14 kN, M = 22.91 kNm
- Ngưỡng 0,5 kN / kNm (bảng thiết kế làm tròn tới 1 kN / 1 kNm): **ĐẠT**

**Đối chiếu tiết diện** với tiết diện đã chọn trong `mau3_btct_18x54_van_phong_KC_A1_DA-THIET-KE.json` (mục ketCau):

| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |
|---|---|---|---|
| Cột biên | BT300x400 | có, được gán cho thanh | ĐẠT |
| Cột hồi | BT200x200 | có, được gán cho thanh | ĐẠT |
| Kèo | BT250x1000 | có, được gán cho thanh | ĐẠT |
| Cột văn phòng | BT200x250 | có, được gán cho thanh | ĐẠT |
| Dầm văn phòng | BT200x700 | có, được gán cho thanh | ĐẠT |

**Giá trị để so khi mở trong ETABS – khung điển hình trục 7** (bộ giải phần mềm; N kéo +, kN; M trong mặt phẳng khung, kNm, so trị tuyệt đối với M3 của ETABS vì dấu phụ thuộc trục địa phương). Đường ETABS và đầu thanh tra theo nhãn trong tệp; "I" là đầu dưới (cột) / đầu có Y nhỏ hơn hoặc thấp hơn (kèo).

| Cấu kiện | Đường ETABS | Đầu | N TT1 | M TT1 | N GIO1 | M GIO1 | Bao TTGH I: M max (tổ hợp) | M min (tổ hợp) |
|---|---|---|---|---|---|---|---|---|
| C-A | C55 | 97@Base | -5.64 | 0.35 | 17.06 | -48.40 | 104.83 (THCB023) | -107.45 (THCL002) |
| C-A | C57 | 97@Z6724_4 | -3.94 | 0.00 | 17.06 | 0.00 | 0.00 (THCB023) | 0.00 (THCL001) |
| C-B | C58 | 105@Base | -5.64 | -0.35 | 15.40 | -45.98 | 107.45 (THCL004) | -104.83 (THCB021) |
| C-B | C60 | 105@Z6724_4 | -3.94 | 0.00 | 15.40 | 0.00 | 0.00 (THCL003) | 0.00 (THCB022) |
| K1-VM | D71 | 96@Z6716_9 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB004) | 0.00 (THCL003) |
| K1-VM | D71 | 97@Z6724_4 | 0.00 | -0.00 | 0.00 | 0.00 | 0.01 (THCL001) | -0.00 (THCB001) |
| K-A-B-1 | D72 | 97@Z6724_4 | -0.60 | -0.00 | 2.82 | 0.00 | 0.01 (THCL001) | -0.00 (THCB001) |
| K-A-B-1 | D75 | 101@Z8044_4 | -0.05 | 16.38 | 2.82 | -66.33 | 393.09 (THCB001) | 107.96 (THCL003) |
| K-A-B-2 | D76 | 101@Z8044_4 | -0.05 | 16.38 | 2.68 | -66.33 | 393.09 (THCB001) | 107.96 (THCL003) |
| K-A-B-2 | D79 | 105@Z6724_4 | -0.60 | -0.00 | 2.68 | 0.00 | 0.01 (THCL003) | -0.00 (THCB001) |
| K2-VM | D80 | 105@Z6724_4 | 0.00 | -0.00 | 0.00 | 0.00 | 0.01 (THCL003) | -0.00 (THCB001) |
| K2-VM | D80 | 106@Z6716_9 | 0.00 | 0.00 | 0.00 | 0.00 | 0.00 (THCB003) | 0.00 (THCB022) |


### `mau3_btct_18x54_van_phong.e2k` – phạm vi KHÔNG GIAN

Đọc lại tệp: 29 tầng, 337 điểm, 557 nút, 892 thanh, 10 tiết diện, 28 nút có gối/ràng buộc, 15 load pattern, 242 tải nút, 8057 tải thanh, 194 tổ hợp.
Giải PyNite 15 trường hợp: 3.0 s; kiểm tra ổn định (ma trận độ cứng): đạt.

So 6330 cặp đầu thanh × trường hợp, 219 nút khung × 15 trường hợp:

| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |
|---|---|---|---|
| Cân bằng tổng thể ΣR + ΣF (kN) | 5.63e-08 | -0.0000 | 1.0000 |
| Chuyển vị nút uY (mm) | 4.13e-01 | -0.4127 | 0.3302 |
| Chuyển vị nút uZ (mm) | 9.72e-02 | -0.1231 | 1.2654 |
| Phản lực RY (kN) | 3.39e+00 | +3.3875 | -0.7273 |
| Phản lực RZ (kN) | 1.74e-01 | -0.8337 | -4.7798 |
| Phản lực M (kNm) | 1.64e+00 | -8.6335 | 5.2546 |
| Lực dọc N (kN) | 1.44e+01 | -14.4015 | -0.7193 |
| |Lực cắt V| (kN) | 1.46e+01 | +14.5626 | -0.7273 |
| |Mô men M| (kNm) | 6.23e-01 | -0.6386 | 1.0246 |

Phạm vi không gian: lệch là ảnh hưởng không gian thật (xà gồ, thanh chống, giằng nối các khung) – không phải lỗi tệp; cân bằng tổng thể phải đạt. Bảng trên chia cho max(1, |giá trị|) nên phóng đại lệch ở giá trị nhỏ; bảng dưới chia cho giá trị lớn nhất của cùng đại lượng trong cùng khung, cùng trường hợp (|Δ| / max|·|):

| Đại lượng | Khung điển hình 7 – lớn nhất | Mọi khung – trung vị | Mọi khung – lớn nhất (khung, trường hợp) |
|---|---|---|---|
| Mô men M | 0.0 % | 2.3 % | 27.6 % (5 (phải khe), GIO4) |
| Lực dọc N | 0.0 % | 6.3 % | 32.5 % (10, GIO4) |
| Chuyển vị nút | 0.0 % | 2.3 % | 37.2 % (5 (phải khe), GIO2) |

**Kết luận: ĐẠT** – mô hình ổn định, cân bằng tổng thể sai số 5.6e-08.

**Đối chiếu nội lực thiết kế mốc 7** – nguồn: TIET-DIEN-BTCT.xlsx cột "Chi phối" (mốc 7 luồng B, giá trị làm tròn 1 kN / 1 kNm).

3 bộ (điểm × tổ hợp) – N, M tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: lệch tuyệt đối lớn nhất 0.450 kN / kNm (K-7 C-A z=0 THCL002, M: thiết kế -107.000, từ .e2k -107.450).
- K-7 C-A z=0 THCL002: thiết kế N = -60.00 kN, M = -107.00 kNm → từ .e2k N = -60.28 kN, M = -107.45 kNm
- K-1 CH-A' z=0 THCB012: thiết kế N = -209.00 kN, M = 0.00 kNm → từ .e2k N = -208.56 kN, M = 0.00 kNm
- K-2 CVP-A' z=4.1 THCB086: thiết kế N = -357.00 kN, M = 23.00 kNm → từ .e2k N = -357.06 kN, M = 23.37 kNm
- Phạm vi không gian (chỉ để biết): |ΔM| / max|M| của các điểm thiết kế: trung vị 0.3 %, lớn nhất 0.4 %. Thiết kế mốc 7 dùng khung phẳng; so sánh đúng là bản KHUNG PHẲNG.

**Đối chiếu tiết diện** với tiết diện đã chọn trong `mau3_btct_18x54_van_phong_KC_A1_DA-THIET-KE.json` (mục ketCau):

| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |
|---|---|---|---|
| Cột biên | BT300x400 | có, được gán cho thanh | ĐẠT |
| Cột hồi | BT200x200 | có, được gán cho thanh | ĐẠT |
| Kèo | BT250x1000 | có, được gán cho thanh | ĐẠT |
| Cột văn phòng | BT200x250 | có, được gán cho thanh | ĐẠT |
| Dầm văn phòng | BT200x700 | có, được gán cho thanh | ĐẠT |


