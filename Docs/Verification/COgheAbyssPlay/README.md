# Đèn vực sâu trong ba màn Slime

[So sánh ảnh và xem chậm](review.html) · [Phim E3](play.mp4) · [Kết quả từ Unity](results.txt) · [Dựng lại bản Mac](../../../Studies/AbyssPlay/README.md)

Ngày 16/12/2026. Bản macOS độc lập dùng ba màn Slime kéo thả. Chọn S1 để xem bám kính, S5 để nhìn thân chảy qua khe, S6 để xem vây theo quán tính lúc đập tường. Hai ô trên cùng hiển thị A và B lấy từ cùng một lần mô phỏng, cùng góc và độ phóng đại. Khi đổi A/B trong thư viện ảnh, ảnh toàn màn là hai lượt chạy riêng.

## Khác biệt trong lúc chơi

- **A · Shell** giữ được nét mặt, cổ và dáng đầu nổi bật ở E9. Khi ép dẹp, cổ và chân mỏng đến mức khó nhìn trên nền sáng. Khoảng trống quanh cổ có thể khiến người chơi ước lượng sai kích thước va chạm.
- **B · Liquid** tạo thân từ vị trí của cả 32 hạt và liên kết đang tồn tại. Hình khối liền, dễ đọc khi bám dọc và khi qua khe. Mặt và viền mắt bị ép nhỏ trong khe. Đề xuất dùng B khi luyện tập và thử giữ khoảng cách giữa hai mắt ổn định hơn ở độ nén lớn.
- Cả hai dùng chung thân vật lý gốc. Vây, râu phát sáng và tua ở E9 là phần biểu diễn, có thể lướt qua mép vật cản. Hình thái khác nhau ở dáng, nét mặt và vây. Số hạt va chạm vẫn là 32 ở cả ba mốc.

## Kiểm tra trong bản macOS

Bộ chạy tự kéo và thả qua đường nhập con trỏ của Slime. Mỗi ô là một lượt đi đủ phòng, thắng khi toàn bộ 32 hạt thoát, không bị từ chối cú kéo hoặc đánh dấu thua. Cột S5 ghi số cú bật và chiều cao nhỏ nhất khi tâm cơ thể nằm trong đường hầm. Chiều cao bằng khoảng cách dọc giữa tâm hạt cao nhất và thấp nhất cộng đường kính hạt. Chiều cao nghỉ 6,76 cm. Khe cao 3,50 cm.

| Tạo hình | Mốc | S1 · bám rồi bật | S5 · ép thân | S6 · nảy một lần |
| --- | --- | --- | --- | --- |
| A | E0 | 2 cú | 4 cú · 3,19 cm | 1 cú |
| B | E0 | 2 cú | 4 cú · 3,20 cm | 1 cú |
| A | E3 | 2 cú | 4 cú · 3,15 cm | 1 cú |
| B | E3 | 2 cú | 4 cú · 3,22 cm | 1 cú |
| A | E9 | 2 cú | 4 cú · 3,18 cm | 1 cú |
| B | E9 | 2 cú | 4 cú · 3,19 cm | 1 cú |

**18/18 lượt chính qua màn.** Ở S5, kéo gần ngang để dàn qua khe. Tới chân bậc, bật chéo lên rồi nhắm chếch xuống qua khe cuối. Nếu còn dừng trên bậc, kéo thêm về phía cửa. Lần thử đầu ở cửa sổ 540 × 960 đã dừng ở cú thứ tư. Bộ kiểm tra nay cho phép bật tiếp từ chỗ bám thật, tối đa hai cú nữa. Không thay hình học phòng, lực bật hay điều kiện thắng.

Ba lượt bổ sung chạy qua cả ba phòng, tổng cộng thêm chín lần qua màn.

- **Xray** thử thả ngoài vùng chơi rồi bấm Retry thành công ở S1. Ở S5 cần cú thứ năm từ bậc. Bộ kiểm tra không dịch chuyển hạt giúp COghe.
- **Switch** ẩn hai ô phóng to, đổi A/B 17 lần trong lúc bay ở E9, cửa sổ 540 × 1200. Qua cả ba màn.
- **Film** quay 481 khung liên tiếp ở E3, 720 × 1280, 30 khung/giây. Phim không có âm thanh và giữ nguyên thời gian chờ bám giữa các cú.

Trên cả chín lượt chạy ba phòng, so sánh trước và sau khi cập nhật phần hiển thị trong 5.638 khung không phát hiện hạt nào bị đổi vị trí hoặc vận tốc. Mã quỹ đạo của S5 và S6 khác nhau giữa các lần chạy độc lập, đặc biệt ở thời điểm bám lại. Dùng hai ô đồng thời để so đúng một cú kéo. Bước vật lý 1/120 giây. Nhịp ghi 30 hoặc 60 do bộ kiểm tra đặt nên chưa thể suy ra FPS trên điện thoại.

Bản dựng cuối không có ngoại lệ khi chuyển phòng. Nhật ký macOS có cảnh báo luồng khi thoát sau khi hoàn tất kiểm tra. Các lần chạy đều trả mã 0. Phạm vi chỉ gồm ba phòng Slime, tắt lưu tiến trình, chưa tích hợp vào chiến dịch phát hành hoặc các hoạt động nuôi thú.
