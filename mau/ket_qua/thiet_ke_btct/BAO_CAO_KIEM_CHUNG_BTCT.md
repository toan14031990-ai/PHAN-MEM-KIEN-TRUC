# Báo cáo kiểm chứng thiết kế BTCT & móng (mốc 7 – luồng B)

Phần mềm (`nhaxuong thietke-btct --kiem-chung`) so với lời giải tay độc lập (`tools/kiem_chung_btct.py`).
Số liệu cấu kiện C1, D1, M1 là cấu kiện chi phối của **mẫu 3** (khung BTCT 18 × 54 m), lấy đúng như in trong thuyết minh;
C2 (cột nén lệch tâm bé) và MC (móng cọc) là bài tự lập để phủ nhánh tính còn lại; S1 so với bảng Timoshenko.

| Cấu kiện | Đại lượng | Đơn vị | Phần mềm | Tính tay / sách | Sai số | Kết luận |
|---|---|---|---:|---:|---:|---|
| C1 – Cột biên C-A (mẫu 3) | Hệ số uốn dọc η |  | 1.0784 | 1.0784 | 0.0000 % | đạt (≤ 0.5 %) |
| C1 – Cột biên C-A (mẫu 3) | Chiều cao vùng nén x | mm | 17.4783 | 17.4783 | 0.0000 % | đạt (≤ 0.5 %) |
| C1 – Cột biên C-A (mẫu 3) | N·e' (tác dụng) | kNm | 106.5983 | 106.5983 | 0.0000 % | đạt (≤ 0.5 %) |
| C1 – Cột biên C-A (mẫu 3) | Rs·As·zs (khả năng) | kNm | 109.0145 | 109.0145 | 0.0000 % | đạt (≤ 0.5 %) |
| C1 – Cột biên C-A (mẫu 3) | Hệ số sử dụng |  | 0.9778 | 0.9778 | 0.0000 % | đạt (≤ 0.5 %) |
| C2 – Cột nén lệch tâm bé (bài tự lập) | Hệ số uốn dọc η |  | 1.1297 | 1.1297 | 0.0000 % | đạt (≤ 0.5 %) |
| C2 – Cột nén lệch tâm bé (bài tự lập) | Chiều cao vùng nén x | mm | 294.1257 | 294.1257 | 0.0000 % | đạt (≤ 0.5 %) |
| C2 – Cột nén lệch tâm bé (bài tự lập) | Ứng suất cốt thép As σs | MPa | -75.5237 | -75.5237 | 0.0000 % | đạt (≤ 0.5 %) |
| C2 – Cột nén lệch tâm bé (bài tự lập) | N·e (tác dụng) | kNm | 307.7831 | 307.7831 | 0.0000 % | đạt (≤ 0.5 %) |
| C2 – Cột nén lệch tâm bé (bài tự lập) | [N·e] (khả năng) | kNm | 343.7991 | 343.7991 | 0.0000 % | đạt (≤ 0.5 %) |
| C2 – Cột nén lệch tâm bé (bài tự lập) | Hệ số sử dụng |  | 0.8952 | 0.8952 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | αm |  | 0.1512 | 0.1512 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | As yêu cầu | mm² | 1287.0357 | 1287.0357 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | Mgh với 3Ø28 + 2Ø14 | kNm | 559.8488 | 559.8488 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | Qb tại c nguy hiểm | kN | 106.9875 | 106.9875 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | Qsw | kN | 81.2642 | 81.2642 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | Qb + Qsw | kN | 188.2517 | 188.2517 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | σs dài hạn | MPa | 178.9742 | 178.9742 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | σs toàn bộ | MPa | 224.1901 | 224.1901 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | acrc,1 (dài hạn) | mm | 0.2506 | 0.2506 | 0.0000 % | đạt (≤ 0.5 %) |
| D1 – Dầm mái 18 m (mẫu 3) | acrc (ngắn hạn) | mm | 0.2958 | 0.2958 | 0.0000 % | đạt (≤ 0.5 %) |
| M1 – Móng đơn cột biên (mẫu 3) | ptb lớn nhất | kPa | 95.5652 | 95.5652 | 0.0000 % | đạt (≤ 0.5 %) |
| M1 – Móng đơn cột biên (mẫu 3) | pmax | kPa | 127.3333 | 127.3333 | 0.0000 % | đạt (≤ 0.5 %) |
| M1 – Móng đơn cột biên (mẫu 3) | pmin | kPa | 3.1393 | 3.1393 | 0.0000 % | đạt (≤ 0.5 %) |
| M1 – Móng đơn cột biên (mẫu 3) | Độ lún tâm móng | mm | 7.8111 | 7.8111 | 0.0003 % | đạt (≤ 0.5 %) |
| M1 – Móng đơn cột biên (mẫu 3) | F/Fb,ult + M/Mb,ult |  | 0.2526 | 0.2526 | 0.0000 % | đạt (≤ 0.5 %) |
| M1 – Móng đơn cột biên (mẫu 3) | As yêu cầu phương L (cả bề rộng B) | mm² | 552.8970 | 552.8970 | 0.0000 % | đạt (≤ 0.5 %) |
| MC – Móng cọc 4 cọc (bài tự lập) | Số cọc chọn |  | 4.0000 | 4.0000 | 0.0000 % | đạt (≤ 0.5 %) |
| MC – Móng cọc 4 cọc (bài tự lập) | Pmax | kN | 310.2292 | 310.2292 | 0.0000 % | đạt (≤ 0.5 %) |
| MC – Móng cọc 4 cọc (bài tự lập) | Pmin | kN | 176.8958 | 176.8958 | 0.0000 % | đạt (≤ 0.5 %) |
| MC – Móng cọc 4 cọc (bài tự lập) | Cạnh đài L | mm | 1500.0000 | 1500.0000 | 0.0000 % | đạt (≤ 0.5 %) |
| MC – Móng cọc 4 cọc (bài tự lập) | Cạnh đài B | mm | 1500.0000 | 1500.0000 | 0.0000 % | đạt (≤ 0.5 %) |
| S1 – Hệ số ô bản (tấm Kirchhoff) | Tấm vuông tựa khớp: αM giữa |  | 0.0478 | 0.0479 | 0.1649 % | đạt (≤ 1 %) |
| S1 – Hệ số ô bản (tấm Kirchhoff) | Tấm vuông tựa khớp: αw (w·D/(q·l⁴)) |  | 0.0041 | 0.0041 | 0.0382 % | đạt (≤ 1 %) |
| S1 – Hệ số ô bản (tấm Kirchhoff) | Tấm vuông ngàm 4 cạnh: αM giữa |  | 0.0230 | 0.0231 | 0.5649 % | đạt (≤ 1 %) |
| S1 – Hệ số ô bản (tấm Kirchhoff) | Tấm vuông ngàm 4 cạnh: αM mép |  | -0.0509 | -0.0513 | 0.8461 % | đạt (≤ 1 %) |
| S1 – Hệ số ô bản (tấm Kirchhoff) | Tấm 1:2 tựa khớp: αM phương ngắn |  | 0.1016 | 0.1017 | 0.0841 % | đạt (≤ 1 %) |

Sai số lớn nhất (trừ hệ số tấm so với bảng sách): **0.0003 %**; số đại lượng lệch quá ngưỡng: **0**.

