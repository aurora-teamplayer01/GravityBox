# COghe · 12 dòng tiến hoá

[Thử nghiệm tương tác](review.html) · [Phim 52 giây](evolution.mp4) · [Đường nét E9](silhouettes.json) · [Luật di truyền](../../../../PLANS/pet-life/EVOLUTION.md)

Ảnh và phim lấy từ Unity Standalone macOS ngày 17/12/2026. Mở `COghe - Evolution Lab.command` cạnh ứng dụng để xoay mẫu, chạm gọi hoặc chuyển giữa mười mốc. Dữ liệu của phòng xem thử nằm trong bộ nhớ. Game thường chỉ cho xem hình thái đã mở.

## Hai lần nuôi cùng một bé

![Cùng mã và điểm cuối, hai dáng trưởng thành](pair.jpg)

Hai lịch mô phỏng dùng cùng mã lúc sinh, chăm sóc, đồ chơi và điểm phụ. Từ E7 đến E9 hai bảng điểm khớp hoàn toàn. Ở E9, cả hai đều có 521 Sức mạnh, 518 Linh hoạt, 131 Sáng tạo và 130 Sức bền. Hướng A thành Swift Titan, hướng B thành Iron Leviathan. Độ giao trên hợp của hai bóng nhìn phía trước là 49,18%.

## Cách đo

- 48 hình theo dòng ở E0, E2, E5 và E9, thêm 100 hình E9 theo thứ tự mã liên tiếp, thêm 2 hình đối chứng. Cả 150 đều nằm trong khung dọc 540 × 1080 ở góc đo.
- Quy trình giữ nguyên góc máy, ánh sáng và thời điểm. Tách chủ thể so với một ảnh phòng trống, bỏ màu, chuẩn hoá về 96 điểm ảnh và thử dịch tối đa hai điểm theo mỗi trục. Độ giao trên hợp (IoU) đo diện tích phần chồng nhau chia cho phần hợp của hai bóng.
- 100 mẫu E9 có 4.950 cặp, 385 cặp cùng dòng. Ba cặp vượt ngưỡng kiểm tra 92%, đều cùng dòng. Không có hai bóng trùng tuyệt đối. 56 cặp cùng lịch điểm nhưng khác cá thể có độ trùng cao nhất 87,66%. Xem số mẫu từng dòng và các cặp gần nhau nhất trong [số đo](silhouettes.json).
- 92% là ngưỡng để chọn những cặp cần xem lại. Cảm nhận của người chơi cần được đo riêng. Các lịch mô phỏng cố ý phủ nhiều môn, có thể khác thói quen chơi thực tế. Chơi ngoại tuyến vẫn có thể tạo hai con gần giống nhau.

## Kiểm tra

| Bài | Kết quả |
| --- | --- |
| Mô hình và lưu hồ sơ | 190.200 kiểm tra. 40 lượt mô phỏng khởi đầu tới E2 đạt đủ 12 dòng. 768 lịch tập phủ 36 tổ hợp và 6 dạng đột biến. Hồ sơ cũ giữ các trang đã đạt. |
| Chơi lần đầu | Kiểm thử trên bản Mac ở hai kích thước dọc, gồm xem intro và Skip, ba phòng kính, chăm sóc, E1, phòng bốn, tự chọn bài, phơi nắng và E2. |
| Biểu cảm và trưởng thành | Kiểm tra câu chuyện E0–E9, chạm chào cả 12 dòng ở E9, chuyển mốc, xoay và lướt danh sách. |
| Thoát kính | Một hồ sơ E9 hoàn thành 7 phòng bằng thao tác kéo thả thật do kịch bản điều khiển. Ở lượt đầu, kịch bản bị dừng khi cú cuối ở S13 bật ngược. Bổ sung khả năng thử lại tối đa 3 cú khi đã mở cổng, đáp sàn và chưa có hạt nào thoát. Giữ nguyên vật lý và thời hạn bài thử. |

Tốc độ 30 khung/giây của video là nhịp ghi cố định. [Lượt đo trên iPhone 13 Pro Max](iPhone/README.md) đã kiểm tra đủ 120 mẫu, với E9 đạt trung bình 59,996 FPS khi quan sát, xoay và chạm gọi. [Xem kết quả từng dòng](iPhone/review.html). Lượt chạy thử không can thiệp hồ sơ chính.

## Chạy lại từ thư mục gốc

```sh
python3 Tools/build-pet-life.py
sh Tools/Tests/PetLife.sh
sh Tools/Tests/PetGlassIntro.sh
sh Tools/Tests/PetGestures.sh
bash Tools/Tests/PetPlayer.sh intro
bash Tools/Tests/PetPlayer.sh intro-tablet
bash Tools/Tests/PetPlayer.sh story
bash Tools/Tests/PetPlayer.sh adult-slime
bash Tools/Tests/PetPlayer.sh evolution-film
```

Dùng `evolution` thay cho `evolution-film` để cập nhật ảnh, số đo và trình xem, giữ phim đang có. Phần xuất dùng FFmpeg. Phim không có âm thanh.
