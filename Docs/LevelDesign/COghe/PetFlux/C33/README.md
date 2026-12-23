# COghe Pet Life · C33 · Sky Rail

## 1. Định danh, phạm vi và trạng thái

**Flux 3 · 23/12/2026 · Codex** · `coghe.pet.c33` · Campaign 33 · `Assets/Playable/COgheSlimeS133.unity` · `Room33.asset`.

Thay bố trí [Magnet · Crosswind](../../PetMagnet/C33/README.md) trong Pet Life, giữ thứ tự và tiến độ đã đạt. [Hình học trong DrawFlux](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Biên bản chương](../../../../Verification/PetFlux/README.md).

## 2. Mục tiêu và nhịp chơi

Biến cả phòng thành một vòng đua hai tầng. Đường dưới ép COghe dẹt qua hai khe trước khi phá tường, đường trên dùng lực gió đưa cả thân qua vách ngăn rồi bắn ngược tới chốt bên kia phòng. Người chơi có thể tái sử dụng đường dưới sau khi phá tường.

Vào lần đầu sau C32, cần cấp 3, E5 và tổng 230 điểm tập, đã xong hướng dẫn, đang thức, không kiệt sức, no từ 25 và năng lượng từ 6. Vé thường dùng 6 năng lượng, 4 độ no và tối đa 3 độ sạch. Có thể qua bằng lực cơ bản và bỏ qua trợ lực.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C33 · Sky Rail](room.svg)

Buồng 2.630 × 1.740 mm. S dưới bệ trái. Hai lá tím chừa khe khoảng 59 và 52 mm. Ray thấp dài 893 mm đẩy sang phải, ray cao dài 900 mm đẩy sang trái. A nằm ở vách trái cao 1.011 mm, B dưới nửa trái bệ giữa cạnh kính nứt, C dưới bệ phải. E cao 1.482 mm trên vách phải.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem cả phòng. Kính bám được kể cả trên trần và mặt dưới bệ, trừ lớp trơn màu tím. A, B, C là ký hiệu trên sơ đồ. Người chơi tự chọn thứ tự chạm chốt, không có mũi tên dẫn đường.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Lướt sát sàn từ S, sau đó đổi góc phóng về gần thẳng đứng | Ray thấp gom thân qua hai khe. Tường nứt khi va đủ mạnh, B sáng khi chạm đáy bệ | Hạ góc nếu bị kẹt ở chân lá. Đã vỡ tường trước khi lấy B thì quay lại dưới mép bệ bên trái |
| Từ B đẩy ngang xuyên tấm nứt rồi nhảy ngắn lên lò xo | Bật từ mặt lò xo lên chốt C | Nếu chạm cạnh lò xo, phóng dốc hơn. Dùng H hoặc tìm thuốc khi ký sinh trùng khiến cú nhảy ngắn |
| Bật ngang sang phải, rồi bật chéo lên trái qua cột gió | Đón ray cao, lướt xuyên qua buồng và bám vách trái | Nếu rơi lên bệ R thì nhắm lại vào vùng mũi tên xanh trên cao |
| Tách nhẹ xuống dọc tường | Chạm A, hạ xuống bệ H. E mở | Nếu vượt A, bật sát tường lên lại |
| Lướt xuống qua khe và tái sử dụng ray thấp, bật lò xo lần nữa | Đi qua chỗ tường đã vỡ, về phía C rồi bám vách phải | Trượt lò xo thì thoát khỏi cạnh ngắn rồi thử lại cú góc dốc |
| Bật lên dọc vách phải | Cả thân thoát ra ở E | Thiếu độ cao thì nhảy tiếp từ chính vách hoặc đón gió |

**Đường khác cần thử.** Thử vượt vách giữa từ trên thay vì phá tường từ đầu. So sánh với cách dùng P ở bệ đầu để xuyên tấm kính ngay lần va đủ lực.

