# Kiểm tra nhịp chơi · mô hình 0.1

Chạy từ gốc repo bằng `node PLANS/pet-evolution/simulate.cjs`. Các con số là kết quả của lịch giả định, không phải dữ liệu người chơi.

## Ngày sớm nhất đạt từng lần tiến hoá trong lịch mô phỏng

| Hồ sơ | E1 | E2 | E3 | E4 | E5 | E6 | E7 | E8 | E9 | E10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Thưa | 1 | 7 | 15 | 27 | 41 | 59 | 81 | 107 | 137 | 171 |
| Đều | 1 | 2 | 4 | 7 | 11 | 15 | 21 | 27 | 35 | 43 |
| Chuyên Nhanh | 1 | 2 | 4 | 7 | 11 | 15 | 21 | 27 | 35 | 43 |
| Chỉ Nhanh | 1 | — | — | — | — | — | — | — | — | — |
| Chỉ Nhanh, bù điểm phụ | 1 | 3 | 6 | 11 | 16 | 23 | 31 | 41 | 52 | 65 |
| Đều, tiêu 60% | 1 | 3 | 6 | 11 | 16 | 23 | 31 | 41 | 52 | 65 |
| Đều, tiêu 60% có giữ quỹ | 1 | 2 | 4 | 7 | 11 | 15 | 21 | 27 | 35 | 43 |
| Nhiều | 1 | 2 | 3 | 4 | 6 | 8 | 10 | 13 | 16 | 20 |

Ngày đầu tính là 1. Dấu — nghĩa là không đạt trong 365 ngày. Mỗi hồ sơ hoàn thành đúng hai lượt ở phiên đầu, sau đó chơi theo lịch bên dưới. Mỗi lượt mặc định thành công, không tính phút trôi trong phiên. Chăm đầy mọi nhu cầu ≤60 lên 85 mỗi lần mở và sau mỗi lượt. Tiến hoá ngay khi đủ, không dùng quà, quảng cáo, thưởng mở màn hay tiền từ save cũ.

- Thưa 1 phiên × 1 lượt/ngày, Đều 2 × 2, Nhiều 3 × 3. Các phiên cách đều nhau. Luân phiên Mạnh → Nhanh → Bền → Trí.
- Chuyên Nhanh 2 × 2. Lượt lẻ luyện Nhanh. Lượt chẵn bù chỉ số thấp nhất nếu dưới sàn kỳ kế, còn lại luyện Nhanh. Chỉ Nhanh 2 × 2 chỉ nhận Nhanh và Mạnh.
- Tiêu 60% trừ 3/5 Drops sau mỗi lượt, trước xét tiến hoá. Có giữ quỹ thì chỉ tiêu phần vượt giá kỳ gần nhất, tối đa 3. Đây là thử sức chịu đựng của cấu hình, không phải hành vi mua quan sát được.

Chỉ Nhanh, bù điểm phụ dùng bài bổ trợ sau E1. Mỗi lượt vẫn nhận +4 Nhanh, nhưng +1 chuyển sang hệ yếu nhất trong ba hệ khác. Đây là một biến thể chủ động có thao tác bổ trợ. Mô hình giả định luôn hoàn thành phần này. Nếu không bù, người chỉ chơi Nhanh sẽ không đạt sàn Bền và Trí ở E2.

## Điều kiện cân bằng do thiết kế đề xuất

| Kỳ | Lv | XP tổng | Sàn mỗi hệ | Tổng điểm | Lượt mới ≥ | Drops trả | Lõi trả |
|---|---|---|---|---|---|---|---|
| 1 | 3 | 30 | 0 | 10 | 2 | 6 | 2 |
| 2 | 6 | 120 | 4 | 40 | 4 | 18 | 6 |
| 3 | 10 | 240 | 8 | 80 | 4 | 24 | 8 |
| 4 | 15 | 390 | 14 | 140 | 4 | 36 | 12 |
| 5 | 21 | 570 | 21 | 210 | 4 | 42 | 14 |
| 6 | 28 | 780 | 30 | 300 | 4 | 54 | 18 |
| 7 | 36 | 1020 | 41 | 410 | 4 | 66 | 22 |
| 8 | 45 | 1290 | 54 | 540 | 4 | 78 | 26 |
| 9 | 55 | 1590 | 69 | 690 | 4 | 90 | 30 |
| 10 | 66 | 1920 | 86 | 860 | 4 | 102 | 34 |
| 11 | 78 | 2280 | 105 | 1050 | 4 | 114 | 38 |

