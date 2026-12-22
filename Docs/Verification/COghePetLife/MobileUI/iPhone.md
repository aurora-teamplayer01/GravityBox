# COghe · Đo giao diện trên iPhone 13 Pro Max

Ngày 18/12/2026 · iOS 18.3.2 · Unity 6000.3.19f1 · Release IL2CPP arm64 · 0.1.0 (2026121801) · màn hình 1284 × 2778 · mục tiêu 60 FPS.

[Xem giao diện đã thử](review.html) · [Bảng chi tiết từng lần đo](iPhone-frames.md)

## Giao diện và tương tác

Hai lần mở mới với cùng hồ sơ tạm E2, Lv6, ngày 1. Mỗi lượt thực hiện năm lần vuốt ve, xoay phòng, kéo táo tới miệng, mở thẻ tiến hoá và hoàn thành bài đầu của từng mini game. Game kiểm tra trạng thái sau mỗi bước, gồm thay đổi mức vui, góc nhìn, mức no và kết quả trò chơi.

| Phần đo | FPS | p95 (ms) | p99 (ms) | Chậm nhất (ms) | Trên 25 ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Tổng lượt 1 | 59.95 | 16.67 | 16.67 | 50.00 | 2 / 4224 |
| Tổng lượt 2 | 59.95 | 16.67 | 16.67 | 50.00 | 2 / 4223 |
| Gộp cả hai lượt | 59.95 | 16.67 | 16.67 | 50.00 | 4 / 8447 |
| Ở nhà | 60.00 | 16.67 | 16.67 | 16.68 | 0 / 720 |
| Chạm và vuốt | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 1021 |
| Xoay phòng | 60.00 | 16.67 | 16.67 | 16.68 | 0 / 724 |
| Kéo táo và cho ăn | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 844 |
| Trứng tiến hoá | 60.00 | 16.67 | 16.67 | 16.68 | 0 / 602 |
| Chọn bài | 59.90 | 16.67 | 16.67 | 33.34 | 2 / 1296 |
| Smash Lab | 59.66 | 16.67 | 16.67 | 50.00 | 2 / 706 |
| Candy Vault | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 304 |
| Living Bridge | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 1132 |
| Bubble Dive | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 1098 |

### Hai thời điểm cần lưu ý

Cả hai lượt đều có một khung khoảng 50 ms khi vào Smash Lab và một khung 33,34 ms ở màn chọn bài. Cả hai điểm xuất hiện trong khoảng 55 ms đầu của cảnh. Smash Lab là trò đầu tiên được mở ở cả hai lượt. Chưa tách được ảnh hưởng của lần khởi tạo mini game đầu tiên với chi phí riêng của trò này. Kịch bản có khởi tạo lại hồ sơ tạm khi đổi bài. Không có khoảng hiển thị trên 25 ms khi vuốt ve, xoay phòng hay cho ăn.

Tại các mốc lấy mẫu, hệ thống báo nhiệt độ bình thường, không bật chế độ tiết kiệm pin. Mức bộ nhớ lớn nhất ghi nhận tại các mốc là 339 MiB. Không có lần hạ mục tiêu từ 60 xuống 30 FPS trong dữ liệu game.

## Tải đồ họa khi lớn lên

Một cá thể thiên về Sức bền được cấp đủ điều kiện trước mỗi lần biến đổi. Lượt này có lưu tạm trên máy và chạy trọn chín hoạt ảnh từ E0 đến E9. Dữ liệu ở hàng E9 đã được tính trong toàn bộ lượt.

| Phần đo | FPS | p95 (ms) | p99 (ms) | Chậm nhất (ms) | Trên 25 ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Toàn bộ E0–E9 | 60.00 | 16.67 | 16.67 | 16.69 | 0 / 8054 |
| Ở nhà E0–E9 | 60.00 | 16.67 | 16.67 | 16.69 | 0 / 3302 |
| Chín lần biến đổi | 60.00 | 16.67 | 16.67 | 16.68 | 0 / 3672 |
| E9 gộp | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 1818 |
| Biến đổi E8 → E9 | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 408 |
| Home E9 | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 330 |
| Chạm và vuốt ở E9 | 60.00 | 16.67 | 16.67 | 16.67 | 0 / 1080 |

## Cách đọc

- FPS tính từ thời điểm hình thực sự lên màn hình qua Metal. Gộp số khung và tổng thời gian trước khi chia. p95 và p99 là ngưỡng của 95% và 99% khoảng hiển thị. Mỗi khoảng được gán cho cảnh tại thời điểm kết thúc. Khi chuyển cảnh có thể lệch vài khung.
- Loại thời gian ổn định và dừng bộ đo. Giữ các khung vào bài, bắt đầu hiệu ứng và thay đổi UI trong cảnh. Thời gian Paint chỉ bao gồm phần hàm vẽ của game.
- Bộ đo tạo thao tác sau bước đọc đầu vào. Kết quả phản ánh tải hiển thị của game trên máy thật. Độ trễ cảm ứng vật lý, chơi lâu đến khi máy nóng và những hình thái khác cần được đánh giá riêng.
- Hai tệp tiến độ trước khi cài có cùng nội dung sau khi đo. Phiên mở cuối dùng chế độ `petPhone=preview` để vào thẳng Home E2. Thoát hẳn và mở lại từ biểu tượng sẽ trở về hồ sơ thường.

## Tái hiện

Xuất bằng `python3 Tools/build-pet-life.py --ios --phone-bench`, ký và cài bản Release vào ứng dụng thử nghiệm. Đặt biến môi trường `PET_PHONE_APP` theo đúng bundle thử nghiệm. Chạy `bash Tools/Tests/PetPhone.sh "$DEVICE" mobile` hai lần và `bash Tools/Tests/PetPhone.sh "$DEVICE" full` một lần. Chỉ tổng hợp CSV kết thúc bằng `# complete`. Mở từng bảng bằng `python3 Tools/Tests/PetPhoneReport.py` với các đường dẫn CSV.
