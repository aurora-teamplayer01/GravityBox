# Từ ống nghiệm sang Glass House

## Người chơi thấy gì?

Ở cuối phim, COghe chạm đáy ống, chào, lè lưỡi, nhảy hai nhịp và liếc mắt trêu người chơi. Chuỗi biểu cảm lặp cho đến khi có một lần chạm mới ở bất kỳ đâu trên màn hình. Bé thu người, bật qua cổng rồi rơi xuống phòng kính đầu tiên. Nút **Skip** chỉ kết thúc phim và đưa bé tới tư thế chờ trong ống. Người chơi phải chạm lần nữa để bật qua cổng. Khi bật giảm chuyển động, bé đợi chạm rồi chuyển thẳng sang phòng.

## Quy tắc của phòng đầu

- Chỉ C01 đổi điểm xuất hiện lên cao. Trọng lực đưa cả 32 hạt xuống sàn. Khi ít nhất hai hạt bám gần đáy, cơ thể nhả kính một lần rồi nhận lại một phần tốc độ rơi theo chiều ngược lại. Biểu cảm, độ nén và ánh chớp chân không thay vị trí va chạm.
- Lần đáp đầu không tính là lần bật của người chơi, không trừ năng lượng và không tự mở đệm. Khi đã bám, mũi tên vàng nhún phía trên đệm. Đệm được nhấn thì cửa mở và mũi tên xanh chuyển động về phía lối ra. Giảm chuyển động giữ các chỉ dẫn đứng yên.
- Đưa ứng dụng xuống nền sẽ hủy ngón tay đang kéo. Khi trở lại phòng, trò chơi chỉ bỏ trạng thái tạm dừng do hệ điều hành gây ra. Nếu trước đó người chơi đã bấm **Pause**, bảng tạm dừng vẫn chờ **Continue**.
- Ngay khi qua phòng hướng dẫn, XP được ghi đúng một lần. Bảng chiến thắng đợi người chơi bấm **Next room**.

## Cách kiểm tra

Build trên macOS bằng `python3 Tools/build-pet-life.py`. Các lệnh sau dùng hồ sơ tạm.

- `bash Tools/Tests/PetPlayer.sh cinema` kiểm tra thời gian chờ chạm, lè lưỡi, nhảy, các nhánh bỏ qua phim, giảm chuyển động và cú nảy.
- `bash Tools/Tests/PetPlayer.sh glass` gửi callback tạm dừng, mất tiêu điểm và trở lại trong khi đang kéo, rồi lặp lại lúc người chơi đã chủ động dừng. Tiếp theo thử lại và đưa đủ 32 hạt ra cửa bằng thao tác kéo thả bình thường.
- `bash Tools/Tests/PetPlayer.sh intro` đi qua ba phòng, kiểm tra XP trước khi bấm nút chuyển phòng và tiếp tục chuỗi chăm sóc.

Callback trên macOS mô phỏng trình tự hệ điều hành. Cần thử đa nhiệm trên iPhone thật để xác nhận khi vuốt về Home, đổi ứng dụng hoặc khóa màn hình giữa lúc kéo.

## Kết quả Unity 6000.3.19f1 trên macOS

- Hồ sơ mới chờ đến khung hình 1.220 ở 60 Hz và chỉ nhảy sau cú chạm ngoài vùng chữ. Không mất lượt, không kéo nhầm khi đổi cảnh. Cả sáu trường hợp trong bộ kiểm tra phim đều qua, gồm ba thời điểm bỏ qua phim, hai tỷ lệ màn hình và chế độ giảm chuyển động.
- Tâm khối hạt rơi 49,9 cm theo đơn vị mô phỏng. Lần đầu chạm sàn ở 0,308 giây, giữ va chạm khoảng 40 ms và nảy lên 9,6 cm. Mặt COghe vẫn hiện trong lúc đáp. Sau đó cả hai lần thử ở 30 và 60 Hz đều giải C01 bằng hai cú bật, một đệm và không trừ thêm năng lượng khi thử lại. Các tần số này dùng để kiểm tra thao tác ở hai nhịp khung hình cố định. FPS thực tế trên điện thoại cần đo riêng.
- Thử 10 cú kéo với hướng và lực khác nhau ở C01 giữ đủ hạt và chỉ trừ năng lượng của một lượt. Thử ở E0 và E10 đều thoát đủ 32 hạt. Tạm dừng trong lúc kéo rồi trở lại không tạo cú bật ngoài ý muốn. Tạm dừng bằng nút trên HUD vẫn chờ người chơi xác nhận.
- Hai hồ sơ 430 × 860 xem đủ phim và 768 × 1024 bấm **Skip** đều đi qua ba phòng hướng dẫn, nhận 8 XP sau mỗi phòng, vào bếp, tắm, chơi bóng, lên E1, trở lại phòng 4, tập ba bài, phơi nắng và lên E2.
