# COghe Pet Life · C41 · Turnstile

## 1. Định danh, phạm vi và trạng thái

**Tempo 1 · 23/12/2026 · Codex** · `coghe.pet.c41` · Campaign 41 · `Assets/Playable/COgheSlimeS141.unity` · `Room41.asset`.

Bổ sung sau Flux Lab, giữ nguyên C01–C40 và các vé đã có. [Hình học trong DrawTempo](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Biên bản chương](../../../../Verification/PetTempo/README.md).

## 2. Mục tiêu và nhịp chơi

Học đọc hai nhịp bằng một cú trượt. Điểm thú vị là lúc COghe ép dẹt qua khe thấp, lách dưới đĩa đang đi lên và lấy đà từ đường ray. Từ dưới bụng bệ ở cuối phòng, có thể quay ngược lại cột gió để bay thẳng tới trần.

Vào lần đầu sau C40, cần cấp 3, E6 và tổng 390 điểm tập, đã xong hướng dẫn, đang thức, không kiệt sức, no từ 25 và năng lượng từ 6. Vé thường dùng 6 năng lượng, 4 độ no và tối đa 3 độ sạch. Có thể qua bằng lực cơ bản và bỏ qua trợ lực.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C41 · Turnstile](room.svg)

Phòng 2.340 × 1.720 mm. Từ trái sang có bệ phụ che chốt A, khe sàn cao 61 mm, cửa đứng, đường ray, đĩa trượt dọc và cột gió. B ở sàn bên phải, C ở mặt dưới bệ ngay trên B. Lỗ thoát ở tường phải cao 1.360 mm, trên bệ hồi.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem cả phòng. Kính bám được kể cả trên trần và mặt dưới bệ, trừ lớp trơn màu tím. A, B, C là ký hiệu trên sơ đồ. Người chơi tự chọn thứ tự chạm chốt, không có mũi tên dẫn đường. Nét đứt biểu diễn đường đi của cơ quan. Vị trí trên sơ đồ là tư thế ở giây 0.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Bật ngược về tường trái rồi chúi xuống phải. | A sáng, COghe chạm sàn trước khe. | Bám mép trái rồi phóng lại. |
| Canh cửa và vuốt sát sàn sang phải. | Đuôi lọt qua khe, ray đẩy thân qua vùng laser khi đĩa ở cao. | Từ chân cửa, đợi lần mở sau. Không đứng lâu trên laser. |
| Trượt tiếp tới B, nhảy lên tường phải rồi bật lên trái. | C sáng dưới bụng bệ. | Nếu tới sát góc, thả về sàn trước khi lấy góc mới. |
| Thả chéo nhẹ xuống trái, bật thẳng trong cột gió rồi chúi phải. | COghe vượt mép bệ, chạm trần và chui qua E. | Dùng bệ R phía trên làm điểm trở lại nếu nhảy hụt. |

**Đường khác cần thử.** Chạm C từ mép trái của bệ bằng lực gió, rời bụng bệ để lấy B rồi lên lại. Có thể lên H bên trái trước khi trượt.

**Điểm dễ kẹt.** Khe, chân cửa và vùng giữa đĩa với sàn. Thử thả ngang khi đĩa xuống thấp, kiểm tra không có hạt mắc sau cánh cửa.

## 5. Cơ quan và trạng thái

Cửa mở hết trong 0,88 giây mỗi 2,5 giây. Đĩa đường kính 246 mm đi giữa hai độ cao tâm 268 và 1.096 mm theo cùng chu kỳ. Ray đẩy ngang sang phải. Cột gió rộng 252 mm bù trọng lực. Không cần dừng trên P, H hoặc R.

Chạm đúng mặt làm sáng từng chốt một lần. Thấy đủ ba đèn thì E mở, đón đủ 32 hạt mới tính thắng. Không tách cá thể. Sao và trợ lực không thay chốt. Khi đã nhận R, giữ nút hồi hai giây để quay lại bệ, buông sớm để hủy. Chơi lại đặt lại chốt và vật cản.

## 6. Phản hồi hình ảnh và âm thanh

Đọc hướng đĩa từ vệt chạy dọc, đường viền xanh chanh và phản ứng nảy khi quệt. Quan sát hướng ray, hạt gió đi lên và ba lần sáng chốt trước tiếng thoát.

## 7. Độ khó và phần thưởng

Lần đầu gặp đĩa chuyển động tuyến tính, chỉ cần chọn một thời điểm qua cửa. B và C buộc đổi hướng bật. Lượt đầu nhận **5946 XP**, lượt chơi lại **1982 XP**. Thu đủ ba sao và thoát trong cùng lượt thêm **3 Drops**. Đối chiếu số sao lưu tốt nhất, XP và nút sang C42 trên bảng thắng.

## 8. Chơi thử và hồi quy

**Đã kiểm tra bằng cử chỉ trong bản macOS.** Lộ trình A → B → C → E qua bằng 9 lần phóng ở 30 Hz với lực cơ bản và 60 Hz theo cấu hình thường. Đối chiếu [tuyến tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với [biên bản chương](../../../../Verification/PetTempo/README.md). Đứng yên tại P đã hiện bảng chọn sau 91 khung hình ở 30 Hz, chưa phát video và chưa đổi chốt.

**Cần kiểm tra với người chơi.** Đếm số lần chọn sai hướng và thời gian tìm chốt cuối. Thử tới E khi mới có hai chốt, đổi thứ tự, thả hẫng, gọi điểm hồi, tạm dừng giữa cú phóng, vào lại sau khi vừa sáng chốt và chơi lại sau khi thắng. Đo riêng việc nhìn thấy đường phụ trên màn hình dọc.

## 9. Hiệu năng trên thiết bị

Theo dõi đoạn thân trải dài khi đi qua khe và đoạn chuyển từ ray sang vùng tiếp xúc đĩa. Theo dõi thời gian khung hình, cấp phát, số lần tiếp xúc và độ rõ của vật cản qua kính. Hai nhịp mô phỏng ở mục 8 dùng để kiểm tra điều khiển. Số liệu thiết bị thật ghi riêng ở [biên bản chương](../../../../Verification/PetTempo/README.md).

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/40` và lối đi C40 → C41 → C42. Hồ sơ v19 có 40 phòng. Từ vé đầu tiên ở C41 trở đi, kiểm tra hồ sơ v20 có 50 phòng và giữ nguyên thưởng, tiến độ cũ. Khi tải lại vé mới, kiểm tra các đèn không tự mất. Xác nhận không trừ thêm năng lượng hay nhân đôi thưởng. Giữ bản sao dữ liệu trước khi thử hạ phiên bản.
