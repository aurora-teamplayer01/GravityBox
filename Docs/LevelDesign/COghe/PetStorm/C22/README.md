# COghe Pet Life · C22 · Pinwheel

## 1. Định danh, phạm vi và trạng thái

**Storm 1 · 23/12/2026 · Codex** · `coghe.pet.c22` · Campaign 22 · `Assets/Playable/COgheSlimeS122.unity` · `Room22.asset`.

Giữ mã phòng và tiến độ của [thiết kế trước · Doorstop](../../PetFoundry/C22/README.md). Phần dưới mô tả cách chơi mới. [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md).

| Mốc | Đối chiếu |
| --- | --- |
| Bố trí, cơ quan | Nhánh `case 22` của `DrawStorm`. Sơ đồ chính diện ở mục 3. |
| Điều khiển, kiểm thử, nghiệm thu | [Biên bản chương](../../../../Verification/PetStorm/README.md). Tuyến thử dưới đây dành cho kiểm tra thiết kế. |

## 2. Mục tiêu và nhịp chơi

Đổi bài toán hướng ngang thành phản xạ quanh ba trống tròn trong cột gió. Một cú chéo đúng góc có thể nảy liên tiếp và đưa COghe lên tận gầm bệ cao. Người chơi có thể chủ động tránh quỹ đạo này bằng cách bám tường ngoài.

Cần E4 và tổng 120 điểm tập luyện khi mở phòng mới. Mỗi vé dùng 6 năng lượng và 4 độ no. Có thể qua mà bỏ qua sao và trợ lực. Cửa E chờ đủ ba chốt, bất kể thứ tự.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C22 · Pinwheel](room.svg)

Buồng 1.880 × 1.690 mm. S ở đáy phải, E trên trần lệch trái. Ba vòng xanh lá là trống nảy, đường xanh lá nghiêng là vách đàn hồi, vùng xanh lam là gió đi lên. A dưới bệ phải cao, B trên vách trái và C trên bệ trái thấp. Dấu × là ký sinh trùng, dấu + nhỏ màu xanh là thuốc.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem toàn phòng, buông để quay lại. A, B, C là ký hiệu đối chiếu của bản vẽ, trong game không có mũi tên bắt đi theo tuyến. Kính trần, tường và bệ bám được trừ vùng phủ trơn. Vạch ngắn màu đỏ là laser, sao vàng là mục tiêu phụ.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Từ S leo vách phải qua bệ H | Bám được trên tường phía ngoài giếng gió | Lỡ trượt xuống thì dùng mặt trên bệ H làm điểm lấy đà |
| Từ vách phải bật chéo lên trái | Bắt mặt dưới bệ cao và mở A | Bám mép bệ rồi bật ngắn về phía tâm chốt |
| Lướt sang trái qua phần trên của giếng, bám tường rồi hạ xuống bệ thấp | B trên kính, C ngay dưới B. Có thể đảo thứ tự | Nếu chạm trống, quan sát hướng bật ra trước khi chọn lại vách |
| Từ C lên bệ R, phóng lên phải về E | Nhờ gió giữa phòng để chạm trần | Bám trần và chỉnh nhẹ ngang qua miệng lỗ |

**Cách tiếp cận khác.** Từ S, phóng chéo lên trái qua trống. Nhắm gầm bệ R rồi hạ xuống C, bám B, vượt giếng sang bệ phải để đánh A cuối. Thử so tuyến vòng vách với tuyến tắt C → B → A.

**Điểm dễ kẹt.** Góc hẹp giữa trống trái và vách nghiêng, rìa tiếp xúc giữa trống phải cao và luồng gió. Một lần tì dài không được tính thành nhiều va nảy.

## 5. Cơ quan và trạng thái

Trống bật theo pháp tuyến hướng ra từ tâm. Thành phần tốc độ vuông góc trở ra bằng 112% tốc độ tới, tối đa 5,5 m/s. Vách nghiêng trả 97%. Cột gió nâng trong lúc cơ thể băng qua. P nằm sát S, H trên bệ phải, R trên bệ trái cao. Laser nằm dưới giếng.

Chỉ tiếp xúc đúng mặt chốt mới làm sáng ký hiệu tương ứng. Chạm lại giữ nguyên. Cần đưa đủ 32 hạt qua E để kết thúc. Trợ lực, điểm hồi và sao không thay chốt. Khi đã nhận R, giữ nút hồi 2 giây để trở về bệ đó. Lượt mới đặt lại chốt và cơ quan.

## 6. Phản hồi hình ảnh và âm thanh

Vòng xung xuất phát tại nơi va trống. Kiểm tra nhịp âm riêng cho chuỗi nảy và dấu bật chốt khi vừa chạm trống vừa rời luồng gió.

## 7. Độ khó và phần thưởng

So với C21, thêm biến số là điểm chạm trên mặt cong. Đo khả năng phân biệt cú bật ngược, cú sượt cạnh và cú có thể cắt ngang giếng mà không bị đánh bật.

Lần đầu nhận **405 XP**, chơi lại nhận **135 XP**. Ăn đủ ba sao và về đích trong cùng lượt được **3 Drops**. Kiểm lại màn thưởng khi chơi lại bằng vé đã mở.

## 8. Chơi thử và hồi quy

Đối chiếu [tuyến chạy tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với mục 4. Chạy ở 30 và 60 Hz với lực thường, tắt trợ lực, thử chạm E trước khi đủ chốt, thay đổi thứ tự chốt, rơi khỏi bệ và thử lại. Tạm dừng giữa cú phóng, mở lại sau khi vừa sáng chốt, thử nút hồi và xác nhận không nhân đôi thưởng. Kiểm tra chuyển C21 → C22 → C23 và vào lại phòng đã vượt.

## 9. Hiệu năng trên thiết bị

Đo đoạn va nhiều trống trong một cú phóng, nhất là khi chồng hiệu ứng nảy, gió, bộ đếm chốt và camera đang đổi hướng. Đo thời gian khung hình và bộ nhớ cấp phát trên điện thoại. Mốc 30 và 60 Hz trong bài kiểm tra thao tác là nhịp mô phỏng.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/21`. Vé cũ còn dùng được, số trạm của bố trí cũ không tự bật chốt ở phòng mới. Kiểm tra giữ trạng thái chốt và quyền hồi đã nhận khi tải lại lượt mới. Ghi bản build, các trường hợp đã qua và giới hạn còn lại trong [biên bản kiểm chứng](../../../../Verification/PetStorm/README.md).
