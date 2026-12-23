# COghe Pet Life · C25 · Counterflow

## 1. Định danh, phạm vi và trạng thái

**Storm 1 · 23/12/2026 · Codex** · `coghe.pet.c25` · Campaign 25 · `Assets/Playable/COgheSlimeS125.unity` · `Room25.asset`.

Giữ mã phòng và tiến độ của [thiết kế trước · The Blink](../../PetFoundry/C25/README.md). Phần dưới mô tả cách chơi mới. [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md).

| Mốc | Đối chiếu |
| --- | --- |
| Bố trí, cơ quan | Nhánh `case 25` của `DrawStorm`. Sơ đồ chính diện ở mục 3. |
| Điều khiển, kiểm thử, nghiệm thu | [Biên bản chương](../../../../Verification/PetStorm/README.md). Tuyến thử dưới đây dành cho kiểm tra thiết kế. |

## 2. Mục tiêu và nhịp chơi

Ghép hai băng chuyền ngược hướng với một cửa trượt. Lúc đi người chơi canh cửa để lấy đà làm nứt tường. Lúc về cần quyết định rời băng trên ở đâu để quay xuống bắt chốt ở mặt dưới. Cú vượt cửa và đâm tường liền nhau là điểm nhấn của phòng.

Cần E4 và tổng 120 điểm tập luyện khi mở phòng mới. Mỗi vé dùng 6 năng lượng và 4 độ no. Có thể qua mà bỏ qua sao và trợ lực. Cửa E chờ đủ ba chốt, bất kể thứ tự.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C25 · Counterflow](room.svg)

Buồng 2.350 × 1.590 mm. S bên trái, E trên trần ở x = 503 mm. Băng dưới hướng phải, băng trên hướng trái. Tấm đỏ đứng là cửa rút, phần tím phía trên là lớp trơn. Tường hổ phách có thể phá. Vòng xanh lá là trống nảy, tấm nghiêng xanh lá là mặt bật. Dấu × là ký sinh trùng, dấu + nhỏ màu xanh là thuốc.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem toàn phòng, buông để quay lại. A, B, C là ký hiệu đối chiếu của bản vẽ, trong game không có mũi tên bắt đi theo tuyến. Kính trần, tường và bệ bám được trừ vùng phủ trơn. Vạch ngắn màu đỏ là laser, sao vàng là mục tiêu phụ.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Từ S, canh nhịp cửa để trượt sang phải | Qua cửa và va tường hổ phách. Với lực thường, bắn tiếp vào vết nứt để mở lối | Nếu cửa đang khép, đợi nhịp sau hoặc đổi hướng. Tránh ở lâu trên laser khi rơi xuống |
| Qua tường rồi bật lên gầm bệ H | A sáng ở mặt dưới | Nếu qua khỏi chốt, bám tường phải thấp và bật ngược vào gầm |
| Lấy đà vào luồng khí, tránh hoặc mượn mặt nảy nghiêng | Vọt lên trên, chạm C sát góc phải | Nếu bị đánh trở lại, tiếp cận từ trên dọc theo trần |
| Trở về trái qua tầng trên, lượn xuống quanh đầu bệ R | B sáng bên dưới. Từ vách trái đi lên rồi phóng về E | Phân biệt mặt có R với mặt có B. Tránh trống tròn nếu cần giữ đà ngang |

**Cách tiếp cận khác.** Thử vòng lên bệ R ngay từ phía S, chạm B trước, sau đó dùng tầng trên để tìm C rồi quay xuống A. So với đường qua cửa, cần một đường về lại E mà không bị băng kéo quá xa.

**Điểm dễ kẹt.** Khi cửa sắp hạ xuống đuôi, thử lùi về trái, đổi sang nhảy cao và chờ cửa mở lại. Ở góc phải, thử trượt dọc mặt nảy vào phần kính trống trên C.

## 5. Cơ quan và trạng thái

Cửa có chu kỳ 2,5 giây. Khi đang khép, tấm dừng trước khi chạm hạt cản đường. Băng dưới kéo sang phải 3,45 m/s, băng trên kéo sang trái 3,25 m/s ở mặt trên. P trước băng dưới giúp phá tường bằng một va đủ lực. H và R tách riêng ở mặt trên hai bệ có chốt.

Chỉ tiếp xúc đúng mặt chốt mới làm sáng ký hiệu tương ứng. Chạm lại giữ nguyên. Cần đưa đủ 32 hạt qua E để kết thúc. Trợ lực, điểm hồi và sao không thay chốt. Khi đã nhận R, giữ nút hồi 2 giây để trở về bệ đó. Lượt mới đặt lại chốt và cơ quan.

## 6. Phản hồi hình ảnh và âm thanh

Quan sát được nhịp thu cửa và hướng chạy của từng băng. Khi tường vỡ, kiểm tra vùng mảnh vỡ không giấu vạch laser ở đáy. Phân biệt tiếng nứt, âm nảy và dấu xác nhận A phía dưới bệ.

## 7. Độ khó và phần thưởng

So với xoáy liên tục của C24, phòng này có thêm thời điểm cửa khép và đổi chiều trên cao. Ghi số lần lỡ nhịp cửa, tiếp cận B sai mặt và cú bật chéo ở góc C.

Lần đầu nhận **624 XP**, chơi lại nhận **208 XP**. Ăn đủ ba sao và về đích trong cùng lượt được **3 Drops**. Kiểm lại màn thưởng khi chơi lại bằng vé đã mở.

## 8. Chơi thử và hồi quy

Đối chiếu [tuyến chạy tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với mục 4. Chạy ở 30 và 60 Hz với lực thường, tắt trợ lực, thử chạm E trước khi đủ chốt, thay đổi thứ tự chốt, rơi khỏi bệ và thử lại. Tạm dừng giữa cú phóng, mở lại sau khi vừa sáng chốt, thử nút hồi và xác nhận không nhân đôi thưởng. Qua C25, điều kiện tiến hoá và tập luyện của C26 tăng lên E5 và 230 điểm.

## 9. Hiệu năng trên thiết bị

Đo lúc qua cửa còn đang trượt, vỡ tường cạnh laser và chuyển từ quạt sang vách bật. Theo dõi cả trường hợp kích hoạt hiệu ứng tăng lực. Đo thời gian khung hình và bộ nhớ cấp phát trên điện thoại. Mốc 30 và 60 Hz trong bài kiểm tra thao tác là nhịp mô phỏng.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/24`. Vé cũ còn dùng được, số trạm của bố trí cũ không tự bật chốt ở phòng mới. Kiểm tra giữ trạng thái chốt và quyền hồi đã nhận khi tải lại lượt mới. Ghi bản build, các trường hợp đã qua và giới hạn còn lại trong [biên bản kiểm chứng](../../../../Verification/PetStorm/README.md).
