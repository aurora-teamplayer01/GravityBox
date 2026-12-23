# COghe Pet Life · C23 · Gravity Hook

## 1. Định danh, phạm vi và trạng thái

**Storm 1 · 23/12/2026 · Codex** · `coghe.pet.c23` · Campaign 23 · `Assets/Playable/COgheSlimeS123.unity` · `Room23.asset`.

Giữ mã phòng và tiến độ của [thiết kế trước · Sunken Lock](../../PetFoundry/C23/README.md). Phần dưới mô tả cách chơi mới. [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md).

| Mốc | Đối chiếu |
| --- | --- |
| Bố trí, cơ quan | Nhánh `case 23` của `DrawStorm`. Sơ đồ chính diện ở mục 3. |
| Điều khiển, kiểm thử, nghiệm thu | [Biên bản chương](../../../../Verification/PetStorm/README.md). Tuyến thử dưới đây dành cho kiểm tra thiết kế. |

## 2. Mục tiêu và nhịp chơi

Người chơi điều khiển cả đường cong trước khi va chạm. Tới gần tâm đẩy từ phía trên có thể ép cơ thể vào gầm bệ. Phóng ngang sát vùng hút phía trên có thể đổi cao độ, vượt tường và tiếp cận nửa phải trong một nhịp.

Cần E4 và tổng 120 điểm tập luyện khi mở phòng mới. Mỗi vé dùng 6 năng lượng và 4 độ no. Có thể qua mà bỏ qua sao và trợ lực. Cửa E chờ đủ ba chốt, bất kể thứ tự.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C23 · Gravity Hook](room.svg)

Buồng 2.220 × 1.490 mm. S dưới trái, E trên vách phải ở độ cao 1.200 mm. Cực đỏ + đẩy ở thấp, cực xanh − hút trên cao. Lá trơn tím bên trái chừa khe sát sàn 52 mm. Bên phải, tường màu hổ phách có thể nứt ở đoạn dưới cao 404 mm. Dấu × là ký sinh trùng, dấu + nhỏ màu xanh là thuốc.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem toàn phòng, buông để quay lại. A, B, C là ký hiệu đối chiếu của bản vẽ, trong game không có mũi tên bắt đi theo tuyến. Kính trần, tường và bệ bám được trừ vùng phủ trơn. Vạch ngắn màu đỏ là laser, sao vàng là mục tiêu phụ.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Bật lên theo quạt trái, vòng qua mép bệ | Đáp C từ phía trên | Nếu va gầm, bám tường trái rồi phóng lại qua đầu bệ |
| Từ C hạ chéo vào gầm bệ giữa và trượt thêm sang phải | A sáng ở mặt dưới đối diện vùng đẩy | Nếu bị hất sang bên, ngắm lại từ rìa trường thay vì phóng qua tâm |
| Rời A qua khoảng trống phía trên tường, hạ xuống sát vách phải | B sáng dưới bệ H | Nếu hạ quá thấp, tránh laser dưới bệ và đổi hướng từ tường |
| Leo theo vách phải | Đến E sau khi đủ ba chốt | Lỡ ra phía giữa có thể về lại vách từ bệ H |

**Cách tiếp cận khác.** Thử luồn dưới lá trơn, dùng gió ngang để áp sát tường nứt từ trái. So sánh hai va đủ lực với một cú tăng lực. Tuyến trên có thể bỏ qua phá tường.

**Điểm dễ kẹt.** Thử bám ngay giao điểm tường kính và tấm vỡ, ở lại sát tâm hút rồi bật ngược ra. Kiểm tra không có lực kéo hạt còn sót sau khi đã thoát vùng.

## 5. Cơ quan và trạng thái

Hai trường tác dụng lên từng hạt. Hướng lực phụ thuộc vị trí của hạt so với tâm. Tấm vỡ phản ứng khi tốc độ tới vuông góc đạt 0,6 m/s. Một va thường tạo vết nứt, va thứ hai mở lối. Cú đủ lực khi đã tăng sức mạnh phá ngay. P cạnh S, R trên bệ giữa và H trên bệ phải.

Chỉ tiếp xúc đúng mặt chốt mới làm sáng ký hiệu tương ứng. Chạm lại giữ nguyên. Cần đưa đủ 32 hạt qua E để kết thúc. Trợ lực, điểm hồi và sao không thay chốt. Khi đã nhận R, giữ nút hồi 2 giây để trở về bệ đó. Lượt mới đặt lại chốt và cơ quan.

## 6. Phản hồi hình ảnh và âm thanh

Kiểm tra mũi tên đỏ tỏa ra và xanh tụ lại, đọc được hướng ngay cả khi ngôi sao nằm sát tâm. Âm nứt lần một cần phân biệt với tiếng vỡ và lần bật chốt.

## 7. Độ khó và phần thưởng

Chuyển từ đoán góc phản xạ ở C22 sang chọn đúng mép trường để đổi hướng giữa không trung. Ghi riêng tỷ lệ đi đường trên và số người phá được đường thấp rồi tự quay lại A.

Lần đầu nhận **468 XP**, chơi lại nhận **156 XP**. Ăn đủ ba sao và về đích trong cùng lượt được **3 Drops**. Kiểm lại màn thưởng khi chơi lại bằng vé đã mở.

## 8. Chơi thử và hồi quy

Đối chiếu [tuyến chạy tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với mục 4. Chạy ở 30 và 60 Hz với lực thường, tắt trợ lực, thử chạm E trước khi đủ chốt, thay đổi thứ tự chốt, rơi khỏi bệ và thử lại. Tạm dừng giữa cú phóng, mở lại sau khi vừa sáng chốt, thử nút hồi và xác nhận không nhân đôi thưởng. Kiểm tra chuyển C22 → C23 → C24 và vào lại phòng đã vượt.

## 9. Hiệu năng trên thiết bị

Đo vùng giao giữa bệ, trường lực và sao. Lấy thêm mẫu khi tường vỡ và mảnh vụn xuất hiện trong lúc camera đi ngang. Đo thời gian khung hình và bộ nhớ cấp phát trên điện thoại. Mốc 30 và 60 Hz trong bài kiểm tra thao tác là nhịp mô phỏng.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/22`. Vé cũ còn dùng được, số trạm của bố trí cũ không tự bật chốt ở phòng mới. Kiểm tra giữ trạng thái chốt và quyền hồi đã nhận khi tải lại lượt mới. Ghi bản build, các trường hợp đã qua và giới hạn còn lại trong [biên bản kiểm chứng](../../../../Verification/PetStorm/README.md).
