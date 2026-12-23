# COghe Pet Life · C24 · Whirlpool

## 1. Định danh, phạm vi và trạng thái

**Storm 1 · 23/12/2026 · Codex** · `coghe.pet.c24` · Campaign 24 · `Assets/Playable/COgheSlimeS124.unity` · `Room24.asset`.

Giữ mã phòng và tiến độ của [thiết kế trước · Overprint](../../PetFoundry/C24/README.md). Phần dưới mô tả cách chơi mới. [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md).

| Mốc | Đối chiếu |
| --- | --- |
| Bố trí, cơ quan | Nhánh `case 24` của `DrawStorm`. Sơ đồ chính diện ở mục 3. |
| Điều khiển, kiểm thử, nghiệm thu | [Biên bản chương](../../../../Verification/PetStorm/README.md). Tuyến thử dưới đây dành cho kiểm tra thiết kế. |

## 2. Mục tiêu và nhịp chơi

Áp dụng kiến thức về trường lực của C23 vào dòng xoáy sát mặt nước. Một phía kéo xuống đáy gần A, phía đối diện có thể đưa thân ra khỏi nước. Người chơi phải nghĩ cả đường thở trước khi chui qua lá trơn.

Cần E4 và tổng 120 điểm tập luyện khi mở phòng mới. Mỗi vé dùng 6 năng lượng và 4 độ no. Có thể qua mà bỏ qua sao và trợ lực. Cửa E chờ đủ ba chốt, bất kể thứ tự.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C24 · Whirlpool](room.svg)

Buồng 2.200 × 1.530 mm, mặt nước cách đáy 510 mm. S bên phải, E thấp hơn mặt nước 58 mm trên vách trái. Xoáy xanh ngọc quay ngược chiều kim đồng hồ. Lá tím chừa 71 mm ở đáy. Mũi tên dưới nước chỉ dòng chảy sang trái, mũi tên trên mặt nước chỉ quạt. Vòng xanh lá là trống nảy. Ký hiệu >< đánh dấu khu vực cá.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem toàn phòng, buông để quay lại. A, B, C là ký hiệu đối chiếu của bản vẽ, trong game không có mũi tên bắt đi theo tuyến. Kính trần, tường và bệ bám được trừ vùng phủ trơn. Vạch ngắn màu đỏ là laser, sao vàng là mục tiêu phụ.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Bật lên vách phải từ S | Lấy C trong vùng không khí trước khi lặn | Nếu trượt xuống nước, trở về mép phải và tránh cá dưới bệ |
| Lao chéo xuống trái, đón phía đi xuống của xoáy rồi chỉnh nhẹ dọc đáy | Chạm A bên trái tâm xoáy | Nếu bị đẩy cao, tận dụng bên phải của xoáy để lấy hơi rồi thử lại |
| Thu mình chui qua khe đáy và xuôi dòng trái | Qua lá trơn, vươn lên lấy lại hơi bên trái trống | Nếu thiếu oxy, ưu tiên ra khỏi mặt nước gần nhất trước khi vòng lại |
| Từ tường trái bật vào gầm bệ có laser | Chạm B rồi quay về E sát mặt nước, tránh va thẳng vào trống | Nếu ở trên bệ, rời vùng đỏ rồi vòng dưới mép bệ |

**Cách tiếp cận khác.** Thử lặn lấy A trước, đi theo sườn phải của xoáy để ra khỏi nước rồi về C. Đường trên qua R cho phép ngắm lại B từ phía đối diện.

**Điểm dễ kẹt.** Khe giữa đáy và lá tím, cạnh trống gần E và mặt dưới bệ B. Đặc biệt kiểm tra hành vi khi chỉ phần đuôi còn dưới nước lúc thân đã lấy lại hơi.

## 5. Cơ quan và trạng thái

Xoáy đặt tại (1.250, 405) mm, đường kính 800 mm. Lực xoáy có thành phần tiếp tuyến và đẩy nhẹ ra ngoài. Dòng ngang ở đáy, lực cản nước và trọng lực cùng ảnh hưởng chuyển động. O và H trên bệ xuất phát, P ở góc cao trái, R trên bệ cao giữa.

Chỉ tiếp xúc đúng mặt chốt mới làm sáng ký hiệu tương ứng. Chạm lại giữ nguyên. Cần đưa đủ 32 hạt qua E để kết thúc. Trợ lực, điểm hồi và sao không thay chốt. Khi đã nhận R, giữ nút hồi 2 giây để trở về bệ đó. Lượt mới đặt lại chốt và cơ quan.

## 6. Phản hồi hình ảnh và âm thanh

Đọc được chiều xoáy qua chuyển động vòng, phân biệt với nước chảy ngang và gió lên. Kiểm tra âm xuống nước, cảnh báo thiếu oxy và âm bật chốt dưới nước. Laser ở mặt trên bệ B không được che dấu chốt dưới bệ.

## 7. Độ khó và phần thưởng

Cần tính đường lấy hơi trước cú vào A thay vì chỉ căn góc giữa hai trường. Đo tỷ lệ hụt hơi giữa A và B, số lần bật nhầm trống lúc về lỗ và mức chênh khi dùng bình O.

Lần đầu nhận **540 XP**, chơi lại nhận **180 XP**. Ăn đủ ba sao và về đích trong cùng lượt được **3 Drops**. Kiểm lại màn thưởng khi chơi lại bằng vé đã mở.

## 8. Chơi thử và hồi quy

Đối chiếu [tuyến chạy tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với mục 4. Chạy ở 30 và 60 Hz với lực thường, tắt trợ lực, thử chạm E trước khi đủ chốt, thay đổi thứ tự chốt, rơi khỏi bệ và thử lại. Tạm dừng giữa cú phóng, mở lại sau khi vừa sáng chốt, thử nút hồi và xác nhận không nhân đôi thưởng. Kiểm tra chuyển C23 → C24 → C25 và vào lại phòng đã vượt.

## 9. Hiệu năng trên thiết bị

Đo lúc COghe đi từ dòng xoáy vào dòng ngang, hướng camera qua mặt nước có cá và khi bọt nước xuất hiện gần laser. Đo thời gian khung hình và bộ nhớ cấp phát trên điện thoại. Mốc 30 và 60 Hz trong bài kiểm tra thao tác là nhịp mô phỏng.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/23`. Vé cũ còn dùng được, số trạm của bố trí cũ không tự bật chốt ở phòng mới. Kiểm tra giữ trạng thái chốt và quyền hồi đã nhận khi tải lại lượt mới. Ghi bản build, các trường hợp đã qua và giới hạn còn lại trong [biên bản kiểm chứng](../../../../Verification/PetStorm/README.md).
