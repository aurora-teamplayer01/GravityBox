# C29 · Maelstrom · Hai xoáy ngược chiều

## 1. Định danh, phạm vi và trạng thái

**Storm Lab · 23/12/2026 · Codex** · `coghe.pet.c29` · Campaign 29 · `Assets/Playable/COgheSlimeS129.unity` · `Room29.asset`.

[Thiết kế cũ · Dry Dock](../../PetFoundry/C29/README.md) · [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc chung và chú giải](../README.md).

| Mốc | Bằng chứng |
| --- | --- |
| Bố trí | Sơ đồ mục 3, nhánh `case 29` của `DrawStorm` |
| Chơi được | Unity Player trên Mac ghi nhận đủ ba chốt và 32 hạt qua lỗ sau 11 cú, ở hai nhịp mô phỏng 30 và 60 Hz |
| Nghiệm thu | Đối chiếu [biên bản theo bản dựng](../../../../Verification/PetStorm/README.md). Cần đánh giá riêng cảm giác điều khiển và hiệu năng trên điện thoại. |

## 2. Mục tiêu và vị trí

Sau giếng nảy ở C28, người chơi cần tính cả chiều dòng nước lẫn đường thở. Cú đáng khám phá nhất bắt đầu ở gầm bệ giữa. Nếu lướt sát mặt dưới, COghe có thể làm sáng C rồi lao thẳng qua B ở tường trái trong một lần thả. Đường quay về chạy dưới cả hai xoáy, ngược chiều dòng đáy.

Ba chốt có thể kích hoạt theo mọi thứ tự. Phòng không đánh dấu bệ phải đến tiếp theo. Cần E5 và tổng 230 điểm luyện tập để vào phòng mới.

## 3. Bản vẽ và điều khiển

![C29 nhìn chính diện, hai dòng xoáy và hai túi khí sát đáy](room.svg)

Hộp rộng 2.700 mm, cao 1.890 mm. Mặt nước cao 620 mm. S và E cùng bên phải, cách nhau theo chiều cao 877 mm. Bệ giữa có C ở dưới và laser ở trên. Lá trơn tại x = 1.250 mm chừa khe cao 77,5 mm sát đáy. Hai vòm có bọt chỉ vị trí lấy hơi dưới nước, một ở x = 645 mm và một ngay trên chốt A ở x = 1.816 mm.

Kéo ngược hướng phóng rồi thả. Camera theo thân và giữ khung lúc ngắm, không xoay hộp. Giữ bản đồ để nhìn hai bên vách trơn rồi thả để chơi tiếp. Cạnh kính và trần trống đều bám được.

## 4. Tuyến mẫu và cách phục hồi

| Cú | Thao tác | Dấu hiệu đúng | Khi lỡ |
| --- | --- | --- | --- |
| 1–2 | Từ S bật lên trái, bắt mép phải phía dưới bệ giữa. Phóng gần ngang sang trái, hơi chúi xuống. | Lướt qua C rồi chạm B dưới mặt nước. Hai ký hiệu sáng. | Nếu đã tới B mà thiếu C, giữ B và quay lại nhắm gầm bệ từ phía trái. |
| 3–4 | Rời B chéo xuống phải, lấy hơi dưới vòm trái, ghì sát đáy đến chân lá tím. | Hơi hồi khi ở dưới vòm, thân dẹt trước khe. | Nếu bị xoáy cuốn lên, tận dụng lúc ra khỏi nước để lấy hơi rồi đổi góc lặn. |
| 5 | Phóng ngang phải, xuyên khe ngược dòng. | Chạm A, lấy hơi ngay tại chốt. Đủ ba chốt thì E mở. | Nếu thiếu đà, lấy lại chỗ bám ở đáy. Tránh dừng sát cá. |
| 6–8 | Canh cửa ngầm, bật trở lại khoang phải rồi vòng lên bệ S. | Thoát khỏi nước, còn đủ chốt khi quay về điểm xuất phát. | Nếu cửa khép, chờ ở vòm A. Trượt mất bệ có thể bám vách phải. |
| 9–11 | Bật ngắn lên vách phải, leo qua cạnh ngoài bệ R rồi chếch lên phải. | Toàn thân đi qua E trên vách. | Có thể chỉnh góc từ kính hoặc bệ R mà không cần mở chốt lại. |

