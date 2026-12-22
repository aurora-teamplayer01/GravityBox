# Pet Life · Các phòng kính sau phản hồi chơi thử

Bản Mac dựng riêng từ bản sao Pet Life, ngày 21/12/2026. Lượt thử này cô lập đường đi và va chạm trước khi ghép bộ sao, sinh vật và luật hết oxy. Ảnh lấy từ Unity Player 430 × 932. Tần số 30 và 60 Hz ở đây là nhịp phát lại thao tác. Chưa đo hiệu năng trên iPhone.

| C01 · Kéo ngắn | C02 · Chúi qua khe | C14 · Vượt trụ |
| --- | --- | --- |
| ![Bàn tay dưới mũi tên](C01.png) | ![Kéo lên trái để chui xuống](C02.png) | ![Tay đòn khi qua trụ](C14.png) |

## C01 và C02

Mũi tên bạc hà chạy song song với đường kéo, cách tâm đầu ngón tay 31 đơn vị giao diện. Mũi tên màu vàng chỉ nơi cần đáp. Cự ly trên màn hình do camera chiếu từ độ dài cú kéo trong thế giới game. Chế độ giảm chuyển động giữ nguyên gợi ý tĩnh như ảnh C01 bên trên.

C01 dùng góc phóng 45°, lực 33% cho cú đầu. C02 kéo chếch lên trái để phóng xuống phải theo góc −27°, lực 50%. Ở lần thử dọc, vận tốc ban đầu trong C02 là (+1,96, −1,00) m/s. Cú tiếp theo bắt đầu tại x = −0,392 m, phía sau khe. C01 qua trong 2 cú, C02 qua trong 4 cú. Luồng `glass-story` 430 × 932 và `glass-story-skip` 768 × 1024 đều đi hết từ intro qua ba phòng mở đầu, chăm sóc, E1, C04 và E2. Luồng thứ hai còn đối chiếu góc, chiều kéo và lực gợi ý với cú phóng thật. `glass-story-reduced` tới đúng màn đầu và chưa tự bật.

## C09 và C10

Mỗi thùng có một khối va chạm đặc 90 × 60 × 120 mm, sáu vùng bám cùng chuyển động theo thân thùng. Giữ nguyên hành trình ray, vị trí cảm biến, khối lượng và lực của người chơi. Các lần thử bên dưới dùng Unity Player với biến `PET_QA` trỏ tới thư mục có tên tương ứng và `PET_ROOM` bằng số phòng.

- `c9-ram-controls-slime` và `c10-ram-controls-slime` kiểm tra có đúng một hộp va chạm, thùng chạm công tắc và cả 32 tâm hạt vượt mép trên sau cú bật kế tiếp. Lượt 60 Hz ở chỉ số 2 qua C09/C10 trong 12/15 cú. Lượt `ram-strong-slow-controls-slime` 30 Hz ở chỉ số 50 qua trong 12/14 cú. Các lượt đều thử lại từ HUD và thoát đủ 32 hạt.
- Trong bản phát lại thử sức, thay riêng cú đẩy bằng ba góc 0°, 21°, 42° chếch xuống về phía thùng, mỗi góc dùng 22% hoặc 94% lực. Cả 12 lượt qua được hai phòng. Bài thử nhận diện cú đẩy theo bước đã qua khe để không làm lệch kịch bản khi phải bật thêm trước đó.
- `cargo-four-recovery-slime` và `reactor-four-recovery-slime` gài bốn hạt qua mép trên đúng một lần khi khởi tạo. Lặp với `two` và `single`. Cả sáu lượt giữ một cơ thể, không có tâm hạt nằm trong thùng, thu lại và bám ổn định sau 0,167 giây rồi kéo bật ra được. Đây là thử tình huống kẹt riêng, không dùng để chứng minh lời giải. Các mẫu cũ ở bệ C08 và cột C10 vẫn qua.

## C12, C14, C16 và C18

Bốn phòng bắt đầu bên phải và thoát sang trái. Tọa độ x của thân, bệ, lỗ xuyên kính, van, trạm khí, lực đẩy và chỉ dẫn đổi đồng bộ. C11/13/15/17/19 thoát bên phải, C20 thoát ở trần. C14 có thêm bệ treo, điểm đón số 10. Cả hình và vị trí thân cứng dùng cùng quỹ đạo tròn. Tại lần đo gần giữa cung, tâm COghe cách tâm bệ 36 mm ở cả hai nhịp.

| Phòng | Chốt | Cú bật ở 60 Hz | Cú bật ở 30 Hz |
| --- | ---: | ---: | ---: |
| [C12](../../../LevelDesign/COghe/PetFlood/C12/README.md) | 16 | 17 | 17 |
| [C14](../../../LevelDesign/COghe/PetFlood/C14/README.md) | 18 | 19 | 19 |
| [C16](../../../LevelDesign/COghe/PetFlood/C16/README.md) | 20 | 21 | 21 |
| [C18](../../../LevelDesign/COghe/PetFlood/C18/README.md) | 22 | 23 | 23 |

`c14-gallery-controls-slime` chụp lúc tay đòn đi qua trụ. `c16-water-controls-slime` thử cùng cú kéo theo hướng trái, so quãng đường theo hướng cửa sau khoảng 0,17 giây. Trong không khí đạt 431 mm, dưới nước đạt 326 mm. Mỗi phòng trong bảng cùng C09 và C10 đều qua 10 lần kéo tự do bằng `wander-slime`. Số cú trong bảng là những đường đã hoàn thành, không phải mức tối thiểu bắt buộc.
