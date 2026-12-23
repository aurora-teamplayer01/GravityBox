# COghe Pet Life · C31 · Moon Bounce

## 1. Định danh, phạm vi và trạng thái

**Flux 1 · 23/12/2026 · Codex** · `coghe.pet.c31` · Campaign 31 · `Assets/Playable/COgheSlimeS131.unity` · `Room31.asset`.

Thay bố trí [Magnet · Pole Position](../../PetMagnet/C31/README.md) trong Pet Life, giữ thứ tự và tiến độ đã đạt. [Hình học trong DrawFlux](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Biên bản chương](../../../../Verification/PetFlux/README.md).

## 2. Mục tiêu và nhịp chơi

Khám phá cách lò xo phóng cả khối lỏng lên mặt dưới bệ cao. Người chơi phải đổi góc tới để chọn giữa đi ngang qua đáy phòng và bật thẳng đứng. Cú bật đúng đưa COghe từ sát sàn lên chốt B trong một lần thả.

Vào lần đầu sau C30, cần cấp 3, E5 và tổng 230 điểm tập, đã xong hướng dẫn, đang thức, không kiệt sức, no từ 25 và năng lượng từ 6. Vé thường dùng 6 năng lượng, 4 độ no và tối đa 3 độ sạch. Có thể qua bằng lực cơ bản và bỏ qua trợ lực.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C31 · Moon Bounce](room.svg)

Buồng 2.300 × 1.730 mm. S nằm bên trái trên bệ cao 430 mm. Băng nối ngang đến một lá trơn, khe dưới rộng 51 mm. Lò xo xanh nằm ngay sau băng. A và B ở mặt dưới hai bệ, C trên vách phải. E nằm trên trần tại x = 1.834 mm, gần trục của cột gió.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem cả phòng. Kính bám được kể cả trên trần và mặt dưới bệ, trừ lớp trơn màu tím. A, B, C là ký hiệu trên sơ đồ. Người chơi tự chọn thứ tự chạm chốt, không có mũi tên dẫn đường.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Từ S thả ngang theo băng rồi bật chéo ngược về trái | Trượt dưới lá tím, nảy ra gần laser rồi về dưới bệ xuất phát | Rời vạch đỏ trước khi nó nóng. Nếu bị hất qua vách nảy, phóng thấp về trái |
| Bật lên trái từ sàn | Chạm bụng bệ, A sáng | Nếu vào sát vách, đẩy nhẹ về giữa rồi nhắm lại |
| Từ A tách chéo xuống phải, nhảy một cung ngắn dốc về phía lò xo | Đáp đúng mặt lò xo, bật vọt lên chạm B | Đập cạnh chỉ làm đổi hướng. Trở lại sàn rồi giảm tốc ngang |
| Phóng từ B xuống phải qua tấm nghiêng, bám vách phải dưới bệ R | C sáng, cửa trần mở | Bám hơi thấp thì bật dọc vách |
| Lùi chéo về chân luồng khí, bật thẳng lên | Gió kéo COghe xuyên qua khoảng trống bên trái R tới E | Bị chặn bởi đáy bệ R thì chỉnh sang trái một thân |

**Đường khác cần thử.** Ra khỏi băng với lực nhẹ để tới C trước, sau đó quay về đáy phòng tìm A và B. Có thể dùng khiên H trên bệ cao bên trái để qua vạch laser.

**Điểm dễ kẹt.** Cạnh lò xo gần cuối băng và mép nhọn của tấm nảy nghiêng. Đánh lệch góc xuống sàn rồi thả ngược, kiểm tra cả đuôi rời mép.

## 5. Cơ quan và trạng thái

Băng kéo sang phải với tốc độ mục tiêu 3,5 m/s. Lò xo rộng 565 mm, đẩy theo pháp tuyến hai mặt dài. Mốc cơ sở 5,1 m/s, có cộng một phần tốc độ va vào và chặn trên ở 5,85 m/s. Cùng một cú thả chỉ nhận lực chủ động một lần từ mỗi lò xo. Cột khí đẩy lên trên và lệch trái nhẹ. P ở bệ S, H trên bệ trái, R ở trên bệ phải.

Chạm đúng mặt làm sáng từng chốt một lần. Thấy đủ ba đèn thì E mở, đón đủ 32 hạt mới tính thắng. Không tách cá thể. Sao và trợ lực không thay chốt. Khi đã nhận R, giữ nút hồi hai giây để quay lại bệ, buông sớm để hủy. Chơi lại đặt lại chốt và vật cản.

## 6. Phản hồi hình ảnh và âm thanh

Nhìn thấy vạch gấp khúc xanh trên lò xo, nhịp nén rồi bật và tia sáng khi chạm B. Nghe riêng tiếng băng, tiếng nảy và tín hiệu nhận chốt. Đảm bảo khung hình dọc theo kịp lúc vọt lên dưới B.

## 7. Độ khó và phần thưởng

Lỗi dễ gặp là phóng mạnh sang ngang và trượt qua lò xo. Đo số lần người chơi tự đổi sang góc dốc hơn. Lượt đầu nhận **1461 XP**, lượt chơi lại **487 XP**. Thu đủ ba sao và thoát trong cùng lượt thêm **3 Drops**. Đối chiếu số sao lưu tốt nhất, XP và nút sang C32 trên bảng thắng.

## 8. Chơi thử và hồi quy

**Đã kiểm tra bằng cử chỉ trong bản macOS.** Qua A → B → C, chín cú thả ở cả 30 Hz không trợ lực và 60 Hz thường, có thử lại từ đầu. Đối chiếu [tuyến tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với [biên bản chương](../../../../Verification/PetFlux/README.md). Đứng yên tại P đã hiện bảng chọn sau 91 khung hình ở 30 Hz, chưa phát video và chưa đổi chốt.

**Cần kiểm tra với người chơi.** Đếm số lần chọn sai hướng và thời gian tìm chốt cuối. Thử tới E khi mới có hai chốt, đổi thứ tự, thả hẫng, gọi điểm hồi, tạm dừng giữa cú phóng, vào lại sau khi vừa sáng chốt và chơi lại sau khi thắng. Đo riêng việc nhìn thấy đường phụ trên màn hình dọc.

## 9. Hiệu năng trên thiết bị

Đo lúc thân ra khỏi khe, ép lên mặt đàn hồi và chạm đáy bệ B. Kiểm tra VFX lò xo khi nhiều hạt chạm cùng một nhịp. Theo dõi thời gian khung hình, cấp phát, số lần tiếp xúc và độ rõ của vật cản qua kính. Hai nhịp mô phỏng ở mục 8 dùng để kiểm tra điều khiển. Số liệu thiết bị thật ghi riêng ở [biên bản chương](../../../../Verification/PetFlux/README.md).

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/30` và lối đi C30 → C31 → C32. Khi đọc vé chưa xong từ bố trí cũ, giữ vé đã trả và đặt lại trạng thái riêng của phòng một lần. Khi tải lại vé mới, kiểm tra các đèn không tự mất. Xác nhận không trừ thêm năng lượng hay nhân đôi thưởng. Giữ bản sao dữ liệu trước khi thử hạ phiên bản.