## Đều · số dư sau khi trừ giá từng kỳ

| Kỳ | Ngày | Lượt tổng | XP | Mạnh | Nhanh | Bền | Trí | Dáng chủ đạo | Drops | Lõi |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1 | 2 | 30 | 5 | 4 | 1 | 0 | Cá đuối sấm | 4 | 0 |
| 2 | 2 | 8 | 130 | 10 | 10 | 10 | 10 | Ốc tiên tri | 16 | 0 |
| 3 | 4 | 16 | 280 | 20 | 20 | 20 | 20 | Quỷ nhật thực | 32 | 0 |
| 4 | 7 | 28 | 510 | 35 | 35 | 35 | 35 | Quỷ nhật thực | 56 | 0 |
| 5 | 11 | 42 | 780 | 55 | 54 | 51 | 50 | Quỷ nhật thực | 84 | 0 |
| 6 | 15 | 60 | 1110 | 75 | 75 | 75 | 75 | Quỷ nhật thực | 120 | 0 |
| 7 | 21 | 82 | 1530 | 105 | 104 | 101 | 100 | Quỷ nhật thực | 164 | 0 |
| 8 | 27 | 108 | 2010 | 135 | 135 | 135 | 135 | Quỷ nhật thực | 216 | 0 |
| 9 | 35 | 138 | 2580 | 175 | 174 | 171 | 170 | Quỷ nhật thực | 276 | 0 |
| 10 | 43 | 172 | 3210 | 215 | 215 | 215 | 215 | Quỷ nhật thực | 344 | 0 |

## Chuyên Nhanh · số dư sau khi trừ giá từng kỳ

| Kỳ | Ngày | Lượt tổng | XP | Mạnh | Nhanh | Bền | Trí | Dáng chủ đạo | Drops | Lõi |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1 | 2 | 30 | 2 | 8 | 0 | 0 | Quỷ lướt | 4 | 0 |
| 2 | 2 | 8 | 130 | 6 | 25 | 4 | 5 | Quỷ lướt | 16 | 0 |
| 3 | 4 | 16 | 280 | 12 | 50 | 8 | 10 | Quỷ lướt | 32 | 0 |
| 4 | 7 | 28 | 510 | 21 | 87 | 16 | 16 | Quỷ lướt | 56 | 0 |
| 5 | 11 | 42 | 780 | 32 | 132 | 24 | 22 | Quỷ lướt | 84 | 0 |
| 6 | 15 | 60 | 1110 | 46 | 190 | 32 | 32 | Quỷ lướt | 120 | 0 |
| 7 | 21 | 82 | 1530 | 63 | 260 | 44 | 43 | Quỷ lướt | 164 | 0 |
| 8 | 27 | 108 | 2010 | 84 | 346 | 56 | 54 | Quỷ lướt | 216 | 0 |
| 9 | 35 | 138 | 2580 | 107 | 441 | 72 | 70 | Quỷ lướt | 276 | 0 |
| 10 | 43 | 172 | 3210 | 134 | 552 | 88 | 86 | Quỷ lướt | 344 | 0 |

Mô hình chỉ dùng bốn trò nền. Nó chưa tính thời gian học, tỷ lệ thua, ngủ dài, điều kiện hồi sinh, đổi giờ, chi phí trang trí thật, việc chủ động giữ dáng hoặc phiên bỏ dở. Bảng kiểm tra được luồng tài nguyên theo giả định. Cần playtest để hiệu chỉnh thời gian và mức thích thú.
