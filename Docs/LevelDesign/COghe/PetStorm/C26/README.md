# C26 · Undertow · Luồn qua dòng xiết

## 1. Định danh, phạm vi và trạng thái

Storm Lab · 23/12/2026 · Codex · Đang kiểm chứng. Cảnh `Assets/Playable/COgheSlimeS126.unity`, `Room26.asset` và ID `coghe.pet.c26` giữ vị trí 26. [Thiết kế cũ](../../PetFoundry/C26/README.md) lưu riêng. [Sơ đồ cơ quan](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) dùng chung bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Bản vẽ bên dưới và [luật thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã mở được ba chốt và đưa đủ 32 hạt qua cửa |
| Hình ảnh và nghiệm thu | Xem [bản kiểm thử](../../../../Verification/PetStorm/README.md), cần phản hồi khi chơi tay |

## 2. Mục tiêu và vị trí

Sau hai băng tải ngược chiều ở C25, bài này chuyển từ đợi cửa trên mặt phẳng sang chọn điểm xuống nước. Ở dưới, dòng đẩy giúp tiết kiệm đà nhưng thời gian lặn có hạn. Phía trên là đường vòng có thể lấy hơi. Chọn nhầm mặt của bệ giữa sẽ đáp vào laser thay vì chốt.

## 3. Hình học, camera và thao tác

![C26 nhìn chính diện](room.svg)

Hộp 2.430 × 1.620 mm. Bệ S bên trái cao 594 mm, cách mặt nước 101 mm. Miệng E trên vách phải ở độ cao 445 mm, ngay dưới mặt nước. Khe dưới vách phủ trơn rộng theo chiều đứng 73 mm. Kéo và thả như C11, không xoay hộp. Máy quay theo thân và đứng yên lúc kéo. Giữ bản đồ để thấy đồng thời các chốt. Bản đồ không đánh số đường đi.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Khi làm đúng | Nếu lỡ đà |
| --- | --- | --- |
| Bật dọc vách trái trước khi lặn | Chốt C sáng, về lại bệ xuất phát được | Vào nước sớm thì quay lên bằng mép trái |
| Đợi cửa thu, lách sang phải rồi bật từ vách vào bụng bệ giữa | A sáng dưới mặt kính, thân treo ngược | Nếu thấy laser trên mặt bệ, rời khỏi ngay và vòng xuống dưới |
| Lặn xuống giữa bể rồi lướt qua chân vách | Dòng đẩy giúp tới B ở đáy phải | Xuống quá chậm thì chọn nơi ngoi lên lấy hơi trước khi thử lại |
| Từ B phóng chếch lên bên phải | E mở khi cả ba chốt sáng, đủ 32 hạt thoát mới thắng | Không chờ trong vùng cá, bám mặt nước rồi quay lại |

Một cách khác đáng thử là vượt đầu cửa bằng đường cao rồi lặn ngược xuống A. Kích hoạt lại chốt không thay đổi trạng thái. Không có cơ chế cắt hoặc ống chuyển. Nếu bị cắn, hết hơi hoặc bị laser đốt, xử lý qua màn thất bại và Retry. Lượt mới không giữ đà từ cú trước.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Quy luật | Phục hồi |
| --- | --- | --- |
| Cửa x = 696 mm | Chu kỳ 2,5 giây, thu về phía trên, chờ đuôi qua khi đóng | Rút về, chờ nhịp sau |
| Dòng đáy và xoáy phải | Dòng đẩy sang phải và nâng nhẹ. Xoáy thuận chiều kim đồng hồ đẩy ra mép | Rời vùng tác dụng hoặc lấy hơi |
| Bệ giữa và hai chốt bên | A ở mặt dưới, B ở đáy, C ở tường. Ba tín hiệu độc lập cùng mở E | Thử lại tại chỗ khi chưa chạm đúng mặt |

Cột gió ở tầng trên, trụ nảy ngoài vùng xoáy và vách nảy nghiêng tạo góc tiếp cận khác. Oxy và tăng lực cạnh S, khiên ở bệ trái cao, điểm hồi trên bệ phải. Không cần kích hoạt các trợ lực để thắng.

## 6. Hình và âm

Giữ [ngôn ngữ vật liệu](../../../../ArtDirection/COghe/STYLE_RULES.md) và HUD của Pet Life. Đọc hướng đi qua bọt, chuyển động xoáy và cửa thu thật. So cảm giác chậm lại khi chạm nước với lúc phóng khỏi mặt nước. Khi thử tay, nghe âm tiếp xúc và xác nhận chốt ở hai phía bệ.

## 7. Độ khó và chi phí

Lời giải đã thử mất 10 cú. Khó ở việc đổi tầng vừa lúc và giữ hướng qua khe. So với C25, người chơi còn phải đọc vùng cá và thời gian thở. Điểm cần đo là lúc cả 32 hạt vào dòng xoáy gần đầu trụ nảy, bọt nước và tín hiệu cá cùng hiện.

## 8. Chơi thử và hồi quy

Thử lại sau cú tạt vào vách phủ trơn, khi đuôi còn trong cửa, lúc hết hơi và lúc có bình oxy. Kiểm tra C25 → C26 → C27, chuyển nền giữa cú và giao diện màn hình dài. [Kết quả đã chạy](../../../../Verification/PetStorm/README.md) tách biệt với danh sách cần thử thêm.

## 9. Hiệu năng thiết bị

Nhịp mô phỏng là điều kiện chạy thử. Cần ghi thời gian khung hình, độ trễ, GC, thời lượng chơi và nhiệt khi đo trên máy thật theo [quy trình](../../../../COGHE_MOBILE_PERFORMANCE.md).

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu 1/25 (hệ Campaign, chỉ số bắt đầu từ 0). Lượt tuyến cũ không dùng số bệ làm tín hiệu chốt. Kiểm tra vé, XP và sao khi tiếp tục, thử lại và chơi lại. Lời giải chỉ nằm trong [chương trình thử trên Mac](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs).