**Điểm dễ kẹt.** Để phần đuôi còn dưới lá thứ hai khi đầu chạm kính nứt, rồi thử rời ray theo phương thẳng đứng. Kiểm tra đuôi không bám vào cạnh tấm đã vỡ.

## 5. Cơ quan và trạng thái

Ray thấp có tốc độ dọc mục tiêu 4,95 m/s, ray cao 4,7 m/s ngược chiều. Mỗi hạt trong vùng chịu gia tốc dọc và lực kéo về giữa, ra ngoài thì chịu quán tính và trọng lực. Kính giòn vỡ ở va chạm đủ lực thứ hai, hoặc ngay cú đủ lực khi có Power. R ở bệ trên C, H bên trái, laser trên bệ giữa lệch trái. Viên thuốc nằm trong luồng gió phải.

Chạm đúng mặt làm sáng từng chốt một lần. Thấy đủ ba đèn thì E mở, đón đủ 32 hạt mới tính thắng. Không tách cá thể. Sao và trợ lực không thay chốt. Khi đã nhận R, giữ nút hồi hai giây để quay lại bệ, buông sớm để hủy. Chơi lại đặt lại chốt và vật cản.

## 6. Phản hồi hình ảnh và âm thanh

Nhìn rõ mũi tên hai chiều đối diện. So sánh tiếng va tạo nứt với tiếng vỡ. Kiểm tra mảnh văng không che B, đường viền lò xo vẫn thấy sau khi qua vách và vệt ray trên không che A khi camera đuổi kịp.

## 7. Độ khó và phần thưởng

Thử thách là chuyển từ lướt ngang sang nhảy dốc trong khoảng ngắn, sau đó chọn độ cao vào ray trên. Ghi riêng lần hụt vì nhảy ngắn khi bị ký sinh trùng. Lượt đầu nhận **1938 XP**, lượt chơi lại **646 XP**. Thu đủ ba sao và thoát trong cùng lượt thêm **3 Drops**. Đối chiếu số sao lưu tốt nhất, XP và nút sang C34 trên bảng thắng.

## 8. Chơi thử và hồi quy

**Đã kiểm tra bằng cử chỉ trong bản macOS.** Qua B → C → A ở 30 Hz không trợ lực và 60 Hz thường, có thử lại từ đầu. Tuyến qua hai lần trên ray thấp cần khoảng 13–15 cú thả. Cú sượt tường ở B có thể phá kính sớm và làm thay đổi điểm đáp. Đối chiếu [tuyến tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với [biên bản chương](../../../../Verification/PetFlux/README.md). Đứng yên tại P đã hiện bảng chọn sau 91 khung hình ở 30 Hz, chưa phát video và chưa đổi chốt.

**Cần kiểm tra với người chơi.** Đếm số lần chọn sai hướng và thời gian tìm chốt cuối. Thử tới E khi mới có hai chốt, đổi thứ tự, thả hẫng, gọi điểm hồi, tạm dừng giữa cú phóng, vào lại sau khi vừa sáng chốt và chơi lại sau khi thắng. Đo riêng việc nhìn thấy đường phụ trên màn hình dọc.

## 9. Hiệu năng trên thiết bị

Đo lúc nhiều hạt qua hai khe, vỡ kính và chuyển vào ray ngược chiều. Kiểm tra mảnh vỡ, vệt ray và chuyển động camera trong cùng khung hình. Theo dõi thời gian khung hình, cấp phát, số lần tiếp xúc và độ rõ của vật cản qua kính. Hai nhịp mô phỏng ở mục 8 dùng để kiểm tra điều khiển. Số liệu thiết bị thật ghi riêng ở [biên bản chương](../../../../Verification/PetFlux/README.md).

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/32` và lối đi C32 → C33 → C34. Khi đọc vé chưa xong từ bố trí cũ, giữ vé đã trả và đặt lại trạng thái riêng của phòng một lần. Khi tải lại vé mới, kiểm tra các đèn không tự mất. Xác nhận không trừ thêm năng lượng hay nhân đôi thưởng. Giữ bản sao dữ liệu trước khi thử hạ phiên bản.
