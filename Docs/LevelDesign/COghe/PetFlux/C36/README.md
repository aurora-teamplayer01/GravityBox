# C36 · Tidal Bore · Lướt qua cửa áp lực

## 1. Định danh, phạm vi và trạng thái

Flux Lab · 23/12/2026 · Codex · Đang kiểm chứng. Giữ vị trí 36, ID `coghe.pet.c36`, cảnh `Assets/Playable/COgheSlimeS136.unity` và `Room36.asset`. [Hình học của phòng](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) dùng bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Sơ đồ bên dưới và [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã nhận thao tác kéo thả, sáng ba chốt và đưa đủ 32 hạt qua lỗ |
| Hình ảnh và nghiệm thu | [Kết quả kiểm thử](../../../../Verification/PetFlux/README.md). Cần nhận xét khi chơi tay trên điện thoại |

## 2. Mục tiêu và vị trí

Người chơi vừa tập truyền đà giữa hai lò xo ở C35. Giờ cần phóng vào một dòng ngược đủ mạnh để COghe có thể quay về chốt ở đáy sau khi lao quá đà. Chọn đúng lúc cổng mở, một cú bổ nhào sẽ đưa cả thân qua cửa rồi dừng bên túi khí. C37 mới yêu cầu đọc cả lúc đường phóng đổi chiều.

## 3. Hình học, camera và thao tác

![C36 nhìn chính diện](room.svg)

Hộp 2.710 × 1.740 mm, mặt nước ở 485 mm. S bên trái cao 604 mm. Cửa E ở vách phải cao 1.108 mm. Vách trơn bên trái chừa 64 mm dưới chân. Vách giữa tách đường bơi qua cửa khỏi đường vòng phía trên. Dùng cùng một thao tác kéo thả trong cả nước và không khí. Góc nhìn chính diện, máy quay theo COghe, giữ khung khi ngắm. Giữ bản đồ để nhìn các chốt, không có mũi tên chỉ thứ tự.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Kết quả | Cách sửa |
| --- | --- | --- |
| Bật vào vách trái rồi leo cao | C sáng ở 1.380 mm | Nếu rơi, bám lại vách ngay trên bệ S |
| Lao chéo xuống phải qua gel, tựa vào vách giữa rồi bật ngược trái | A sáng dưới bệ cao 701 mm | Nếu đáp lên trên, tránh laser ở nửa trái rồi lách xuống đầu phải |
| Căn cửa đang thu và bổ xuống ray xanh | Cơ thể tăng tốc dưới nước, qua cửa, lọt vào dòng ngược | Chờ nhịp kế trong túi khí bên trái nếu cửa vừa hạ |
| Đẩy nhẹ xuống trái để hãm lại | B sáng ở đáy và E mở | Tránh đàn cá bên phải, lấy hơi trong túi khí trên B |
| Bám mặt phải của vách giữa, bật lên, phóng ngang dưới bệ có cờ rồi leo vách phải | Đủ 32 hạt thoát qua E mới thắng | Nếu tuột xuống, bám lại vách hoặc tận dụng quạt bên phải |

Có thể thử lặn qua khe chân vách đầu rồi lấy A từ bên dưới. Lộ trình này cần thử tay thêm. Không có dao hoặc ống chuyển. Chạm lại chốt sáng không làm tắt chốt. Nếu bị cá cắn, ngạt hoặc dính laser, chọn Retry ở bảng kết quả để thử lại.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Tác dụng | Tương tác |
| --- | --- | --- |
| Ray 884 × 232 mm | Tăng tốc sang phải, hướng tới 4,9 m/s | Căn lúc cửa chu kỳ 2,5 giây tại x = 1.752 mm đang mở |
| Dòng đáy và xoáy | Gia tốc ngang −8 m/s², đẩy nhẹ lên. Xoáy nằm ngang mặt nước | Cân lại quán tính sau ray và tách khỏi đàn cá |
| Hai túi khí | Tâm ở x = 838 và 2.020 mm | Cho phép chờ nhịp kế hoặc nghỉ sau khi mở B |
| A, B, C | Ba chốt độc lập cùng mở E | Giữ tín hiệu khi rời chốt, xóa khi bắt đầu lượt mới |

Bình oxy và tăng lực nằm trên bệ S, khiên trên bệ A, cờ trên bệ phải. Lối thử không cần trợ lực. Vùng gel và bánh xoay ở tầng cao thay đổi đà theo vị trí chạm.

## 6. Hình và âm

Theo [quy tắc hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md), ray dùng cặp mũi tên xanh khác với vạch đơn của quạt. Bọt trong khối hổ phách chỉ vùng hãm. Kiểm tra hướng vệt nước, báo động cá, âm va kính và tín hiệu bật chốt dưới nước.

## 7. Độ khó và chi phí

Đường thử trên Mac dùng 11 cú. Điểm khó là bù lực cản khi đổi từ nhảy trên không sang lao dưới nước, hãm lại trong dòng ngược và căn nhịp cửa trước khi hết hơi. Không cần đợi đủ số cú.

## 8. Chơi thử và hồi quy

Đã qua cả tốc độ mô phỏng 30 và 60 trên Mac, kể cả lượt không dùng trợ lực. Cần thử tay trường hợp cổng hạ khi đuôi chưa ra hết, chờ trong từng túi khí, cạn hơi, đổi ứng dụng ở sát mặt nước và tiếp tục sau điểm hồi.

## 9. Hiệu năng thiết bị

Đo riêng đoạn ray, cửa, xoáy, đàn cá và hai túi khí cùng xuất hiện. Nhịp mô phỏng trên Mac không thể thay thế số đo thực tế về thời gian khung hình, GC và nhiệt trên iPhone. Đối chiếu với [quy trình đo](../../../../COGHE_MOBILE_PERFORMANCE.md) và [bản kiểm thử](../../../../Verification/PetFlux/README.md).

## 10. Tích hợp và nghiệm thu

Giữ chỉ số lưu 1/35 trong Campaign, tính từ 0. Kiểm tra vào từ C35, mở C37, tiếp tục lượt cũ, thưởng sao và XP chơi lại. [Đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trong bản kiểm thử trên máy tính. Cú ném của người chơi không bị khóa theo vị trí hay thứ tự chốt.
