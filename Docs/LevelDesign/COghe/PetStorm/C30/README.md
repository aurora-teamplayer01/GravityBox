# C30 · Storm Core · Lõi bão

## 1. Định danh, phạm vi và trạng thái

**Storm Lab · 23/12/2026 · Codex** · `coghe.pet.c30` · Campaign 30 · `Assets/Playable/COgheSlimeS130.unity` · `Room30.asset`.

[Thiết kế cũ · Break Quarantine](../../PetFoundry/C30/README.md) · [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc và chú giải](../README.md).

| Mốc | Bằng chứng |
| --- | --- |
| Bố trí | Sơ đồ mục 3, nhánh `case 30` của `DrawStorm` |
| Qua ba chốt | Lượt thử trên Mac đã kích hoạt B → A → C và mở E |
| Về đích | Đã ghi nhận 32/32 hạt qua E ở 30 và 60 Hz bằng 10 cú thả, không dùng trợ lực. Xem [biên bản theo bản dựng](../../../../Verification/PetStorm/README.md). |

## 2. Mục tiêu và vị trí

Khép lại chương bằng ba kiểu bám khác nhau. Dùng băng để lao vào nước, bám đáy bể rồi đổi sang treo ngược dưới bệ. Từ chân giếng gió bên phải, ngắm một đường đủ hẹp để bật xuyên khoảng trống giữa hai trống nảy và vọt lên tận trần. Người chơi tự tìm đường quay về bên trái khi cực đổi dấu.

Yêu cầu E5 và tổng 230 điểm luyện tập ở lần mở phòng đầu. Không chỉ từng bước, không bắt đi theo thứ tự của tuyến thử. Chốt tường phải và E cách xa nhau để người chơi cần nghĩ đường về trước khi tới đỉnh giếng.

## 3. Bản vẽ và điều khiển

![C30 nhìn chính diện, băng qua cửa thấp, túi thở, giếng gió và cửa trần](room.svg)

Hộp 2.830 × 2.040 mm, mực nước 431 mm. S nằm trên bệ trái cao 555 mm. Băng tải dẫn qua cửa đầu ở x = 961 mm. A ở gầm bệ, B ở đáy, C trên vách phải tại y = 1.792 mm. E ở trần tại x = 621 mm, lệch trái so với cửa trên. Khe chân lá tím bên phải cao 76 mm. Vòm lấy hơi ở x = 838 mm và x = 1.831 mm ngay trên B.

Kéo ngược rồi thả từ mặt đang bám. Không xoay hộp. Camera theo thân và ngừng dịch khi kéo. Giữ bản đồ để nhìn E, chốt và vị trí các cửa khi chúng ở ngoài khung. Không đặt mũi tên hướng người chơi theo tuyến thử.

## 4. Tuyến thử và phục hồi

| Đoạn | Thao tác | Kết quả cần thấy | Nếu lệch |
| --- | --- | --- | --- |
| Băng → B | Canh cửa dưới mở, phóng ngang hơi chúi về phía phải. Hạ ở chân lá tím rồi bám đáy lướt về trái. | Chạm B, thấy vòm bổ sung hơi. | Nếu hụt cửa, bám lại trước cửa hoặc thử phá tấm giòn để sang làn nước dưới băng. |
| B → A | Đi tiếp sang trái tới dòng nước đẩy lên rồi bật gần thẳng đứng. | Thân rời mặt nước, bám đúng gầm bệ A thay vì đáp vào laser trên bệ. | Nếu xoáy cuốn ra giữa, trở lại một vòm để lấy hơi và đổi vị trí xuất phát. |
| A → chân giếng | Phóng chéo xuống phải, bám đáy và luồn qua chân lá trơn. | Vào vùng dưới giếng gió bên phải. | Nếu mắc ở mặt tím, lùi xuống đáy rồi phóng thấp hơn. Tránh cá hoặc rút về B. |
| Giếng → C | Bật theo trục gió giữa hai trống, bám trần rồi chếch xuống vách phải. | C sáng. Nếu đã có A và B, cửa E mở. | Hụt trống có thể bám kính bên phải để thử lại. Nếu đã lấy R, giữ nút hồi 2 giây. |
| C → E | Từ chốt C, phóng chếch nhẹ xuống trái, đi qua vùng đổi cực để bắt mép phải của bệ thấp bên trái. Bật chếch lên vào luồng gió cạnh bệ. | Gió nâng cả 32 hạt tới E trên trần. | Nếu vướng mép dưới, bám lại để dịch góc bật vào khe gió. Nếu rơi xuống, các chốt đã mở vẫn giữ nguyên trong lượt. |

