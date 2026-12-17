# COghe · Đèn vực sâu · Bản Liquid trên macOS

[So sánh trực tiếp với bản trước](review.html) · [Phim Unity](abyss.mp4) · [Số liệu trích từ Player](results.txt) · [Cách dựng](../../../Studies/Abyss/README.md)

Bản thử ngày 16/12/2026 cho phòng nuôi Pet Life. Mở `Builds/COghePetLife/COghe - Abyss Liquid.app`. Bản cũ `COghe - Abyss.app` vẫn ở cùng thư mục. Hai ứng dụng có tên và định danh riêng. Bản thử không ghi vào hồ sơ nuôi, tiến trình chiến dịch hay bản phát hành.

## Thử bằng tay

1. Dùng **1 / 2 / 3** để chọn E0 / E3 / E9. Kéo chéo từ đầu, giữ chuột, ép xuống bàn rồi thả. Lặp lại với **X** để xem 32 điểm, các liên kết đang thay đổi và chuỗi phụ. Các hạt cơ thể màu cam và xanh ngọc, tua đỡ táo màu kem, điểm tự do ở vây, râu và tua sát bàn màu tím. Vòng rỗng là gốc neo.
2. Chạm khoảng trống bên trái E0, kéo táo tới miệng E3 hoặc bấm **Space** để cho ăn. **F** khép và mở vây E9. Ở E3 và E9 thử kéo giọt sáng. **B** bớt hoặc thêm 16 điểm phụ khi đã buông chuột.
3. **C** quay mặt về trước, **H** ẩn giao diện, **R** về dáng ban đầu, **M** bật hoặc tắt tiếng. Phim thu từ ứng dụng với giao diện và tiếng tắt, 522 khung ở 30 FPS. Đo hiệu năng ở lượt riêng.

## Hình dáng được dựng ra sao

Mỗi khung hình lấy vị trí thật của 32 hạt do [CohesiveOrganism](../../../Assets/_Game/Venom/Runtime/CohesiveOrganism.cs) điều khiển. Lực trong phòng nuôi giúp mười hạt ở đế, sáu hạt ở cổ và mười sáu hạt ở vùng mặt tụ về tư thế nghỉ. Khi ép, chúng dàn ngang, thay đổi liên kết. Khi nhấc, các hạt gần tay đi trước. [Mantle](../../../Studies/Abyss/Assets/Abyss/Mantle.cs) dùng các điểm vừa mô phỏng để tạo trường mật độ. [LiquidField](../../../Studies/Abyss/Assets/Abyss/LiquidField.cs) tính lại bề mặt, kể cả đầu và hàm, bằng Surface Nets. Mẫu nội suy trên liên kết và hai mẫu lõm ở rãnh miệng chỉ dùng khi dựng hình.

Mắt, đốm má, khoang miệng và răng là chi tiết của vật liệu. Râu, đèn, vây và tua có bề mặt riêng bám theo các điểm chuyển động. E0 có thêm 8 điểm cho tua. E3 thêm 16 điểm cho râu và gân vây ngoài 8 điểm tua. E9 thêm 16 điểm nữa cho hai gân và hai tua đáy. Các điểm phụ không mang khối lượng va chạm của lõi. Lực hồi về dáng nghỉ, cách chia hạt trên cơ thể và cách dựng da là phần riêng của thử nghiệm này. Chưa thử qua khe trong bài tập, lưu hình thái hay chạy trên điện thoại.

## Kiểm tra biến dạng

Kịch bản dùng cùng hàm nhận vị trí con trỏ với cửa sổ chơi. Chụp ở 720 × 1260 với mô phỏng 30 khung mỗi giây, vật lý 120 Hz. Chiều cao bên dưới tính theo bề mặt nhìn thấy của khối mực, từ đỉnh xuống đáy, bỏ qua râu, vây và tua. Trang xem ảnh có thêm phép đo riêng theo khoảng cách dọc giữa tâm hạt cao nhất và thấp nhất.

| Mốc | Nghỉ | Kéo chéo | Ép xuống | Sau buông khoảng 1,53 giây |
|---|---:|---:|---:|---:|
| E0 | 1,713 | 2,529 | 0,440 | 1,645 |
| E3 | 2,046 | 2,861 | 0,479 | 1,988 |
| E9 | 2,237 | 3,051 | 0,621 | 2,194 |

Sau khi buông, bề mặt trở lại 96–98% chiều cao nghỉ. Hai lượt chụp đều đạt, mỗi lượt 35 ảnh. Lượt thứ hai bắt đầu ở cấu hình giảm điểm phụ, 480 × 840. Mỗi lượt còn có thao tác kéo ra ngoài khung, đổi hướng liên tục, thử mức điểm phụ còn lại, bật sơ đồ, cho ăn lặp khi đang nhai và kiểm tra chỉ ghi nhận một miếng. E0 có kiểm tra dấu mực, E9 có kiểm tra khép vây. Mỗi khung kiểm tra hai điều độc lập, gồm nhóm liên kết vật lý và số vỏ ngoài của lưới. Khi hai miền mực chạm nhau, túi khí kín hướng mặt vào trong được loại bằng thể tích có dấu. Mảnh tách ra ngoài dù nhỏ vẫn được tính.

## Hiệu năng trong ứng dụng

Máy Apple M5, Metal, Unity 6000.3.19f1, cửa sổ 900 × 1576, giới hạn 60 FPS. Mỗi dạng bỏ 120 khung làm nóng rồi đo 400 khoảng thời gian giữa khung khi tương tác, bao gồm thời gian chờ. Đây là số đo của cả ứng dụng, không tách chi phí CPU và GPU.

| Mốc | FPS trung bình | P95 (ms) | Lâu nhất (ms) | Số khung trên 20 ms |
|---|---:|---:|---:|---:|
| E0 | 60,00 | 16,789 | 17,058 | 0 |
| E3 | 60,00 | 16,801 | 17,127 | 0 |
| E9 | 60,00 | 16,752 | 16,989 | 0 |
