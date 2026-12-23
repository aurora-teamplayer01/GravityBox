# COghe Pet Life · C32 · Spin Cycle

## 1. Định danh, phạm vi và trạng thái

**Flux 2 · 23/12/2026 · Codex** · `coghe.pet.c32` · Campaign 32 · `Assets/Playable/COgheSlimeS132.unity` · `Room32.asset`.

Thay bố trí [Magnet · Push Off](../../PetMagnet/C32/README.md) trong Pet Life, giữ thứ tự và tiến độ đã đạt. [Hình học trong DrawFlux](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Biên bản chương](../../../../Verification/PetFlux/README.md).

## 2. Mục tiêu và nhịp chơi

Đọc chiều quay để đổi hướng quanh trục gió. Chốt giữa nằm trên đầu, nhưng hai bánh quay ngược nhau có thể ném COghe sang hai phía rất khác nhau. Người chơi thử lại ngay từ nơi bám được, không phải bắt đầu lại vòng quay.

Vào lần đầu sau C31, cần cấp 3, E5 và tổng 230 điểm tập, đã xong hướng dẫn, đang thức, không kiệt sức, no từ 25 và năng lượng từ 6. Vé thường dùng 6 năng lượng, 4 độ no và tối đa 3 độ sạch. Có thể qua bằng lực cơ bản và bỏ qua trợ lực.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C32 · Spin Cycle](room.svg)

Buồng 2.290 × 1.840 mm. S ở sàn phải, A dưới bệ phải, B dưới bệ đỉnh cột gió, C thấp trên vách trái. Bánh cam dưới quay ngược chiều kim đồng hồ, bánh trên quay thuận chiều kim đồng hồ. Lò xo nghiêng nằm dưới bệ trái. E cũng ở vách trái, cao 1.461 mm, phía trên bệ.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem cả phòng. Kính bám được kể cả trên trần và mặt dưới bệ, trừ lớp trơn màu tím. A, B, C là ký hiệu trên sơ đồ. Người chơi tự chọn thứ tự chạm chốt, không có mũi tên dẫn đường.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Từ S bật về trái dưới bánh thấp, sau đó gần thẳng đứng hơi lệch phải | Gió nâng từ sàn tới B, chạm bụng bệ cao nhất | Nếu lướt qua mép trái B, dùng trần để chỉnh lại góc vào cột gió |
| Tách chéo xuống phải qua khe, bật ngang lên vách phải rồi chếch trái | Bám được A dưới bệ đặt khiên | Nếu bị bánh dưới đổi hướng, bám sàn bên phải trước khi thử lại |
| Từ A hạ thấp về trái, phóng dưới bánh, chỉnh góc qua lò xo | Chạm C trên vách trái, đà bật có thể đưa COghe đến đáy bệ R | Nếu dính ký sinh trùng thì chủ động qua dấu cộng giữa luồng gió |
| Thoát khỏi bệ trái về phía gió, nhắm sát mép trái B | Vọt qua bệ và chạm trần | Bị cản bởi B thì lùi sang trái rồi vào mép cột khí |
| Từ trần phóng về vách trái, chỉnh độ cao bằng cú bật dọc | Lực và độ cao đủ để chui qua E | Nếu bị bánh trên hất lại thì bám bệ R và thử góc dốc hơn |

**Đường khác cần thử.** Qua bánh dưới để lấy C trước, dùng luồng khí mở B rồi vòng lại A. Thử thả hai cú cùng lực vào hai phía vành để so sánh hướng đi.

**Điểm dễ kẹt.** Giữa lò xo và đáy bệ R, thử rời vách trái ngay sau khi bật. Kiểm tra không bị giữ vô hạn giữa lò xo và bụng bệ.

## 5. Cơ quan và trạng thái

Vành thấp đường kính 266 mm, tốc độ tiếp tuyến mục tiêu +3,8 m/s. Vành cao đường kính 245 mm, mục tiêu −3,9 m/s. Va chạm truyền một phần chênh lệch vận tốc dọc tiếp tuyến, có giới hạn. Mỗi vành chỉ cấp lực chủ động một lần cho một cú phóng. Luồng khí nâng ở giữa, vách trơn phía phải. P gần S, H trên bệ A, R trên bệ trái. Laser ở sàn, lệch trái cột gió.

Chạm đúng mặt làm sáng từng chốt một lần. Thấy đủ ba đèn thì E mở, đón đủ 32 hạt mới tính thắng. Không tách cá thể. Sao và trợ lực không thay chốt. Khi đã nhận R, giữ nút hồi hai giây để quay lại bệ, buông sớm để hủy. Chơi lại đặt lại chốt và vật cản.

## 6. Phản hồi hình ảnh và âm thanh

Đối chiếu mũi tên quay trên hai vành với hướng văng khi sượt mép. Kiểm tra âm bật ở mép và sóng sáng không lặp liên tục khi nhiều hạt cùng va. Bệ cao phải để lộ đèn B ở mặt dưới khi camera đuổi theo cú vọt lên.

## 7. Độ khó và phần thưởng

Người chơi phân biệt góc đi xuyên giữa hai bánh với góc sượt vành, sau đó chọn đúng phía bệ B để lên trần. Ghi riêng những lần chạm nhầm đỉnh bệ R khi cố tới C. Lượt đầu nhận **1683 XP**, lượt chơi lại **561 XP**. Thu đủ ba sao và thoát trong cùng lượt thêm **3 Drops**. Đối chiếu số sao lưu tốt nhất, XP và nút sang C33 trên bảng thắng.

## 8. Chơi thử và hồi quy

**Đã kiểm tra bằng cử chỉ trong bản macOS.** Qua B → A → C trong 12 cú thả ở cả 30 Hz không trợ lực và 60 Hz thường, có thử lại từ đầu. Đối chiếu [tuyến tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với [biên bản chương](../../../../Verification/PetFlux/README.md). Đứng yên tại P đã hiện bảng chọn sau 91 khung hình ở 30 Hz, chưa phát video và chưa đổi chốt.

**Cần kiểm tra với người chơi.** Đếm số lần chọn sai hướng và thời gian tìm chốt cuối. Thử tới E khi mới có hai chốt, đổi thứ tự, thả hẫng, gọi điểm hồi, tạm dừng giữa cú phóng, vào lại sau khi vừa sáng chốt và chơi lại sau khi thắng. Đo riêng việc nhìn thấy đường phụ trên màn hình dọc.

## 9. Hiệu năng trên thiết bị

Đo lúc tiếp xúc vành rồi đổi lực trong luồng gió. Tách chi phí âm, vệt trên vành và tiếp xúc vật lý khi chuyển giữa hai bánh. Theo dõi thời gian khung hình, cấp phát, số lần tiếp xúc và độ rõ của vật cản qua kính. Hai nhịp mô phỏng ở mục 8 dùng để kiểm tra điều khiển. Số liệu thiết bị thật ghi riêng ở [biên bản chương](../../../../Verification/PetFlux/README.md).

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/31` và lối đi C31 → C32 → C33. Khi đọc vé chưa xong từ bố trí cũ, giữ vé đã trả và đặt lại trạng thái riêng của phòng một lần. Khi tải lại vé mới, kiểm tra các đèn không tự mất. Xác nhận không trừ thêm năng lượng hay nhân đôi thưởng. Giữ bản sao dữ liệu trước khi thử hạ phiên bản.