**Đường khác cần thử.** Từ nửa trái, dùng tấm giòn làm lối xuống nước thay cho cửa băng. Kiểm tra khả năng về lại bên trái sau khi lấy C, kể cả khi chưa nhận R. Ghi riêng trường hợp bật ngược từ vách nghiêng và trường hợp chạm trần rồi trượt qua cửa.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động và phục hồi |
| --- | --- |
| Băng, cửa và tấm giòn | Băng kéo ở mặt trên về tốc độ 3,6 m/s. Hai cửa rút theo chu kỳ 2,5 giây có lệch pha. Cửa ngừng khép nếu chạm đuôi. Tấm giòn cần hai va thường đủ lực hoặc một va đủ lực khi có Power. |
| Bể dưới | Luồng đáy sang phải, cột nước hướng lên dưới A, xoáy ngược chiều kim đồng hồ và hai vòm thở. Thử hụt hơi, tránh cá và hồi sức ở vòm. |
| Giếng phải | Luồng nâng giữa trống trái thấp và trống phải cao. Góc va vào trống quyết định văng sang bên nào. Vách nảy nghiêng nằm lệch về trái. |
| Đường trên | Cực giữa có chu kỳ đổi dấu 3,4 giây. Gió ở nửa trái hướng lên và hơi lệch trái. Laser trên bệ gần cửa giới hạn thời gian có thể dừng lại. |

P và O ở hai phía của S. H trên bệ trái, R trên bệ cao bên phải. Trợ lực và sao đều tách khỏi khóa cuối. Từng chốt giữ sáng sau lần tiếp xúc hợp lệ đầu tiên. Lượt mới đặt lại cửa, vách vỡ và chốt. Không có cơ quan chia thân hoặc cổng chuyển.

## 6. Hình ảnh và âm thanh

Cửa mở phải để lộ phần băng bên dưới. Dấu hướng nước chạy lên tới A cần phân biệt với lớp xoáy cạnh bên và luồng khí bên phải. Khi bật từ đáy lên trần, kiểm tra hiệu ứng rời nước, phản hồi trống và camera theo kịp thân. Chốt C cần phát âm xác nhận riêng với tiếng mở E.

## 7. Độ khó và phần thưởng

C29 đòi tính đường thở. Ở C30, thêm bài toán rời từng môi trường với đúng hướng và đúng pha. Khi chơi thử, tách số lần hụt cửa, bị trống đánh lệch, bám nhầm mặt A và trượt khi đã mở khóa. Đặc biệt theo dõi thời gian từ lúc lấy C tới khi ra khỏi hộp.

Lần đầu **1.269 XP**, chơi lại **423 XP**. Ăn đủ ba sao và thắng cùng lượt được thêm **3 Drops**. Sao nằm trên đường nước thấp, giữa giếng gió và trong vùng đổi cực.

## 8. Chơi thử và hồi quy

So sánh [bản ghi thao tác](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với các đoạn ở mục 4. Chạy đủ phòng ở lực cơ bản, thử lại với P và O. Đẩy lệch vào mép cửa, giữ đuôi dưới cửa đang khép, dừng trên laser, để cạn hơi rồi Retry. Thử trở lại từ nền, tải vé có R và chơi từ C29 qua C30 sang [C31](../../PetMagnet/C31/README.md).

## 9. Hiệu năng trên thiết bị

Đo khi camera đi từ bể lên giữa hai trống, khi hiển thị trường đổi dấu cùng cửa trên và khi sát miệng E. Ghi số hạt đã ra, thời gian xử lý va chạm và khung hình chậm. Đối chiếu khi mở bản đồ toàn phòng trên máy thật theo [quy trình chung](../README.md).

## 10. Tích hợp và nghiệm thu

Giữ ô lưu `1/29`. Kiểm tra tải lại khi đã mở một phần hoặc toàn bộ chốt, không làm mất vé hay cấp lặp phần thưởng. C30 khép Storm Lab, C31 thuộc Magnet Lab. Ghi kết quả đường về, số cú, nhịp mô phỏng, thiết bị và vấn đề còn mở trong [biên bản chương](../../../../Verification/PetStorm/README.md).
