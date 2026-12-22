# COghe · Living Bridge

[Quy trình](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Hình ảnh](../../../ArtDirection/COghe/STYLE_RULES.md) · [Pet Life](../../../../PLANS/COGHE_PET_LIFE_GDD.md) · [Mã trò chơi](../../../../Studies/PetLife/Assets/Arcade/LivingBridge.cs)

## 1. Định danh, phạm vi và trạng thái

`PetLivingBridge` · Living Bridge · Sáng tạo · [v3 · 21/12/2026](../../../Verification/COghePetLife/MiniPhysics/README.md). Bốn bài luyện trong Pet Life dùng chung sinh vật, điều khiển một ngón và âm thanh với bản thử thứ ba trong [Play Lab](../../../../Studies/PetLife/Assets/Arcade/LifeArcade.cs). Mô phỏng đã qua kiểm tra, cần chơi thử các bài mới trên máy thật.

[Ảnh E1–E4 bản v2](../../../Verification/COghePetLife/MiniGames/review.html) · [Kiểm tra tích hợp, năng lượng và điểm thưởng](../../../Verification/COghePetLife/MiniGames/README.md)

## 2. Mục tiêu trải nghiệm

Kéo một tua đàn hồi từ COghe qua các chốt sao để lấy kẹo. Đường đưa kẹo về miệng phải luôn xuôi dốc. Khi gặp gai, người chơi khám phá cách đổi hướng bằng các khuyên tím. Mỗi bàn thưởng thêm 25 điểm khi hoàn thành mà chưa từng móc sai.

| Bậc mở sớm nhất | Số kẹo | Mã bàn trong `LivingBridge` | Điều mới cần nhận ra |
|---|---:|---|---|
| E1 | 2 | 0, 1 | Nối hai sao theo vệt sáng, rồi tự nối ba sao lệch bên |
| E2 | 3 | 2–4 | Bẻ tua bằng khuyên giữa hai sao. Thử cặp khuyên đối xứng trước khi gặp nhánh cụt |
| E3 | 4 | 5–8 | Nối khuyên tia chớp xanh trước khi chạm sao hoặc kẹo có khoá |
| E4 | 5 | 9–13 | Kích hoạt lần lượt hai khuyên điện, chọn đúng nhánh và tránh gai |

## 3. Phác thảo và thao tác

Góc chính diện cố định, khung dọc 390 × 844 trong vùng an toàn. Đầu tua tại (195,621), kẹo ở (195,183). Hai bên bảng có thể đổi chỗ theo hạt giống lượt chơi. Phác thảo mã bàn 2 nhìn từ phía người chơi, đọc từ dưới lên.

```
                 kẹo
                  ★
      khuyên    gai đỏ    khuyên
                  ★
                 COghe
```

Chạm thân hoặc chốt rồi kéo qua các chốt. Có thể nhấc ngón và nối tiếp từ chốt cuối, hoặc chạm lần lượt từng điểm. Bán kính bắt chốt 32 đơn vị. Chạm lại một điểm cũ để thu tua về đó. Undo lùi một điểm. Xoay hộp, bề mặt bám trượt và lỗ thoát của Spatial không áp dụng trong bài này.

## 4. Lời giải và phục hồi

Ví dụ cho năm bàn Play Lab khi chưa lật ngang. Các chốt đi lên từ chân, kết thúc ở kẹo.

| Bàn | Nối theo thứ tự | Thử cách khác |
|---|---|---|
| 1 | Sao trái, sao phải | Thử bỏ qua sao để thấy vòng nhắc |
| 2 | Sao dưới, khuyên trái, sao trên | Khuyên phải cũng được |
| 3 | Sao trái, khuyên trái, sao phải | Nhánh phải vướng gai, quay lại |
| 4 | Khuyên phải dưới, sao phải, khuyên trái, sao trái | Khuyên trên bên phải cũng tới sao trái |
| 5 | Khuyên trái dưới, sao dưới, khuyên trái giữa, sao trên, khuyên trái trên | Thử hai khuyên ngoài cùng bên phải thay cho hai khuyên đầu và cuối |

Trong bài luyện, ăn hết kẹo của bậc đang chơi là thắng. Không giới hạn thời gian. Móc sai báo chính xác vị trí đang vướng và giữ các chốt đã đúng. Tạm dừng buông đầu tua tự do, giữ các chốt. Retry tạo lại cùng bảng.

Trong v3, khuyên điện thay đổi theo lần thắng. Khi Undo qua chốt điện thì khoá đóng lại. Nếu báo thiếu chốt, chạm vào khuyên tia chớp đang sáng trước khi tiếp tục. Kẹo lăn trên chính đường cong hiển thị, cập nhật gia tốc dọc tiếp tuyến ở 120 Hz và giữ lại một phần đà theo góc chuyển đoạn.

Các đường dưới đây của v2 là ví dụ trước khi đặt chốt điện. Để kiểm tra chín bàn bổ sung, đánh số chốt theo thứ tự gọi `Add` trong mỗi bàn, bắt đầu từ 1 sau gốc tua. Mỗi hàng kết thúc bằng việc chạm kẹo. Bảng này chỉ dùng để kiểm tra.

