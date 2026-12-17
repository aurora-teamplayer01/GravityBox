# COghe · Hình thể theo môn tập

[So sánh với bản trước và đoán môn qua bóng](review.html) · [Bốn hướng chính](four.png) · [Thử các mức](mix.png) · [Màn chơi](room.png) · [Ứng dụng macOS](../../../Builds/COghePetLife/COghe-Abyss-Species-macOS.zip)

**16/12/2026 · Unity 6000.3.19f1 · macOS trên Apple M5, Metal · nhánh codex/coghe-pet-life, nền 32cbe42c cùng các thay đổi cục bộ.** Đây là bản thử tạo hình bằng hạt, chờ chủ dự án đánh giá. Các nhân vật được sinh trong Unity từ hình thể Đèn vực sâu của COghe. Bản thử hoạt động riêng, không ghi dữ liệu của game phát hành.

## Thử trên Mac

- **Training** hoặc F và Shift + F chọn môn. **Pet** hoặc B và N đổi cá thể. **Care** hoặc C đổi lịch chăm. Có thể kéo ngang để xem phía sau. Mũi tên trái và phải đổi E0–E9.
- Từ E1, chọn một trong bốn môn thuần, bấm **MIX** hoặc M và Shift + M. Ở E9 với lịch gốc, mỗi nấc tương ứng 300, 432, 640 và 960 điểm môn chính trong 1.200 điểm từ 240 lượt tập. Hệ thống tính 65% theo kỳ vừa rồi, 35% theo cả đời. Nút hiển thị trọng số sau làm tròn thành 25%, 36%, 53% và 80%. 25% là cân bằng. Mốc nhỏ có ít lượt nên tỷ lệ thực có thể lệch.
- Chạm một chỉ số để thêm 10 lượt thắng thử nghiệm vào kỳ đang xem. Đổi lịch tập để xóa các lượt cộng tay. Cách chấm 4 điểm chính và 1 điểm phụ cho môn khác vẫn giữ nguyên. Lịch nuôi là mô phỏng, chưa liên kết vòng đời nuôi pet thật.
- **Play with COghe** hoặc Space vào phòng tập. Phím 1, 2 và 3 chuyển S1, S5 và S6. Kéo rồi thả, X hiện hạt, Space quay về. Bản thử lưu lựa chọn riêng trên từng máy. P01 trong ảnh là mã cố định cho kiểm thử.

## Những phần cơ thể thay đổi

| Mã hình thể | Hướng | Đặc điểm nhìn thấy |
| --- | --- | --- |
| F00 Ironjaw | Sức mạnh | Dồn sức nặng lên tay trước, tăng tầm vai và kích thước nắm tay, phát triển sừng, gai vai và hàm ngang |
| F01 Skyray | Linh hoạt | Cổ uốn, thân gọn, vây lướt kéo dài, đổi góc đón gió và chóp vây |
| F02 Inkbloom | Sáng tạo | Mắt đơn, vòm đầu dạng chuông, tăng số cánh và chùm tua cuộn |
| F03 Bastion | Sức bền | Đầu hạ thấp, mai vòm rộng dần, tăng hàng giáp và bốn chân chịu lực |
| F04 Stormhorn | Mạnh + linh hoạt | Dáng chạy, sừng phân nhánh, vây ngắn |
| F05 Inkclaw | Mạnh + sáng tạo | Hai càng há cao và viền mang ở giữa |
| F06 Cragback | Mạnh + bền | Sừng giữa mặt và giáp gai nhô hai bên |
| F07 Silkwing | Linh hoạt + sáng tạo | Cánh màng chia thùy, cổ mảnh, đuôi uốn |
| F08 Tideguard | Linh hoạt + bền | Cổ dài nghiêng, hai vây bơi cong từ gốc |
| F09 Spiralight | Sáng tạo + bền | Mai xoáy lệch bên, mắt đơn và chân ngắn |
| F10 Eclipse | Cân bằng | Màn vòng cung hở, cặp mắt tròn, đuôi đôi |

