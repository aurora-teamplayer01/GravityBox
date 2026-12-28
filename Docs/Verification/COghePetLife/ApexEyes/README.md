# Ánh mắt của bốn dòng COghe trưởng thành

[Xem ảnh và video trong trình duyệt](review.html) · [Trước và sau](compare.png) · [E7 đến E10](growth.png) · [Biểu cảm](expression.png) · [Video trong Unity](turntable.mp4)

Trong Pet Life, Titan có mí thấp và tròng hổ phách. Leviathan có đồng tử dọc xanh ngọc. Mantis có đuôi mắt xếch và đồng tử hình thoi màu vàng lục. Hydra có tròng đỏ ở cả ba đầu. Tám dòng còn lại giữ nguyên. Khi COghe vui, mí giãn ra. Khi ngủ hoặc chớp mắt, đồng tử khuất dưới mí.

## Xem trên Mac

Mở `Builds/COghePetLife/COghe - Evolution Lab.command` sau khi build. Trong **12 forms**, chọn E10 và dùng hai mũi tên để xem 01, 02, 05 và 11. Kéo thanh cấp độ từ E7 đến E10 để so sánh. Đây là phiên tạm, không ghi vào tiến độ đang chơi.

## Phạm vi

- `Studies/PetLife/Assets/World/MatureEyes.cs` chọn dáng mí, tròng và đồng tử khi đổi hình thái. Cấp hiển thị E8, E9, E10 ứng với mã tăng trưởng 7, 8, 9. Mức thay đổi lần lượt khoảng 26%, 74% và 100%. Duyệt ngược album hoặc đổi dòng sẽ đặt lại cả ba nhóm tham số.
- `Studies/Abyss/Assets/Abyss/Skin.shader` dùng ánh nhìn, chớp mắt và cảm xúc sẵn có trên khuôn mặt. Chân lỏng, mực tiêm, hạt vật lý, chỉ số và dữ liệu lưu không đổi. Không thêm vật liệu hay lượt vẽ.
- Hình là ảnh cắt từ Unity Player chạy Metal trên macOS, cùng bố cục khi so trước và sau. Video lấy 70 khung hình E10 liên tục mỗi dòng từ bản quay Evolution Lab, 720 × 1280. Tốc độ phát 30 khung hình mỗi giây là nhịp ghi hình cố định.

## Kiểm tra ngày 25/12/2026

1. Chạy `python3 Tools/build-pet-life.py` rồi `bash Tools/Tests/PetPlayer.sh ink`. Bài `gaze-checks` đi ngược E10 về E0 trên cùng vật liệu cho cả 12 dòng. Chỉ 12 trong 132 tổ hợp dùng mắt mới. Đã kiểm tra thêm nhìn theo hai hướng, vuốt ve ở Home và ngủ ở 375 × 667, 430 × 932, 720 × 1612 và 768 × 1024.
2. So ảnh trước và sau cùng dữ liệu. Trong 150 ảnh Evolution Lab gồm 48 ảnh theo dòng, 100 mẫu E10 và một cặp đối chứng, 39 ảnh đúng phạm vi thay đổi. Ba bộ Ink Lab ở 430 × 932, 720 × 1280 và 720 × 1612 thay đổi đúng 4/12 ảnh mỗi bộ. Tổng 135 ảnh đối chứng giữ nguyên từng giá trị RGB.
3. Các lượt `motionchecks`, `after-acting`, `ink-checks`, `tablet-ink-checks`, `sample-ink-checks`, `evolution-atlas` và `evolution-turntable` đều đạt. `Tools/Tests/PetLife.sh` đạt 212.792 kiểm tra và `Tools/Tests/PetInk.sh` đạt 393 kiểm tra. Chưa đo trên điện thoại thật cho thay đổi này.