| Mã bàn | Một đường nối qua các chốt | Điều cần thử |
|---|---|---|
| 1 | 1 → 2 → 3 | Bỏ qua sao thứ hai |
| 3 | 1 → 2 → 3 → 4 | Đi thẳng từ sao thứ hai lên sao cao nhất |
| 5 | 1 → 3 → 4 | Đổi chốt đầu sang 2 |
| 6 | 1 → 2 → 3 → 4 | Kết thúc bằng khuyên 5 thay cho 4 |
| 8 | 1 → 2 → 4 → 5 → 6 | Đổi 2 thành 3 |
| 10 | 1 → 3 → 4 → 5 → 7 | Thử thêm khuyên 6 và quay lại |
| 11 | 1 → 3 → 4 → 5 → 6 → 7 | Thử bỏ qua khuyên 4 để rút ngắn đường |
| 12 | 1 → 2 → 3 → 4 → 5 → 6 | Đi thẳng tới kẹo sau sao thứ ba |
| 13 | 1 → 3 → 4 → 5 → 6 → 7 → 8 | Chọn nhánh 2 ở bước đầu, sau đó bẻ tua hai phía |

## 5. Cơ quan và kiến trúc

Mỗi chốt phải cao hơn chốt trước ít nhất 22 đơn vị. Không thể nối qua một sao chưa thu. Kiểm tra khoảng hở tối thiểu 39 đơn vị đến tâm gai trên mười đoạn của đường cong. Cộng bán kính kẹo 18, gai 20 và một đơn vị đệm. Kẹo tăng tốc theo độ dốc, giảm tốc ở góc rẽ và thu dần tua khi lăn. Logic tự quyết định chốt và điểm. Cảnh vẽ đọc kết quả. Không chia vật chất, đổi lực của thú hay can thiệp các phòng Slime.

## 6. Hình ảnh, animation và âm thanh

Sinh vật 3D nhìn theo đầu tua và kẹo. Tua vẽ trên lớp điều khiển chung. Chốt sao màu vàng, khuyên rỗng màu tím, gai đỏ có dấu chéo. Khi móc đúng, chốt sáng xanh và hiện dấu kiểm kèm tiếng ngắn. Kẹo về tới nơi, bé nhai và bật tim. Giảm chuyển động giữ đường đi và hạn chế lắc, xoay, nhún.

## 7. Độ khó và chi phí

Mỗi bàn có một đến bốn đường chính. Số gai từ 0 lên 4, tối đa tám chốt trung gian. Cấp phát mảng lúc tạo lượt. Đường nối, khuyên và gai dùng lại lớp vẽ của PetUI. Chưa đo CPU, GPU và cấp phát khi chạy thật.

## 8. Chơi thử và hồi quy

V2 dùng Mono và UnityEngine.CoreModule với PetTouch, PetArcade, LivingBridge và lớp vẽ giả lập. Mỗi chế độ chạy 32 hạt giống ở 13 / 15 / 30 / 60 / 90 / 120 Hz. Các lượt giải phát cử chỉ thật qua `Demo`, riêng lượt phục hồi thêm 75 mẫu chạm ngẫu nhiên và hủy cử chỉ mỗi hai giây trong 22 giây đầu. Không ghi điểm bằng cách đặt trực tiếp trạng thái.

| Chế độ | Giải / phục hồi | Giây mô phỏng khi giải |
|---|---|---|
| Bậc 1 | 192/192 và 192/192 | 8,58–9,08 |
| Bậc 2 | 192/192 và 192/192 | 14,53–15,33 |
| Bậc 3 | 192/192 và 192/192 | 21,21–22,46 |
| Bậc 4 | 192/192 và 192/192 | 35,52–37,77 |
| Play Lab | 192/192 và 192/192 | 24,48–25,80 |

Đã thử chạm thân rồi nhả, từ chối mở lượt và đếm số lần thu năng lượng bằng hàm thay thế. Chạm thân chưa mở lượt. Từ chối chặn được nối chốt. Mỗi lượt thắng gọi hàm đúng một lần.

Kết quả riêng của Play Lab v1 ở 12,5 / 15 / 25 / 30 / 45 / 60 / 90 / 120 / 144 Hz với 32 hạt giống.

- 288/288 lượt kéo liên tục qua cả năm bàn bằng Demo, đạt 750 điểm trong khoảng 24,4–25,9 giây mô phỏng.
- 288/288 lượt phục hồi sau 75 mẫu đầu vào ngẫu nhiên mỗi bàn, hủy trong khi kéo ở 22 giây đầu, rồi tiếp tục bằng động tác bình thường.
- Nếu hệ thống hủy liên tục giữa đường, có thể chạm từng chốt thay cho kéo liền mạch.

## 9. Hiệu năng thiết bị

Tần số trên là bước mô phỏng. Thời gian hiển thị, nhiệt và thao tác thật trên iPhone cần đo độc lập.

## 10. Tích hợp và nghiệm thu

Trong luyện tập, bậc sau yêu cầu đủ mốc tiến hóa và đã qua bậc trước của trò này. Chỉ mở lượt khi gắn được chốt hợp lệ đầu tiên. Model quản lý năng lượng, điểm cao và thành tích theo từng bậc, tách khỏi 31 bài cũ. Play Lab giữ năm bàn mã 0, 2, 4, 7, 9, chỉ lưu điểm trong phiên và miễn năng lượng. Cần theo dõi người chơi có tự nhận ra khuyên tím giúp bẻ đường tua ở bàn 2 và có tự tìm cách sửa khi vướng gai.
