# C48 · Overdrive · Hai cửa liên tiếp

## 1. Định danh, phạm vi và trạng thái

Tempo Lab · 23/12/2026 · Codex · Đang kiểm chứng. Campaign 48/50, ID `coghe.pet.c48`. [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) dựng `Assets/Playable/COgheSlimeS148.unity` và `Room48.asset` theo [bố trí mới](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | [Bản vẽ](room.svg), [quy tắc](../../../../COGHE_LEVEL_DESIGN_RULES.md) và các đường thử bên dưới |
| Chơi được | Đã qua bằng cùng chuỗi kéo thả trên Unity Player cho Mac, nhịp mô phỏng 30 Hz không trợ lực và 60 Hz tiêu chuẩn, gồm Retry |
| Hoàn thiện và nghiệm thu | Đối chiếu [nhật ký kiểm chứng](../../../../Verification/PetTempo/README.md) về thiết bị, lưu và hồi quy. Cảm giác ngắm bằng tay cần thử thêm |

## 2. Mục tiêu và nhịp chơi

Từ một cửa ở C47 lên hai cửa lệch pha. Cú trượt đẹp xuyên cả khe trơn và hai cửa. Nửa sau đổi hướng hoàn toàn, cần tìm đường từ vách phải lên cao để trở lại lỗ ở vách trái. Người chơi được quyền chọn thứ tự ba chốt.

## 3. Bản vẽ, camera và thao tác

![C48 nhìn chính diện](room.svg)

Hộp rộng 3.030 mm, cao 2.090 mm. Xuất phát ở (159, 424), E trên vách trái tại (0, 1.620). A trên vách trái ở cao độ 841 mm. B trên vách phải cao 494 mm. C dưới bụng bệ cao bên phải tại (2.732, 1.390). Khe 61,5 mm dưới tấm trơn nằm ngay trên băng tải đầu tiên. Kéo ngược hướng phóng rồi thả, máy quay theo thân và giữ yên khi ngắm. Giữ nút bản đồ để xem cả hai đường trên và dưới.

## 4. Tuyến thử và phục hồi

| Thao tác | Tín hiệu | Nếu hụt |
| --- | --- | --- |
| Nhảy ngược trái, chạm vách rồi hạ xuống điểm xuất phát | A sáng | Nếu chỉ chạm bệ trên, nhảy lại dọc vách ở lực thấp hơn |
| Khi cửa đầu bắt đầu thu, trượt ngang sang phải | Băng tải đưa thân qua khe 61,5 mm. Ray dưới nối lực để lọt cả hai cửa | Nếu mắc ở cửa thứ hai, đợi đợt sau rồi nhảy chếch lên để vượt mép cao hơn sàn giữa 34 mm |
| Bật lên theo vách phải, sau đó bám ngược dưới bệ | B rồi C sáng, E mở | Nếu chạm thành bệ, lùi điểm bật xuống một chút. Có thể mượn cột gió khi nó đi qua |
| Từ C, lao về mặt phải của trụ thứ hai rồi bật lên ray cao | Ray quăng thân ngược sang trái, tấm kính giòn nứt | Nếu hụt ray, bám lại trụ hoặc dùng lò xo dưới cực từ. Tránh chờ trên laser |
| Từ khoang giữa quay lại cửa thứ hai, đợi cửa mở rồi phóng chéo lên | Bám được mặt phải của trụ, có thể bật vào ray lần hai | Khi đĩa hất sang phía sai, trở lại ray dưới. Vết nứt vẫn còn |
| Bật vào ray cao, đâm thủng kính rồi đẩy dọc vách trái | Thân rơi về bệ trái, đã có thể lên E | Nếu đã lấy Power, cú đâm đủ lực có thể phá kính ngay lần đầu |

Chốt vẫn sáng khi bị hất ra xa hoặc rơi xuống. Lượt thắng cần cả ba chốt và đủ 32 hạt đi qua E. Không tách hay dùng ống trung chuyển. Retry sau khi thua đặt lại vách, cửa và các vùng lực.

## 5. Cơ chế dùng chung

| Bộ phận | Tác động |
| --- | --- |
| Băng tải và hai cửa | Băng đưa sang phải với tốc độ đích 3,6 m/s. Trong chu kỳ 2,5 giây, cửa đầu mở hết từ 1,38 đến 1,87 giây. Cửa sau từ 1,57 đến 2,06 giây. Cả hai dừng trước khi ép vào đuôi |
| Hai ray | Ray dưới tăng tốc sang phải tới 5,1 m/s. Hai cửa cách nhau 889 mm, khoảng 0,17 giây ở tốc độ đó. Ray trên hướng ngược lại, đẩy về vách giòn với tốc độ đích 4,9 m/s |
| Đĩa quay quanh tâm | Tâm quỹ đạo tại (1.372, 1.128), bán trục 146 và 296 mm, đường kính đĩa 206 mm. Khoảng hở tới vật cứng ít nhất 163 mm |
| Bên phải | Cực từ đổi chiều, lò xo đẩy cơ bản 5,5 m/s và quạt trượt ngang ±157 mm. Lực gió luôn hướng lên 18 m/s², vị trí cột gió thay đổi theo nhịp |

[Quy tắc lực](../../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) đọc vận tốc và tiếp xúc thực, không dùng đường giải mẫu. Power trên bệ đầu, khiên ở bệ trái cao, mốc hồi ở bệ phải cao. Không bắt buộc lấy trợ lực.

## 6. Phản hồi

Quan sát cung xanh trên hai đồng hồ và chiều mũi tên của ray. Cần phân biệt vòng quỹ đạo với vành đĩa thật sự gây va chạm. Kiểm tra vết nứt và tiếng kính vỡ trong lúc hai ray chuyển động theo [phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md).

## 7. Độ khó và chi phí

Cửa mở hết 0,49 giây mỗi nhịp, ngắn hơn 0,57 giây của C47. Đợi đến khi thấy cả hai cửa cùng mở mới rời bệ dễ làm trễ nhịp. Lượt thử hụt cho thấy ở chân cửa thứ hai, đẩy ngang có thể chỉ dính vào mép. Hướng phóng chếch lên vừa vượt được mép vừa đưa COghe tới mặt trụ bên kia.

## 8. Chơi thử và hồi quy

[Bài kiểm tra thao tác](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) qua tuyến A → B → C → E bằng 13 lần thả. Cú thứ ba trượt từ bệ đầu tới vách phải trong một nhịp. Hai lần va ở phía trên tạo trạng thái nứt rồi vỡ. Cần thử thêm đường phá bằng Power, khi chậm cửa thứ hai, bám nhầm mặt C, chuyển nền giữa lượt và nạp lại sau cú đâm đầu tiên.

## 9. Hiệu năng trên thiết bị

Đo đoạn phá kính trên đường về với quạt và đĩa cùng hoạt động. Tách chi phí vật lý, VFX, GC và các khung chậm theo [quy trình mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Nhịp phát lại trên Mac không đo FPS iPhone.

## 10. Tích hợp, tương thích và nghiệm thu

Vị trí lưu 1/47. Tiến trình thường tiếp nối C47, E7 và tổng tập ít nhất 610. Lượt hợp lệ đầu mở C49 và nhận 15.834 XP, chơi lại 5.278 XP theo [bảng thưởng](../../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs). Nạp lại cần đúng chốt, trạng thái tường giòn và mốc hồi. Thử không nhận XP hai lần sau khi quay lại từ nền. Bản thử mở sẵn phòng không dùng làm bằng chứng nhận XP.
