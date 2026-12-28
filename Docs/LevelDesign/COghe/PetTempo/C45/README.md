# C45 · Double Clutch · Cửa kép

## 1. Định danh, phạm vi và trạng thái

Tempo Lab · 23/12/2026 · Codex · Đang kiểm chứng. Giữ vị trí 45, ID `coghe.pet.c45`, cảnh `Assets/Playable/COgheSlimeS145.unity` và `Room45.asset`. [Hình học của phòng](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs) dùng bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Sơ đồ bên dưới và [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã nhận thao tác kéo thả, sáng ba chốt và đưa đủ 32 hạt qua lỗ |
| Hình ảnh và nghiệm thu | [Ảnh dọc](../../../../Verification/PetTempo/c45.png) · [Video chơi](../../../../Verification/PetTempo/c45.mp4) · [Kết quả kiểm thử](../../../../Verification/PetTempo/README.md). Cần nhận xét khi chơi tay trên điện thoại |

## 2. Mục tiêu và vị trí

Sau nhịp quạt và cửa trên cao ở C44, người chơi phải căn hai cửa nối tiếp. Cửa thứ hai mở sau cửa đầu đúng 0,22 giây. Đường sát sàn giúp chạm chốt đáy, đường cao tốc hướng sang trái giúp xuyên nhanh qua cả hai vách. Cần chọn lúc nằm thấp và lúc mượn đà của ray. C46 đưa cách đọc nhịp cửa này xuống nước.

## 3. Hình học, camera và thao tác

![C45 nhìn chính diện](room.svg)

Hộp 2.770 × 1.890 mm, S ở sàn bên phải. Mỗi cổng rộng 52 mm, cao 440 mm, cách nhau 840 mm tính từ tâm. Mép dưới ray ở cao độ 72 mm. Vách trái có lớp phủ trơn ở giữa, đoạn kính nứt phía trên. E ở vách trái, cao 1.490 mm. Dùng cùng cơ chế kéo thả, máy quay chính diện theo thân, giữ khung khi ngắm và giữ bản đồ để nhìn phòng. Bản đồ không tiết lộ thứ tự chốt.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Kết quả | Cách sửa |
| --- | --- | --- |
| Nhảy một cung ngắn sang trái để đáp vào lò xo | Phản lực hất cả thân chạm A dưới bệ bên phải | Nếu trượt lên trên bệ, vòng qua đầu bên phải rồi lấy góc lại từ sàn |
| Chờ kim ở cửa phải sắp vào cung xanh rồi từ A phóng chếch xuống trái thật dốc | Lọt vào đáy khoang giữa, dưới ray | Nếu bị chặn, lùi ra cạnh lò xo rồi đợi nhịp kế |
| Trượt thấp qua B, tiếp tục chờ tín hiệu cửa trái | B sáng khi bám sàn, có thể dừng trước cửa | Nếu ray cuốn qua quá sớm thì quay lại dưới ray ở nhịp kế |
| Phóng ngang qua cửa trái, bật chếch lên tránh ký sinh, leo tiếp dọc kính | C sáng ở vách trái, E mở | Đừng đứng yên trên laser. Nếu mang ký sinh, lấy viên thuốc bên quạt |
| Lấy đà từ bên phải quạt rồi phóng chếch lên trái vào vùng nâng | COghe đáp lên bệ có cờ | Nếu đập bụng bệ, bám lại vách rồi thử từ điểm gần luồng gió hơn |
| Từ bệ bật dọc tường đến E | Thoát khi đủ 32 hạt | Nếu còn thiếu một đoạn, bật ngắn lên từ vách |

Có thể thử phá kính trên cùng để mở lối về giữa hai khoang thay vì chờ cặp cửa. Cần kiểm chứng đường vòng riêng. Không có dao hoặc ống chuyển. Nếu bị laser đốt, chọn Retry để thử lại.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Tác dụng | Dấu hiệu |
| --- | --- | --- |
| Cửa phải ở x = 1.950 mm | Mở hết trong 0,64 giây mỗi chu kỳ 2,5 giây | Kim đồng hồ đi qua cung xanh ngọc trước cửa kia |
| Cửa trái ở x = 1.110 mm | Cùng khoảng mở, trễ 0,22 giây | Nếu lỡ nhịp, nhận diện cửa bằng vị trí đèn ở đầu trục |
| Ray và bệ phóng | Ray hướng trái, tốc độ đích 4,9 m/s. Lò xo bên phải hất ngược lên | Hai mũi tên xanh chỉ hướng của ray, vạch gấp khúc đánh dấu mặt bật |
| Đĩa trượt | Đường kính 228 mm, chạy dọc theo quãng 814 mm | Đọc hướng di chuyển trước khi nhảy lên giữa hai cửa |
| A, B, C | Chốt mặt dưới, đáy và vách trái cùng mở E | Chạm lại chốt sáng không đổi trạng thái, khởi động lại sẽ xóa cả ba |

Tăng lực bên phải lò xo, khiên trên bệ A, cờ ở bệ trái. Viên thuốc trong quạt nằm trên đường cao, dùng khi bị ký sinh từ vùng sàn bên trái.

## 6. Hình và âm

Theo [quy tắc hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md), kim đồng hồ báo pha, đèn giữa báo trạng thái cửa thực tế. Mũi tên trong đĩa chạy theo vận tốc, nét đứt nhạt biểu diễn đường chạy và hai chấm đánh dấu đầu mút. Kiểm tra tiếng nảy khi đĩa đuổi kịp COghe, âm kính nứt ở nhánh cao.

## 7. Độ khó và chi phí

Đường thử trên Mac cần 10–11 cú. Khi COghe chỉ bám được tới y = 1.395 mm trên vách trái, cần thêm một cú ngắn để tới E. Khó ở lựa chọn đường thấp, thời điểm đổi nhịp và góc vào quạt. Hành trình đĩa có khoảng hở tối thiểu 274 mm. Cụm lỗ cách vùng nút gần nhất 537 mm theo bộ dựng.

## 8. Chơi thử và hồi quy

Đã qua ở cả nhịp mô phỏng 30 và 60 có thử lại, kể cả lượt không dùng trợ lực. Thử thêm khi nửa thân ở cửa đầu, hụt cửa thứ hai, phá kính ở đường trên, đổi ứng dụng khi bám tường và chơi lại từ điểm hồi.

## 9. Hiệu năng thiết bị

Ghi riêng chi phí của hai cửa độc lập, đĩa đổi hướng, lực đẩy của ray và mảnh vỡ ở đường trên. Nhịp mô phỏng trên Mac không thể thay thế số đo thực tế về thời gian khung hình, GC và nhiệt trên iPhone. Đối chiếu với [quy trình đo](../../../../COGHE_MOBILE_PERFORMANCE.md) và [bản kiểm thử](../../../../Verification/PetTempo/README.md).

## 10. Tích hợp và nghiệm thu

Giữ chỉ số lưu 1/44 trong Campaign, tính từ 0. Kiểm tra vào từ C44, mở C46, tiếp tục lượt cũ, thưởng sao và XP chơi lại. [Đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trong bản kiểm thử trên máy tính. Cú ném của người chơi không bị khóa theo vị trí hay thứ tự chốt.
