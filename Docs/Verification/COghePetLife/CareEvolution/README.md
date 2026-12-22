# COghe · Cùng gen, khác cách chăm

[Chọn dòng và kỳ để xem](review.html) · [Kraken E8 → E9](kraken.jpg) · [Năm lời chào](home.mp4) · [Chín kỳ Stag](stag.jpg) · [60 chân dung E9](species.jpg)

## Thử nghiệm ngày 18/12/2026

Chụp trực tiếp từ Unity Player trên macOS. Ảnh đặt cạnh nhau dùng vùng chân dung trong Album, giữ nguyên màu tự nhiên. Video ghép năm lượt vào Home, mỗi lượt 60 khung ở 30 hình/giây rồi phát lại chậm một nửa. Ô E8 trong video là ảnh mốc. Nhịp quay được đặt trước để đồng bộ, không dùng để kết luận FPS trên điện thoại.

**Đối chứng Kraken.** Năm lượt dùng chung mã sinh, lịch tập, cử chỉ chăm sóc, đồ chơi và bốn chỉ số lúc nở (95/100). Đến E8, cả năm đều có lịch sử cân bằng giống nhau. Kỳ cuối bắt đầu với một nhu cầu ở 97 và ba nhu cầu khác ở 65, hoặc cả bốn ở 85. Cho trôi hai giờ mô phỏng, rồi đưa bốn thanh về 95 ngay trước khi tiến hoá. Mỗi nhánh tạo một sắc tố, hình dáng và lời chào khác nhau. Cùng điểm số lúc nở không ghi đè lịch sử trong kỳ.

**Đối chứng bằng thao tác.** Một bài riêng dùng các hàm chơi thật của mô hình với ba lượt thắng, táo, tắm, nắng và chơi bóng. Chỉ thay đổi hành động nào được làm trước khi đợi 400 giây. Cả năm cùng kết thúc ở mức 100 / 100 / 74 / 85. Trong mỗi công thức, 29 giá trị đầu trùng nhau và bốn số lịch sử ở cuối cho đủ năm kết quả. Đây là bài kiểm tra có đồng hồ mô phỏng, tách khỏi kịch bản hướng dẫn người mới.

**Tải lại dữ liệu.** Ghi trung bình theo thời gian vào công thức v3 tại lúc nở. Trang v1/v2 giữ nguyên. Kiểm tra từ chối công thức sai, nâng cấp hồ sơ v7, hồ sơ chứa hai thế hệ công thức, lỗi ghi giữa chừng, ngủ khi đóng game, đồng hồ lùi và tăng dần ảnh hưởng trong 60 giây đầu sau hướng dẫn.

## Kết quả

| Phạm vi | Kết quả |
|---|---|
| Lịch sử, ranh giới chênh lệch 5/6 điểm, lưu, nạp và phục hồi | 357 kiểm tra đạt |
| Tiến độ game, hướng dẫn mở đầu, thao tác | 192.123 kiểm tra Pet Life và 8.958 kiểm tra buổi đầu đạt. Thử cử chỉ ở 15, 30, 60 và 120 Hz mô phỏng |
| Cân bằng | 15 lịch chơi. Lịch bốn lượt thắng mỗi ngày, ngủ hằng đêm vẫn đến E9 ngày 65 |
| Hình thể | 12 dòng, mỗi dòng 5 lượt nuôi từ E0 tới E9, tổng cộng 540 lần tiến hoá. Có 60 mẫu cuối. Riêng Kraken chỉ đổi cách chăm ở kỳ cuối |
| Chân dung | 480 góc đơn E9 và 480 góc đôi E8–E9. Đã tăng khoảng trống cho vây cao ở Mantis, Spectre và Hydra sau khi phát hiện lỗi khung ảnh Mantis ở 45° |
| Home | Đủ năm lời chào. Tắt hiệu ứng khi xoay phòng, bé mệt, tâm trạng thấp hoặc bật giảm chuyển động |
| Hồi quy | Buổi đầu tới E2, chuyển động 9 lần nở, xem lại, bỏ qua, Album và nhuộm, 7 phòng, 24 bài tập, 7 phòng kính ở E0 và E9, 16 thử thách mini game trên hai tỉ lệ khung hình đều qua trong quá trình triển khai |
| Chạy lại | Một lượt đồng thời lỗi bước xoa xà phòng trên khung tablet. Chạy riêng trên cùng bản cuối thành công 3 lần liên tiếp ở 768 × 1024. Test tắm thường và tốc độ thấp cũng đạt. Chưa xác định nguyên nhân của lần lỗi khi chạy đồng thời |

## Tái hiện

Chạy từ thư mục gốc. Các bài dưới dùng hồ sơ riêng. Khi chạy bài có kéo thả, để cửa sổ game giữ tiêu điểm, không chạy nhiều bản cùng lúc.

```sh
sh Tools/Tests/PetCareHistory.sh
python3 -B Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh care-forms
bash Tools/Tests/PetPlayer.sh care-welcome
bash Tools/Tests/PetCareReport.sh
bash Tools/Tests/PetPlayer.sh orbit
bash Tools/Tests/PetPlayer.sh wash
```

Bản dựng nằm ở `Builds/COghePetLife/COghe.app`. Thư mục `Artifacts/PetLifeRuns/` giữ ảnh và log thô trên máy dựng. Các thẻ ảnh và video được ghép lại bằng Swift/AppKit và FFmpeg.
