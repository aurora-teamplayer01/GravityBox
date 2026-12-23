# Kiểm tra Photo Studio · 22/12/2026

[Ảnh và video](index.html) · [Quyền dùng từng gói](../README.md#photo-studio)

## Unity Player trên Mac

- Đã qua 17 lượt trong `bash Tools/Tests/PetPlayer.sh ad-lab`, gồm quảng cáo mô phỏng, mở khóa, các nhóm tuổi và Studio. Sau điều chỉnh tải trước hiệu ứng, đã chạy lại riêng bài Studio trên 576 × 1250, 375 × 667 và 768 × 1024.
- Kịch bản `LifeStudioProof.cs` mở hai gói riêng trên hồ sơ thử. Kiểm tra xem thử, hủy giao dịch, mở khóa thử, khôi phục, trở về Original, thoát về Album, chế độ giảm chuyển động và từ chối các hồ sơ chưa đủ điều kiện. Không đổi số Drops hay tinh thạch.
- Kiểm tra chạm diễn lại, kéo xoay, dừng, xoay khi đang dừng, tiếp tục, lưu thủ công và tỷ lệ PNG 2:3. Đã xem ảnh ở E0, E2, E4 và E10 của một lộ trình. Chưa bao phủ hết các tổ hợp hình thái.
- So sánh tệp trước và sau thay đổi chuẩn bị hiệu ứng. Cùng kích thước 576 × 1250, bốn khung chính của hoạt cảnh, màn hình dừng, ảnh xuất, First Light ở E10 và Tide ở E0 trùng từng byte.
- Clip gồm bốn đoạn 3,5 giây ở 30 hình/giây dùng đồng hồ cố định để quay. Tốc độ phát clip độc lập với FPS khi chơi trên thiết bị. Bảng điều khiển trong trang xem thử chỉ chuyển đoạn của clip.

## iPhone 13 Pro Max

Lượt đo đầu ghi nhận một khoảng cách 150 ms giữa hai lần hiển thị khi mở First Light, rồi công cụ đo dừng sớm. Lỗi kiểm tra do đọc số đỉnh sau khi đã xóa bộ đệm ở đầu khung hình. Bản sau đọc dữ liệu ở cuối khung hình, đồng thời chuẩn bị bộ đổ bóng trên một mặt phẳng rất nhỏ phía sau nền ngay từ lúc khởi tạo cho hồ sơ phù hợp. Phông cảnh vẫn nạp khi mở từng gói.

### Kết quả sau sửa

[Thời gian khung hình từng cảnh](iphone.csv) · iOS 18.3.2 · Metal · Cấu hình mục tiêu 60 FPS

Bản đo 2026122214 dùng dữ liệu E4 tạm. Đã vào Studio từ Album, chuyển giữa bốn hoạt cảnh, chạm diễn lại, xoay khoảng 93°, dừng và tiếp tục Bubble kiss, trở về Original rồi thoát về Album. Các thao tác do kịch bản đưa vào game. Tính năng xuất ảnh được kiểm tra trên Mac, chưa kiểm tra hộp thoại lưu vào thư viện Ảnh của iOS ở lượt này.

| Chế độ | Thời gian đo | FPS | P95 | Khoảng hiển thị trên 25 ms |
|---|---:|---:|---:|---:|
| Star chase | 8,52 s | 60,00 | 16,67 ms | 0 |
| Heart nova | 8,50 s | 60,00 | 16,67 ms | 0 |
| Reef dance và Bubble kiss | 10,42 s | 60,00 | 16,67 ms | 0 |
| Toàn lượt, gồm cả Home, Album, Original và chuyển cảnh | 39,32 s | 60,00 | 16,67 ms | 0 |

Tổng cộng 2.360 mốc hiển thị Metal, khoảng dài nhất 16,68 ms. Công cụ ghi nhận 3 khung bị loại trước khi hiển thị. Đồng hồ Unity bắt đầu trước khung Metal đầu 220 ms. Khoảng Unity dài nhất 87,46 ms nằm trong quãng khởi tạo đó. Độ trễ khi vào First Light không xuất hiện lại ở lượt sau. Bộ nhớ đệm đồ họa có thể góp phần vào kết quả. Lượt đo ngắn này chưa đánh giá thời gian khởi động sau cài mới hoặc độ ổn định khi nóng máy.

Bản chơi 2026122215 đã được cài và mở lại. Đối chiếu SHA-256 của 5 tệp Ad Lab trùng nhau trước thử, sau khi cài bản đo, sau đo và sau khi cài bản chơi, trước khi mở lại. Tệp quyền First Light được giữ nguyên.

Đối chiếu được thực hiện riêng trong từng lượt cài và đo. Giữa hai lượt thử, 4 tệp lưu đã cập nhật, tệp First Light giữ nguyên. Không kết luận tệp tiến độ bất biến trong thời gian ngoài lượt đo.
