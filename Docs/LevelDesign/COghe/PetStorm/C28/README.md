# C28 · Bank Run · Đường băng và giếng nảy

## 1. Định danh, phạm vi và trạng thái

Storm Lab · 23/12/2026 · Codex · Đang kiểm chứng. ID `coghe.pet.c28`, phòng 28, cảnh `Assets/Playable/COgheSlimeS128.unity`, `Room28.asset`. [Thiết kế trước](../../PetFoundry/C28/README.md) lưu riêng. [Sơ đồ cơ quan](../../../../../Studies/PetLife/Assets/Editor/StormPlan.cs) được [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs) dựng khi build.

| Mốc | Bằng chứng |
| --- | --- |
| Bản vẽ | Sơ đồ bên dưới, theo [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Ba chốt và cửa qua bằng 13 cú ở nhịp 30 và 60 Hz trên Mac |
| Đánh giá | [Biên bản kiểm tra](../../../../Verification/PetStorm/README.md), cần thêm phản hồi về cảm giác chơi tay |

## 2. Mục tiêu và vị trí

Lặp lại bài học giữ thân thấp của C21 và đổi hướng theo mặt tròn của C22. Ở đây phải xác định đường về trước khi tăng tốc. Một phương án là lấy chốt phía trái trước khi phá kính, rồi kết thúc bằng cú bay từ sàn lên cửa trần gần hai mét. Đi sai mép trụ nảy sẽ đổi hướng cả quỹ đạo.

## 3. Bản vẽ và điều khiển

![C28 nhìn chính diện](room.svg)

Hộp 2.560 × 1.880 mm. Băng tải bắt đầu sát bệ S ở cao độ 292 mm và chạy 720 mm. Hai khe phủ trơn bên trên chỉ cao 54 và 54,5 mm. Thân hạt phải ép dẹt để đi qua. A và B nằm dưới bệ, C trên tường trái. Lỗ E ở trần, x = 1.684 mm. Không đổi kiểu kéo thả. Hộp đứng yên, máy quay theo thân, khóa khung lúc kéo. Giữ bản đồ nếu cần xem các điểm khuất.

## 4. Lời giải gợi ý và cách phục hồi

| Lệnh | Kết quả | Nếu lỡ nhịp |
| --- | --- | --- |
| Từ S bật lên tường trái, nhảy sang đỉnh vách phủ trơn rồi bật lên bụng bệ | B sáng sau cú bật ngắn | Nếu đã trượt qua mép, bám lại tường hoặc lên từ cạnh trái |
| Trở ra trái, bật dọc tường qua C rồi rơi xuống S | Chốt C ở phía dưới đường gió trên | Bám lại vách, đừng cố kéo trên không |
| Phóng gần ngang qua hai khe, giữ hướng sang phải | Kính nứt ở lần chạm đủ lực đầu, vỡ ở lần thứ hai. Có Power, một cú mạnh có thể phá ngay | Nếu thiếu đà, lấy lại điểm tựa ở sàn |
| Trườn dưới trụ thấp rồi bật thẳng lên | Chạm đúng mặt dưới của bệ phải để mở A | Nếu chạm mặt trên sẽ gặp khiên. Hạ xuống rồi thử lại |
| Rời A xuống bên trái, bám sàn giữa hai trụ, bật chếch trái gần thẳng đứng | Cột gió đưa thân sát mép trụ giữa lên tới E | Nếu bị nảy ngược, thử xuất phát cách xa trụ hơn. Không dừng lâu trên laser |

Có thể thử đường cao qua cửa nhịp để đổi bên trước khi phá kính. Cả ba chốt độc lập. Không có cơ quan cắt hoặc cổng chuyển. Cần đủ 32 hạt qua lỗ cuối mới thắng. Retry khi laser gây thất bại.

## 5. Cơ quan và luật trạng thái

| Nhóm | Tác động | Hồi phục |
| --- | --- | --- |
| Băng tải, khe và kính | Mặt trên kéo theo chiều phải về vận tốc 3,55 m/s, giới hạn gia tốc tiếp xúc. Tấm giòn ghi trạng thái nguyên, nứt hoặc vỡ | Rời mặt băng sẽ hết kéo, khởi đầu lượt mới phục hồi kính |
| Giếng gió và trụ | Luồng nâng dọc 1.397 mm. Ba trụ tròn cùng hai vách nảy nghiêng trả lực theo pháp tuyến | Tìm lại chân giếng, đổi góc vào |
| Ba khóa | Dưới bệ phải, dưới bệ trái, trên tường trái | Chạm lặp không tắt khóa. Đủ ba mới mở E |

Power ở đầu băng, khiên ở bệ phải, mốc hồi ở bệ trái cao. Ký sinh ở sàn làm giảm sức bật. Có thể dùng thuốc trên đường. Không cần kích hoạt bất kỳ booster nào để hoàn thành.

## 6. Hình ảnh và âm thanh

Theo [quy tắc hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md). Dải chuyển động trên băng phải cho thấy chiều lực và mép chui. Sóng chạm trụ xuất hiện tại vị trí thực, độc lập với hiệu ứng kính vỡ. Khi thử tay, kiểm tra xem còn đọc được quỹ đạo khi nhiều va chạm vang liên tiếp.

## 7. Độ khó và chi phí

C27 đòi đọc pha, C28 thêm lựa chọn giữa đường thấp và cao. Chọn hướng ở mặt dưới A tác động trực tiếp đến lần bật cuối. Bài thử 13 cú là một phương án. Cần đo các đoạn ép qua khe, kính vỡ và chuỗi va trụ khi camera chuyển từ sàn lên trần.

## 8. Thử và hồi quy

Kịch bản Mac đã thử theo B → C → A, bao gồm lần khởi động lại sau chốt đầu. Cần thử tay nhánh cao, kéo ngược trên băng, lần trượt qua chân vách giòn và va vào cả hai phía của trụ tròn. Kiểm tra chuyển C27 → C28 → C29 và ứng dụng vào nền khi đang kéo.

## 9. Hiệu năng trên thiết bị

Ghi riêng chi phí vật lý, CPU/GPU, bộ nhớ, GC và thời gian khung chậm khi đo trên máy thật theo [quy trình di động](../../../../COGHE_MOBILE_PERFORMANCE.md). Không suy ra FPS iPhone từ thời gian mô phỏng trên Mac.

## 10. Tích hợp và nghiệm thu

Vị trí lưu 1/27. Duy trì tiến độ phòng và vé cũ. Khi tải lại, phân biệt số bệ của tuyến lịch sử với trạng thái chốt, tấm kính và mốc hồi của tuyến mới. Lượt chơi lại không được cấp thưởng hai lần. [Dữ liệu thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng ở bản Mac.
