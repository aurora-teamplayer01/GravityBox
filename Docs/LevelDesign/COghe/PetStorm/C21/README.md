# COghe Pet Life · C21 · Slipstream

## 1. Định danh, phạm vi và trạng thái

**Storm 1 · 23/12/2026 · Codex** · `coghe.pet.c21` · Campaign 21 · `Assets/Playable/COgheSlimeS121.unity` · `Room21.asset`.

Giữ mã phòng và tiến độ của [thiết kế trước · Keyling](../../PetFoundry/C21/README.md). Phần dưới mô tả cách chơi mới. [Bản vẽ nguồn](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) · [Quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md).

| Mốc | Đối chiếu |
| --- | --- |
| Bố trí, cơ quan | Nhánh `case 21` của `DrawStorm`. Sơ đồ chính diện ở mục 3. |
| Điều khiển, kiểm thử, nghiệm thu | [Biên bản chương](../../../../Verification/PetStorm/README.md). Tuyến thử dưới đây dành cho kiểm tra thiết kế. |

## 2. Mục tiêu và nhịp chơi

Đầu chương, thử xem có thể chui liền hai khe và làm sáng một chốt bằng đúng một cú thả hay không. Băng chuyền tạo đà ngang, còn nửa sau buộc người chơi đổi từ trượt sang bám ngược rồi dùng hai luồng gió để quay về.

Cần E4 và tổng 120 điểm tập luyện khi mở phòng mới. Mỗi vé dùng 6 năng lượng và 4 độ no. Có thể qua mà bỏ qua sao và trợ lực. Cửa E chờ đủ ba chốt, bất kể thứ tự.

## 3. Sơ đồ chính diện và điều khiển

![Bố trí C21 · Slipstream](room.svg)

Buồng 2.070 × 1.340 mm. S trên bệ trái, E trên tường trái ở độ cao 1.080 mm. Băng nâu chạy sang phải ở cao độ 342 mm. Hai lá tím chừa lần lượt 59 và 56 mm so với mặt băng. Các mũi tên xanh ở rìa phải và trên cao chỉ hướng gió. B ở mặt dưới bệ R, C ở mặt trên bệ nhỏ trên hàng khe.

Kéo ngược hướng phóng rồi thả. Camera theo COghe và giữ khung khi ngắm. Giữ bản đồ nhỏ để xem toàn phòng, buông để quay lại. A, B, C là ký hiệu đối chiếu của bản vẽ, trong game không có mũi tên bắt đi theo tuyến. Kính trần, tường và bệ bám được trừ vùng phủ trơn. Vạch ngắn màu đỏ là laser, sao vàng là mục tiêu phụ.

## 4. Tuyến thử và phục hồi

| Thao tác | Phản hồi mong đợi | Nếu lệch |
| --- | --- | --- |
| Từ S, lướt ngang theo chiều băng | COghe dẹt qua hai lá, rời mép băng và chạm A ở chân tường phải | Nếu đâm vào mặt lá, lùi về phần băng trống, hạ góc phóng |
| Bật chéo lên trái, bám đáy bệ R | B sáng, vẫn bám được bên dưới | Nếu lọt lên trên bệ, vòng qua mép phải để lấy lại mặt dưới |
| Tách khỏi B về phía tường phải, để gió nâng rồi đón luồng ngang | Lướt qua nóc bệ R, hạ xuống C | Nếu vượt C, bám trần rồi giảm lực về bệ giữa |
| Từ C bật lên trái | E đã sáng và đón thân trên vách trái | Nếu lỡ lỗ có thể bám lại đúng vách |

**Cách tiếp cận khác.** Thử bám tường gần S để lên C trước rồi hạ qua đầu hai lá. So với cách lấy đà xuyên hai khe, đường vòng đổi việc căn khe lấy một cú tiếp cận B từ bên dưới.

**Điểm dễ kẹt.** Phóng xiên vào chân lá thứ hai, để đuôi còn trên băng. Kiểm tra thân tách ra khi đổi hướng và không còn bị kéo sau khi rời mặt băng.

## 5. Cơ quan và trạng thái

Băng truyền lực trên lớp tiếp xúc phía trên theo hướng +X, tốc độ mục tiêu 3,2 m/s. Khi rời băng, trọng lực và luồng khí quyết định quỹ đạo. Dưới hành lang có laser và khiên H. P ở bệ xuất phát, R ở mặt trên bệ B.

Chỉ tiếp xúc đúng mặt chốt mới làm sáng ký hiệu tương ứng. Chạm lại giữ nguyên. Cần đưa đủ 32 hạt qua E để kết thúc. Trợ lực, điểm hồi và sao không thay chốt. Khi đã nhận R, giữ nút hồi 2 giây để trở về bệ đó. Lượt mới đặt lại chốt và cơ quan.

## 6. Phản hồi hình ảnh và âm thanh

Nhìn được mũi tên chạy dọc mặt băng ngay trước khi chui vào khe. Kiểm tra âm trượt dịu dần lúc rời mép, dấu chạm B hiện phía dưới và âm bật chốt không lặp theo từng hạt.

## 7. Độ khó và phần thưởng

Tập trung vào góc đầu và lúc thoát gió phải. Thử thay lực tối đa bằng cú lướt vừa phải và so sánh vị trí rơi. Đo tỷ lệ đi xuyên cả hai khe ngay lần đầu.

Lần đầu nhận **351 XP**, chơi lại nhận **117 XP**. Ăn đủ ba sao và về đích trong cùng lượt được **3 Drops**. Kiểm lại màn thưởng khi chơi lại bằng vé đã mở.

## 8. Chơi thử và hồi quy

Đối chiếu [tuyến chạy tự động](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với mục 4. Chạy ở 30 và 60 Hz với lực thường, tắt trợ lực, thử chạm E trước khi đủ chốt, thay đổi thứ tự chốt, rơi khỏi bệ và thử lại. Tạm dừng giữa cú phóng, mở lại sau khi vừa sáng chốt, thử nút hồi và xác nhận không nhân đôi thưởng. Kiểm tra chuyển C20 → C21 → C22 và vào lại phòng đã vượt.

## 9. Hiệu năng trên thiết bị

Theo dõi va chạm khi nhiều hạt chạm cùng lúc vào lá trơn và băng, tiếp đến lúc camera bắt kịp cú phóng ngang. Đo thời gian khung hình và bộ nhớ cấp phát trên điện thoại. Mốc 30 và 60 Hz trong bài kiểm tra thao tác là nhịp mô phỏng.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/20`. Vé cũ còn dùng được, số trạm của bố trí cũ không tự bật chốt ở phòng mới. Kiểm tra giữ trạng thái chốt và quyền hồi đã nhận khi tải lại lượt mới. Ghi bản build, các trường hợp đã qua và giới hạn còn lại trong [biên bản kiểm chứng](../../../../Verification/PetStorm/README.md).