[BodyPlan](../../../Studies/AbyssPlay/Assets/BodyPlan.cs) đặt khối đầu, thân và chi trong trường mật độ, tự tăng mẫu ở các chóp mảnh. [HybridSkin](../../../Studies/AbyssPlay/Assets/HybridSkin.cs) thu hình khi bay và chui khe. [Fronds](../../../Studies/Abyss/Assets/Abyss/Fronds.cs) dựng vây và tua. [Skin.shader](../../../Studies/Abyss/Assets/Abyss/Skin.shader) vẽ mắt, miệng, sắc tố và vân giáp. Dùng chung 32 hạt vật lý ở 120 Hz. Hạt phụ và mẫu mật độ tạo hình không thêm lực, mục tiêu điều khiển hoặc collider. Ba màn lấy từ bản Slime 8223e30e.

## Kết quả

| Bóng chính diện, 11 họ × 10 mã nở | Bản trước | Bản này |
| --- | ---: | ---: |
| E3 | 55/110 | 108/110 |
| E9 | 78/110 | 110/110 |

[Phương pháp và kết quả](families.json) · [Bóng chi tiết](detail.json) · [10.000 mẫu theo cấp](population.json) · [10.000 cá thể cùng hướng](peers.json) · [Nhật ký](results.txt) · [Cách chạy lại](../../../Studies/AbyssPlay/README.md#phiên-bản-phân-hóa-hình-thể)

- Công cụ chọn bóng có phần giao chia phần hợp lớn nhất trong các cá thể **khác mã nở**, so trên bóng trắng cùng tư thế, chuẩn hóa về 96 × 96 và cho phép căn lệch 2 điểm. Ở E3, hai mẫu Cragback và Spiralight bị nhận nhầm với dạng có mai khác. E9 có 510/550 cặp khác hướng cùng mã nở ít chồng khít hơn trước khi tính trung bình góc trước và góc 43°. Phép thử này đo hình học. Bài đoán môn trên trang ảnh để người chơi tự kiểm tra, không thu thập dữ liệu.
- 10.000 mẫu E0–E9 có 0 thân rời và 0 ảnh chạm biên trong 20.000 ảnh. 0/49.500 cặp cùng mã nở khác hướng vượt ngưỡng chồng khít 93% ở cả hai góc. 760/544.500 cặp trong bộ tổng vượt ngưỡng, đều là cặp cùng họ. Con số trước đây là 43/544.500. Độ đa dạng trong họ giảm khi nhấn mạnh đặc trưng chung. Khung máy ảnh phòng thử cũng rộng hơn để chứa cánh và tua dài. Tỷ lệ bóng được chuẩn hóa trước khi so.
- Kiểm tra riêng E9 Silkwing, 10.000 mã nở cùng lịch tập và chăm cho 9.999 bộ bóng khác nhau ở độ phân giải đo. 19/495.000 cặp lấy mẫu gần trùng ở cả hai góc. Hai bộ 10.000 có một phần cá thể chung. Không cam kết mọi hình dáng khác nhau tuyệt đối.
- 14 hồ sơ, gồm cả 11 họ E9, chơi tự động ba bài Slime. 42/42 lượt thoát với 32 hạt. 9.920 lượt kiểm tra trước và sau vẽ không phát hiện thay đổi vị trí hoặc vận tốc. 434 khung hình được ghi số thành phần của thân đều có một khối. Chỉ số này kiểm tra phần thân chất lỏng, không đo va xuyên của mọi vây và tua. Hai lần kiểm tra giao diện ở 720 × 1280 và 720 × 1612 đạt. Có cảnh báo luồng Mono khi đóng ứng dụng sau bài thử. Không ghi nhận ngoại lệ C# trong các lượt cuối.
- Mẫu nhiều tam giác nhất trong 270 lần chụp chi tiết là Bastion E9 với 47.220 tam giác cho lớp tạo hình. Chưa đo FPS hay nhiệt trên điện thoại. Các nhịp 30 và 60 là thông số mô phỏng của kiểm thử. Đồ họa này vẫn cần đo trên thiết bị mục tiêu trước khi dùng cho bản mobile.
