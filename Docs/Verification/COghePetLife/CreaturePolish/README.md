# COghe khi chơi bóng, tiến hoá và cần tắm

[Xem ba lượt ném bóng](volley.mp4) · [Xem phản ứng khi bẩn](grime.mp4) · [Xem E1 chơi trống](drum.png)

Hai đoạn quay từ Unity macOS dùng hồ sơ thử nghiệm riêng, 430 × 932, 30 hình/giây, không kèm âm thanh. Đoạn bóng ghép ba lượt ném liên tiếp, bỏ khoảng chờ giữa các lượt.

## Orbit ball

Chạm để tung thấp, vuốt lên để tung cao. COghe nhìn theo bóng, lấy đà, nhảy và [đánh đầu](header-E0.png). Bóng xoay, nén nhẹ tại điểm tiếp xúc, bay về phía người ném rồi nảy một lần trên khay. Đủ ba lượt trả bóng mới nhận điểm vui một lần.

Trong mặt phẳng chơi, 240 đơn vị tương ứng một mét. Bóng và cú nhảy cùng dùng gia tốc rơi 9,81 m/s². Điểm chạm dựa trên bề mặt hạt ở đỉnh đầu sau khi COghe biến dạng. Lực trả bóng phụ thuộc vận tốc tới và tốc độ nâng đầu, có giới hạn để tránh che giao diện. Chế độ giảm chuyển động giữ COghe trên sàn.

## E1 và dấu hiệu cần tắm

[E1](E1.png) giữ chất da đen bóng, đôi mắt trắng lớn và hai râu của E0. Gò má đầy lên, mắt có ánh xanh, hai mầm vây mọc bên đầu. Vây co lại khi hoá lỏng. Phần tạo hình dùng chung hệ 32 hạt và không thay đổi lực nhảy hay va chạm.

Dưới 30 điểm sạch, vết ố và nấm bám theo cơ thể. Khi rảnh, COghe rùng mình và liếm đúng chỗ bẩn trên má như ở [E0](lick-E0.png) và [E10](lick-E10.png). Liếm không tăng điểm sạch. Khi tắm, nấm co lại và vết ố mờ theo lớp bọt lúc xả nước. Hoàn tất lau khô trả điểm sạch về 100. Chế độ giảm chuyển động vẫn hiện vết bẩn và nấm, bỏ cử động ngứa và liếm.

## Kiểm tra

- `bash Tools/Tests/PetGestures.sh` đạt 648 ca ném ở 15, 30, 60 và 120 Hz. Kiểm gia tốc theo từng khung hình bay tự do, lượt trả, nảy, điểm về khay, lượt bị huỷ và thao tác lặp trong lúc bóng đang bay.
- `PET_QA` trỏ đến thư mục kết thúc bằng `toy-checks` chạy 9 đồ chơi trên E0, E10 và E10 giảm chuyển động. Cả 27 lượt đạt. 9 lần đánh đầu đều có va chạm, lệch ngang tối đa 5,7 đơn vị trên chiều rộng 390. Mỗi lượt kết thúc sau 1,46–1,65 giây.
- Cùng bài thử xác nhận đúng 30 điểm vẫn sạch, 29 bắt đầu có vết bẩn, 7 đậm hơn, sau đó hoàn tất xà phòng, xả nước và lau khô qua thao tác thật của game. Dùng tên thư mục `volley-toy-checks` để xuất các khung hình bóng và phản ứng khi bẩn.
- `glass-story-skip` đi qua ba phòng kính, ăn, tắm, tung bóng ba lượt, tiến hoá E1, nhận trống, vượt phòng 4, luyện tập, phơi nắng rồi tiến hoá E2. Kết quả ở đây dùng bản dựng riêng cho phần nhân vật. Chưa đo cảm giác vuốt hoặc hiệu năng trên điện thoại.
