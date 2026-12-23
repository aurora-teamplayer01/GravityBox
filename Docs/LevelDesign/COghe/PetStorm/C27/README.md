# C27 · Polarity · Hai cực đổi chiều

## 1. Định danh, phạm vi và trạng thái

Storm Lab · 23/12/2026 · Codex · Đang kiểm chứng. ID `coghe.pet.c27`, phòng 27, cảnh `Assets/Playable/COgheSlimeS127.unity` và `Room27.asset`. [Hồ sơ cũ](../../PetFoundry/C27/README.md) để đối chiếu. [Dữ liệu mới](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) được [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs) dựng thành các cơ quan độc lập.

| Mốc | Bằng chứng |
| --- | --- |
| Ý tưởng | Bản vẽ và [luật thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Cùng một kịch bản kéo thả qua được trong Unity Player ở nhịp 30 và 60 Hz |
| Hoàn thiện | Xem [kết quả kiểm thử](../../../../Verification/PetStorm/README.md), cần đánh giá bằng ngón tay trên máy thật |

## 2. Mục tiêu và nhịp chơi

Hai vùng từ trường cùng đổi chiều nhưng luôn ngược nhau. Cú bật đúng từ vách giữa có thể lượn qua vùng hút và dính ngay dưới mái. Người chơi cần tách nhịp từ trường 3,4 giây khỏi nhịp cửa 2,5 giây. Chỉ báo cơ quan cho biết lực tức thời, không đánh dấu đích kế tiếp.

## 3. Bản vẽ, camera và thao tác

![C27 nhìn chính diện](room.svg)

Kích thước 2.480 × 1.780 mm. Khởi đầu trên sàn phải, lỗ E ở vách trái cao 1.219 mm. Tâm hai cực cách nhau 772 mm theo phương ngang. Chốt A gắn ở bụng bệ giữa, ngay trên vùng ảnh hưởng bên trái. B và C ở hai vách đối diện. Chạm kéo ngược rồi thả, giữ bản đồ để xem toàn phòng. Máy quay đi theo cơ thể và dừng khi ngắm, không xoay hộp.

## 4. Tuyến thử và phục hồi

| Thao tác | Tín hiệu | Nếu lỡ đà |
| --- | --- | --- |
| Bật dọc vách phải rồi vượt mép bệ | Chạm C ở độ cao 1.423 mm | Lấy lại độ cao từ mặt bệ phải |
| Nhảy ngang từ trên cao, chạm mép trái bệ giữa, rời mặt laser | Tiếp cận được mặt phải của cột trên cửa | Nếu bị hất lên trên, tìm điểm bám phía cột để đổi góc |
| Căn lúc cực trái hút, bật chếch phải từ cột | Quỹ đạo uốn rồi dính ở chốt A | Bật sớm hoặc quá thấp dễ văng sang vách phải. Chờ lần đổi cực sau |
| Rơi xuống sát cửa, phóng qua khe khi cửa thu | Bên kia là chốt B gần chân tường | Bám mặt an toàn để chờ nếu cửa khép |
| Đổi hướng từ B lên E | Cả ba chốt sáng, cơ thể chui qua lỗ | Khi dính ký sinh, lấy thuốc hoặc chia nhỏ đoạn lấy đà trên vách |

Thử thêm đường thấp qua khe 54,5 mm dưới vách phủ trơn, rồi mượn luồng gió trái thay cho đường dọc vách. Chốt giữ trạng thái, không chọn hộ đường đi. Không có cắt hoặc cửa trung chuyển. Chỉ thắng khi toàn bộ 32 hạt qua E. Laser có thể kết thúc lượt, Retry cho phép thử lại.

## 5. Cơ chế dùng chung

| Bộ phận | Tác động | Trạng thái |
| --- | --- | --- |
| Hai cực | Biên độ danh định ±27 m/s². Bán kính 367 và 376 mm. Lực giảm dần ở tâm và biên, hạn chế nâng khi chuyển động rất chậm | Cùng đổi dấu sau mỗi 1,7 giây. Thử lại đặt lại pha |
| Cửa, gió và mặt nảy | Cửa thu theo chu kỳ riêng, gió trái nâng lên. Gió trên đổi cường độ, không đổi hướng | Cửa tránh đóng xuyên đuôi. Trụ tròn và vách nảy dùng pháp tuyến tại điểm va chạm |
| A, B, C | Bật chốt bằng tiếp xúc trên mặt được đánh dấu | Đủ ba chốt mở E. Một chốt chỉ tính một lần |

Vùng lực và đường ngắm dùng [cùng phép tính](../../../../../Studies/PetLife/Assets/FreeGlassMotion.cs). Quỹ đạo thật phụ thuộc chuyển động tiếp theo của trường. Khiên ở bệ phải, Power ở chân phải, mốc hồi trên bệ trái. Không cần các trợ lực này để qua.

## 6. Phản hồi

Xem [quy tắc hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md). Theo dõi hướng chuyển động trên vòng lực khi đổi cực và độ cong của cú bật. Thử nghe âm khi chạm chốt dưới bệ để phân biệt với chạm mặt laser phía trên.

## 7. Độ khó và chi phí

So với C26, cùng điểm xuất phát và cùng góc có thể cho hai kết quả tùy pha. Trong thử nghiệm tự động, chỉnh góc từ 39° lên 42° ở cú thứ sáu có thể đổi từ bay qua bệ sang chạm chốt. Góc này chỉ là ví dụ tại một điểm bám. Khung hình cần đo là khi thân qua cực, luồng gió trên và chuyển động trụ nảy cùng hiện.

## 8. Chơi thử và hồi quy

Lời giải thử theo thứ tự C → A → B, từ 12 đến 13 cú tùy vị trí dừng sát E. Kiểm tra thêm việc thả khi cực đổi dấu, chạm lặp A, rơi vào cửa lúc khép, chuyển nền khi đang kéo và đường sang C28.

## 9. Hiệu năng trên thiết bị

Kết quả qua màn chưa đo tốc độ thực trên điện thoại. Khi đo cần ghi chi phí trường lực trên 32 hạt, độ trễ, GC và các khung chậm theo [quy trình di động](../../../../COGHE_MOBILE_PERFORMANCE.md).

## 10. Tích hợp, tương thích và nghiệm thu

Vị trí lưu 1/26. Lượt cũ không đổi thứ tự chốt dựa theo số bệ đã đi. Lượt mới lưu trạng thái từng chốt và điểm hồi. Thử lại và nạp lại phải phân biệt, kiểm tra XP chỉ nhận một lần cho mỗi lần thắng. [Kịch bản Mac](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) tách khỏi logic chọn lực.
