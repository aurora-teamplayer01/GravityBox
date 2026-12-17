# COghe · Lớn lên cùng nhau

**17/12/2026** · [Xem ảnh và tự so sánh lịch luyện tập](review.html) · [Ảnh E0 và E9](export.png) · [Kết quả](checks.txt) · [Dữ liệu mô phỏng](economy.csv)

## Thử trên Mac

Trong `Builds/COghePetLife`, mở **COghe.app** để chơi bằng hồ sơ thường. Hai lối tắt **COghe - Fresh Start.command** và **COghe - Grown Pet.command** mở một phiên tạm từ buổi đầu hoặc với mẫu E9. Thoát phiên sẽ bỏ thay đổi trong hồ sơ tạm. Ảnh đã chủ động lưu vẫn còn.

1. Từ E2, chạm lời nhắc của bé ở Home để xem phần chăm hoặc tập còn thiếu. Đủ thắng và tổng điểm nhưng còn một môn dưới ngưỡng thì chạm để vào đúng môn. Nếu chỉ thiếu XP, xem Care để biết còn phải hồi bao nhiêu điểm và bao giờ có thể nhận thưởng.
2. Mở Training → Records. Dấu tích tính từng bài đã qua, sao tính từng bài thắng đủ năm hạng. Chọn một môn để mở bài đã mở khoá và có ít lần hoàn thành nhất. Có thể xem rồi quay lại, chỉ trừ năng lượng khi bắt đầu chơi. Hồ sơ làm mẫu có tiến độ giả lập.
3. Mở Album → máy ảnh, chọn **Then & now**, đổi kỳ cũ bằng mũi tên, kéo ngang để quan sát. Mỗi chấm màu cho biết môn trội của một kỳ. Chỉ xem được các kỳ đã đạt. Ở E9 có thể mở nhanh từ bảng tiến hoá hoặc từ Home khi bé đang khoẻ.
4. Bấm **Save photo**. Trên Mac, xem trong `~/Pictures/COghe`. Ảnh PNG dọc 2:3 không chứa nút, trạng thái hệ thống, mã cá thể hay dữ liệu lưu game. Không cần tài khoản. Trong các lượt kiểm tra, ảnh được lưu vào thư mục thử riêng.

## Phạm vi đã kiểm tra

Ảnh trong thư mục lấy từ Unity Standalone trên macOS. 480 × 1.040 và 768 × 1.024 là kích thước cửa sổ thử. Mỗi tỷ lệ có 960 góc kiểm tra khung hình cho 12 dòng, 10 kỳ và 8 hướng. Kiểm tra thêm luồng từ sơ sinh, chọn môn, điều kiện chăm, báo thức khi đang ở nền bằng đồng hồ giả lập, phục hồi hai phiên, đổi màu, xuất rồi đọc lại PNG, trở về đúng trang và không trừ Drops.

Bản iOS thường đã xuất sang dự án riêng `COghe-Game-iOS`, biên dịch Release với Xcode cho thiết bị iOS, chưa ký và chưa cài. Trên iOS dùng bảng lưu tệp của hệ thống. Android 10 trở lên dùng thư viện ảnh, bản cũ hơn dùng thư mục riêng của app. Chưa kiểm tra trực tiếp thao tác lưu trên điện thoại hoặc đo FPS mobile ở lượt này.

## Tái hiện

Từ thư mục gốc, cần có Unity và bộ công cụ C# theo [README](../../../../README.md).

```sh
python3 -B Tools/build-pet-life.py
sh Tools/Tests/PetLife.sh
sh Tools/Tests/PetGlassIntro.sh
sh Tools/Tests/PetGestures.sh
for suite in memories all orbit intro intro-tablet wash toys ranks
do
    bash Tools/Tests/PetPlayer.sh "$suite" || break
done
sh Tools/Tests/PetTrainingEconomy.sh
sh Tools/Tests/PetTrainingEconomy.sh --session
python3 -B Tools/build-pet-life.py --ios --ios-folder COghe-Game-iOS
```

## Thử cân bằng XP trước khi triển khai

Bảng dưới đây lưu giả thuyết trước khi triển khai. [Xem luật đã chạy trong game](../TrainingRhythm/README.md). Biểu đồ dùng cùng dữ liệu với `economy.csv` và [16 trạng thái trong một phiên](session.csv). Hai mức thưởng XP luyện tập chỉ tồn tại trong mô phỏng. Ở bản trước, game chỉ cộng XP khi chăm đúng nhu cầu. Không có giới hạn thời gian chơi trong ngày. Thử điều chỉnh số trận trong biểu đồ để xem vì sao trả XP cho mọi lượt ảnh hưởng mạnh nhất tới người chơi nhiều.
