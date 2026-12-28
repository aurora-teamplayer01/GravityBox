# C47 · Counterweight · Đối trọng

## 1. Định danh, phạm vi và trạng thái

Tempo Lab · 23/12/2026 · Codex · Đang kiểm chứng. Campaign 47/50, ID `coghe.pet.c47`. [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) dựng `Assets/Playable/COgheSlimeS147.unity` và `Room47.asset` từ [bố trí mới](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | [Bản vẽ](room.svg), [luật thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) và các tuyến bên dưới |
| Chơi được | Đã qua bằng cùng chuỗi kéo thả trên Unity Player cho Mac, nhịp mô phỏng 30 Hz không trợ lực và 60 Hz tiêu chuẩn, gồm Retry |
| Hoàn thiện và nghiệm thu | Xem [nhật ký kiểm chứng](../../../../Verification/PetTempo/README.md) về thiết bị và hồi quy. Cảm giác ngắm bằng tay cần thử thêm |

## 2. Mục tiêu và nhịp chơi

Sau C46, người chơi phải vừa đọc nhịp vừa chọn bên để lấy đà. Cùng một cú lao vào đĩa có thể hất thân lên cao hoặc chỉ đẩy nhẹ sang bên tùy đĩa đi tới hay lùi xa. Khi một đĩa hạ xuống, đĩa kia lên cao, để hở đường ngang. Người chơi tự chọn thứ tự ba chốt. Không đánh dấu từng điểm đáp.

## 3. Bản vẽ, camera và thao tác

![C47 nhìn chính diện](room.svg)

Hộp rộng 2.730 mm, cao 2.170 mm. Xuất phát từ bệ bên trái tại (155, 873), lỗ E trên sàn ở x = 1.684 mm. Lò xo phải đặt tại x = 2.033 mm để chừa 91 mm kính giữa lò xo và cả viền lẫn chặn cửa. A ở vách trái cao 433 mm, B dưới bụng cầu tại (1.233, 1.476), C ở vách phải cao 1.734 mm. B nằm trọn bên trái trụ giữa, chừa 17 mm từ mép chốt tới trụ. Máy quay đi theo thân, giữ bản đồ để đọc toàn phòng. Kéo ngược hướng phóng rồi thả. Mặt phủ trơn giữa phòng không cho bám.

## 4. Tuyến thử và phục hồi

| Thao tác | Tín hiệu | Nếu hụt |
| --- | --- | --- |
| Từ bệ trái, phóng chếch lên phải vào quạt | Gió nâng thân qua đĩa tới mặt dưới B | Nếu đập cạnh thay vì dính dưới bụng bệ, giảm góc ngẩng. Chờ đĩa trái xuống thấp |
| Từ B, đợi đĩa đi lên rồi chúc xuống phía trái | Trượt dưới vành đĩa tới khoảng sát vách trái | Nếu dính lại ở bệ đầu, hạ thấp quỹ đạo ở lần thử tiếp |
| Từ sàn vọt gần thẳng đứng lên dọc vách | A sáng. Đã có hai chốt | Đổi điểm bám sát phía trong vách để điều chỉnh góc |
| Đợi cửa giữa mở và đĩa trái nâng lên. Từ A phóng ngang | Thân nảy trên mép phải của lò xo trái, lọt giữa hai đĩa, qua cửa rồi đón gió phía phải | Nếu hụt, đợi đĩa rời khỏi lò xo rồi lấy đà. Tránh đứng yên trên laser dưới hành lang |
| Chạm vách phải rồi phóng dọc vách để xác nhận C | C sáng, E mở | Nếu vượt quá chốt, bật nhẹ xuống sát vách trước khi lên lại |
| Đợi đĩa phải xuống, phóng chéo trái rồi trượt vào E | Thân đáp sát chân trụ phía phải, có thể lách sang lỗ bằng cú kéo ngắn | Nếu đĩa đổi hướng quá sớm, bám bệ phải để ngắm lại |

Điều kiện thắng là mở đủ ba chốt rồi đưa toàn bộ 32 hạt qua E. Không có máy cắt hay ống trung chuyển. Hụt cú nhảy vẫn giữ các chốt đã bật. Nếu bị laser hạ, Retry đặt lại đồng hồ phòng và trạng thái cơ quan.

## 5. Cơ chế dùng chung

| Bộ phận | Tác động |
| --- | --- |
| Đĩa nảy | Đường kính 246 mm. Hai tâm ở x = 815 và 1.915 mm, đổi độ cao từ 379 tới 1.613 mm trong nửa chu kỳ 1,25 giây. Tốc độ lớn nhất khoảng 1,55 m/s. Khoảng hở nhỏ nhất tới bệ giữa 184 mm |
| Lò xo và quạt | Hai lò xo dưới đĩa cấp lực một lần mỗi cú thả, vận tốc đẩy cơ bản 5,45 m/s. Quạt sát hai vách tạo gia tốc hướng lên 15 m/s² |
| Cửa | Cửa dọc ở trụ giữa, cao 632 mm. Mở hết từ giây 1,34 đến 1,91 trong chu kỳ 2,5 giây. Thanh dừng khi còn đuôi trong khe |

[Mô phỏng lực](../../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) kiểm tra đường quét của từng đĩa trên 32 hạt, tính phản xạ theo vận tốc tương đối. Power trên bệ xuất phát, khiên ở sàn trái và mốc hồi trên bệ phải. Không bắt buộc lấy trợ lực.

## 6. Phản hồi

Đọc mũi tên trên mặt đĩa và cung xanh ở đồng hồ cửa. Đối chiếu [quy tắc hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md) khi đĩa xuống gần lò xo. Kiểm tra âm va đĩa và âm mở chốt B đủ rõ giữa hai quạt.

## 7. Độ khó và chi phí

Ở lần thử từ bệ đầu, góc 37° khiến thân rơi về chân trụ, 39° bắt đúng B, 41° đập sườn cầu. Các giá trị chỉ mô tả một lần lấy đà cụ thể. Trên đường về, đứng ở hai phía của cùng một đĩa đang di chuyển sẽ cho hai hướng nảy khác nhau.

## 8. Chơi thử và hồi quy

[Bài kiểm tra thao tác](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) qua tuyến B → A → C → E bằng 8 lần thả. Ở cú thứ tư, thân đi từ vách trái gần A tới vách phải trong một lần phóng. Có lượt kích C ngay trên đường lên, có lượt cần quay xuống dọc vách. Đường vòng qua nóc cầu và thứ tự chốt khác cần thử thêm. Rà lại khi nhả sát nhịp cửa khép, giữ ngắm trong lúc đĩa tiến gần, chuyển nền và nạp lại.

## 9. Hiệu năng trên thiết bị

Đo đoạn cả hai đĩa và lò xo cùng xuất hiện, nhất là khi thân đổi hướng liên tiếp sát cửa. Ghi khung chậm, chi phí vật lý và GC theo [quy trình mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Nhịp phát lại trên Mac không đo FPS trên điện thoại.

## 10. Tích hợp, tương thích và nghiệm thu

Vị trí lưu 1/46. Tiến trình thường tiếp nối C46, E7 và tổng tập ít nhất 610. Lần thắng hợp lệ đầu mở C48 và nhận 13.767 XP, chơi lại nhận 4.589 XP theo [bảng thưởng](../../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs). Kiểm tra khôi phục chốt và mốc hồi, không trao XP trùng khi quay lại từ nền. Bản thử mở sẵn phòng không dùng làm chứng cứ nhận XP.