**Đường khác cần thử.** Lấy A trước qua cửa nước rồi xuôi dòng sang trái. Rời nước nhờ quạt trái và tìm cách qua tầng cao khi cực đang đẩy về bên phải. So sánh tỷ lệ hụt hơi với đường mẫu. Tránh ép người chơi phải đánh trúng hai chốt bằng một cú mới qua được.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động và hồi phục |
| --- | --- |
| Xoáy đôi | Xoáy trái quay thuận chiều kim đồng hồ, xoáy phải ngược chiều. Cùng một cú thả ở hai bên tạo hai đường cong khác nhau. Hướng mới phụ thuộc nơi cơ thể cắt qua vòng. |
| Dòng đáy và cửa | Dòng ngang đẩy sang trái. Cửa gần bệ S có chu kỳ 2,5 giây và chờ phần đuôi khi đang khép. Khe qua lá trơn vẫn thông khi cửa đóng. |
| Bể và túi khí | Nghỉ dưới vòm để thở. Hai vòm không phải điểm hồi. Hụt hơi hoặc bị cá cắn dẫn tới tình huống thất bại nếu không được bảo vệ. Thử lại bằng Retry. |
| Tầng cao | Cột gió, trường đổi dấu chu kỳ 3,4 giây và vách nảy nghiêng cho thêm cách đổi bên. Trống trái có thể đánh bật COghe khi ngoi lên gần B. |

O và H ở hai đầu bệ xuất phát. P ở bệ trái cao, R trên bệ phải cao. Thuốc ở bên phải bệ giữa. Không bắt buộc lấy trợ lực hay sao. Chạm lại chốt không tắt, chỉ thắng khi cả 32 hạt qua lỗ cuối. Không có cơ quan chia thân hay chuyển phòng phụ.

## 6. Hình ảnh và âm thanh

Hai vòng xoáy phải đọc được chiều từ đường nước đang chạy. Vòm lấy hơi bám sàn, bọt nổi bên trong vòm. Kiểm tra dấu chốt A vẫn rõ qua lớp nước, âm xác nhận C rồi B nghe tách được khi hai chốt bật trong cùng cú. Thử khi có khiên và khi bật giảm chuyển động.

## 7. Độ khó và phần thưởng

Điểm khó so với C28 là khả năng đổi kế hoạch trong lúc lặn. Theo dõi số người tìm được vòm trái trước khi thiếu hơi, hiểu hướng dòng qua lá tím và chủ động chọn đường cao khi lỡ cửa.

Lần đầu **1.101 XP**, chơi lại **367 XP**. Đủ ba sao và thắng cùng lượt được thêm **3 Drops**. Sao ở khe đáy khuyến khích lấy đường thấp. Hai sao còn lại khuyến khích quay lại tầng cao.

## 8. Chơi thử và hồi quy

Đối chiếu [tuyến 11 cú](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs). Thử lần lượt hụt C, bám sát đáy dưới vòm, bị cá đuổi qua khe, chạm E sớm và rơi sau khi mở đủ khóa. Thử nín thở với và không có O. Kiểm tra Pause, chạy nền, tải lại khi vừa chạm A và chuyển C28 → C29 → C30.

## 9. Hiệu năng trên thiết bị

Đo đoạn có hai xoáy, cá, hiệu ứng vòm, bọt do cơ thể và cửa động trong cùng khung. Tách riêng lúc camera theo cú bật từ nước qua mép S. Đối chiếu khung hình chậm với thời gian xử lý lực và bộ nhớ cấp phát theo [quy trình chung](../README.md).

## 10. Tích hợp và nghiệm thu

Giữ ô lưu `1/28`. Vòm khí không thay R. Thử tải lại vé của bố trí cũ và vé mới đã kích hoạt R, kiểm tra số chốt, mốc hồi, năng lượng và thưởng. Ghi bản dựng, thiết bị và lỗi còn lại trong [biên bản](../../../../Verification/PetStorm/README.md).
