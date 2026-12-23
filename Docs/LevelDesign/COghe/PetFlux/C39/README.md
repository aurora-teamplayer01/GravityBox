# C39 · Deep Freeze · Hãm đà trong xoáy

## 1. Định danh, phạm vi và trạng thái

Flux Lab · Codex · 23/12/2026 · `coghe.pet.c39` · Campaign 39 · `Assets/Playable/COgheSlimeS139.unity` · `Room39.asset`.

Giữ [hồ sơ Magnet Lab](../../PetMagnet/C39/README.md) để so sánh. [FluxPlan](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) dựng bố cục theo [luật chung](../README.md). Đã dựng và quay lối chơi trên Mac. Kiểm tra thiết bị, hồi quy và các giới hạn ở [biên bản chương](../../../../Verification/PetFlux/README.md).

## 2. Mục tiêu trải nghiệm

Sau giếng gió C38, người chơi dùng lực đẩy trong nước theo cả hai chiều. Phóng sát đáy để chạm A, sau đó đón rìa xoáy đưa thân lên B. Hai chốt nằm gần nhau trên bản đồ nhưng ở hai mặt đối nhau. Hai ray dẫn về trái ở hai độ cao. Chọn đường về trước khi rời nước.

Sau C38, cấp 3 trở lên, E6 và tổng tập từ 390. Cần xong hướng dẫn, thức, không kiệt sức, độ no từ 25 và năng lượng từ 6. Campaign Lab cho phép thử riêng. Trong màn không cần tăng lực hay xem video. Không có hướng dẫn thứ tự.

## 3. Hình học và thao tác

![C39, bể dưới và hai ray về bên trái](room.svg)

Buồng 2.930 × 2.100 mm. Bắt đầu ở (2663,742), mặt nước cao 584, lỗ thoát ở vách trái (0,1570). Vách tím để khe 73 mm sát đáy. Chốt A ở (1680,0), B quay xuống ở (1550,885), C quay trái ở (2930,1646). B rộng 202 mm để chạm được khi thân kéo dài theo xoáy. Kéo ngược hướng muốn phóng rồi thả. Giữ bản đồ để định hướng. Camera theo COghe khi bay, dừng lúc ngắm.

## 4. Một đường giải đã quay

| Đoạn | Cú bật và kết quả | Khi hụt |
| --- | --- | --- |
| S → C | Nhích sang phải để màng đẩy lên trần, bật chếch xuống tường phải cho C sáng. | Dùng vách để chỉnh độ cao hoặc thử lại từ màng. |
| C → A | Phóng ngang sang trái vào ray trên. Từ mép giữa, lao chéo xuống nước rồi đi trái sát sàn. | Không cố ngược dòng ở mép phải. Nếu cần, lấy hơi trước khi xuống. |
| A → B | Bật lên gần thẳng đứng từ rìa trái xoáy. B sáng ở gầm bệ. | Tụt về sát A rồi đổi điểm bật. Tránh bề mặt laser bên trên. |
| B → E | Trở xuống sàn. Đợi cửa mở, nghiêng nhẹ lên trái qua ray ngầm và bám tường trái. Bật dọc kính lên cửa. | Vòm dưới bệ R cho lấy hơi. Trượt quá lỗ thì chỉnh ngược từ phía trên. |

[Video trong Unity](../../../../Verification/PetFlux/c39.mp4). Có thể thử lấy A đầu tiên bằng khe dưới rồi quay về C trên vách phải. Đây là biến thể cần thử thêm, không phải thứ tự bắt buộc.

## 5. Cơ quan và trạng thái

- Màng ở bệ phải, ray cao hướng 169°, đệm nghiêng và bánh xoay trái tạo các lối thoát khỏi vùng cao. Gel bên trái giảm vận tốc trước vùng cửa.
- Dòng đáy hướng trái và xoáy tại (1837,505) làm đổi lực trên từng hạt. Cửa chu kỳ 2,5 giây tách hai bể. Ray sau cửa đẩy trái. Tránh cá ở hai bên cửa và ký sinh trên vách phải.
- O trên bệ đầu, P trên bệ giữa, H ở đáy trái, R trên bệ trái. A và vùng ở x=559 cung cấp hơi. Chốt giữ sáng trong lượt. Hụt một chốt không làm tắt hai chốt khác.

## 6. Hình ảnh và âm thanh

Phân biệt mũi tên của ray, bọt thở và vòng xoáy khi camera đi từ trên xuống nước. Quan sát tín hiệu chốt B ở mặt dưới dù COghe che giữa bệ. Rà tiếng nảy và mở khóa khi dùng máy thật.

## 7. Độ khó và thưởng

So với C38, cần chọn đúng phía xoáy và pha cửa khi còn oxy. Theo dõi số lần chạm nóc thay vì B, số lần phải chờ và số lần ngạt sau khi sáng ba chốt. Thắng đầu 4.494 XP, chơi lại 1.498 XP. Đủ ba sao thêm 3 Drops. Thắng mở C40 theo điều kiện chương.

## 8. Thử và hồi quy

Dùng [bản ghi](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) ở hai nhịp. So lực cơ bản với khi có O. Thử đứng dưới cửa đang khép, rời app trong nước, rơi xuống sau khi đủ chốt, bị cá đuổi và hết hơi. Đối chiếu kết quả có bằng chứng ở biên bản.

## 9. Hiệu năng trên thiết bị

Điểm cần đo là lúc thân ra khỏi xoáy, qua mép nước rồi đổi hướng vào bệ. Ghi thời gian khung hình, cấp phát và khả năng đọc hướng sau khi camera tăng tốc. Chưa có kết quả FPS iPhone riêng cho phòng.

## 10. Tích hợp và nghiệm thu

Giữ ô lưu 1/38 và thành tích C39. Đối chiếu tải lại vé, thứ tự chốt, thắng lần đầu và chơi lại. Phòng kế tiếp là [Supernova](../C40/README.md). [Bằng chứng](../../../../Verification/PetFlux/README.md).
