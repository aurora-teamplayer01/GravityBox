# C37 · Switchback · Bẻ lái qua kính

> Hồ sơ này mô tả phòng Flux rộng 2,71 m. Bản Campaign 50 màn đã mở rộng phòng về bên trái thành 5,05 m. Xem [bản đồ hiện tại](../../../../Verification/PetExpedition/review.html#c37) và [cách kích chốt C](../../../../Verification/PetExpedition/C37.md).

## 1. Định danh, phạm vi và trạng thái

Flux Lab · 23/12/2026 · Codex · Đang kiểm chứng. Campaign 37/40, ID `coghe.pet.c37`. [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) dựng `Assets/Playable/COgheSlimeS137.unity` và `Room37.asset` từ [bố trí mới](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs). Giữ [hồ sơ Reverse Flow](../../PetMagnet/C37/README.md) để đối chiếu.

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | [Bản vẽ](room.svg), [luật thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) và các tuyến bên dưới |
| Chơi được | Unity Player trên Mac, cùng chuỗi kéo thả ở nhịp mô phỏng 30 và 60 Hz, đã thử Retry |
| Hoàn thiện và nghiệm thu | Đối chiếu [nhật ký kiểm chứng](../../../../Verification/PetFlux/README.md) về thiết bị, lưu và hồi quy. Cảm giác ngắm bằng tay cần thử thêm |

## 2. Mục tiêu và nhịp chơi

Sau C36, người chơi có thể chọn đi thấp theo đường ray đổi chiều hoặc phá tấm kính để mở đường ngang. Cú đâm lần hai xuyên vách và lướt qua cột gió có thể đưa COghe đến sát chốt dưới bụng bệ bên kia trong một nhịp. Ba chốt giữ trạng thái riêng, chạm theo thứ tự tùy ý. Không chỉ từng cú bật.

## 3. Bản vẽ, camera và thao tác

![C37 nhìn chính diện](room.svg)

Hộp rộng 2.710 mm, cao 1.940 mm. Xuất phát từ sàn phải tại x = 2.538 mm, lỗ E ở vách trái cao 391 mm. Từ sàn tới chân vách trơn dưới kính vỡ có khe 50 mm. Bên trái còn 132,5 mm giữa vách và đầu bệ C để đổi hướng. Máy quay theo thân, giữ bản đồ để xem toàn phòng. Kéo ngược hướng phóng rồi thả, giữ thao tác cũ khi bám ngược.

## 4. Tuyến thử và phục hồi

| Thao tác | Tín hiệu | Nếu lỡ đà |
| --- | --- | --- |
| Từ sàn bật dọc vách phải qua mép bệ | Chốt B sáng ở cao độ 1.355 mm | Bám lại mặt bên rồi lấy đà |
| Từ phía trên B, phóng sang trái hơi chúc xuống | Hạ trên A ở mặt bệ giữa, cao 646 mm | Nếu lọt xuống dưới, chờ cửa co và xem hướng ray trước khi trượt |
| Đánh chếch lên trái vào kính, đáp lại A rồi đánh lần hai | Kính nứt, sau đó vỡ. Gió nâng thân qua khoang trái | Nếu chạm phần trơn, trở lên mặt A. Khi kính đã vỡ, khe ngang vẫn mở |
| Đổi hướng từ vách trái, lướt sát dưới bệ | C ở mặt dưới sáng, E mở | Nếu chạm cạnh bệ, giảm độ cao điểm phóng. Tận dụng lò xo để trở lại từ sàn |
| Phóng chéo xuống trái từ C | Toàn bộ 32 hạt thoát qua E | Nếu hụt, bám vách rồi chỉnh góc mới |

Đường thấp cần thử thêm độc lập. Cửa và ray không cùng nhịp. Hai vùng laser ở sàn không thích hợp để đợi. Khi thua, Retry đặt lại cơ quan. Không có bước tách cơ thể hay ống trung chuyển.

## 5. Cơ chế dùng chung

| Bộ phận | Tác động |
| --- | --- |
| Ray dưới và cửa | Tốc độ đích đạt ±4,8 m/s theo chu kỳ 3,6 giây. Cửa thu theo nhịp 2,5 giây và giữ khoảng trống khi đuôi còn trong khe |
| Ray trên và cực từ | Ray chúc xuống phải 12°, tốc độ đích 4,9 m/s. Cực từ bên phải đổi chiều mỗi 1,8 giây |
| Vách, gió và lò xo | Hai va chạm đủ mạnh hoặc một lần với Power phá vách. Gió nâng 17 m/s². Lò xo cấp lực một lần cho mỗi cú thả. Trống gần đó kéo theo chiều kim đồng hồ |

[Mô phỏng lực](../../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) áp dụng theo từng vùng tiếp xúc, giữ vận tốc tương đối giữa các hạt. Power ở sàn phải, khiên trên bệ phải, mốc hồi trên mặt bệ C. Có thể hoàn thành mà không nhận trợ lực.

## 6. Phản hồi

Đọc chiều sáng của ray và độ mở cửa trước khi lao vào. Kiểm tra vết nứt còn nhìn rõ khi gió và mảnh kính cùng xuất hiện. Đối chiếu [phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) và âm thanh riêng của từng lần va kính, bật chốt và mở E.

## 7. Độ khó và chi phí

Cái khó là chọn thời điểm và độ cao khi đổi hướng dưới bệ C. Ở một lần thử, bật từ vách ở cao độ khoảng 735 mm đã chạm chốt. Chệch lên 40 mm với cùng hướng phóng lại đập cạnh bệ. Mặt trên dành cho mốc hồi, chạm vào đó không thay thế C.

## 8. Chơi thử và hồi quy

Tuyến B → A → C → E đã qua sau 8 lần thả, gồm hai lần đánh kính ở góc 145° rồi 144° từ trục ngang hướng phải. [Bài thử](../../../../../Studies/PetLife/Assets/LifeGlassControls.cs) kiểm tra thử lại trên cùng lượt. Đã kiểm tra cả hình dọc 430 × 932 khi COghe vừa phá kính.

Rủi ro cần thử lại bằng tay khi ngắm ngay sau một cú hụt. Trong một lượt thử góc đánh kính 135° ở khung ngang 640 × 480, COghe va mép bệ, nảy trở lại rồi xuống sát mép dưới trong lúc kéo. Tâm còn ở 4% chiều cao, vượt biên an toàn 5% của phép thử. Chưa thấy lại trong các lượt qua phòng ở góc 145°.

## 9. Hiệu năng trên thiết bị

Nhịp phát lại trên Mac không đo FPS iPhone. Đo riêng lúc vỡ kính cạnh luồng gió, mảnh vụn qua trống và hai ray cùng hiện. Ghi thời gian vật lý, khung chậm và GC theo [quy trình mobile](../../../../COGHE_MOBILE_PERFORMANCE.md).

## 10. Tích hợp, tương thích và nghiệm thu

Vị trí lưu 1/36. Kiểm tra nạp lại mặt nạ chốt, mốc hồi và số lần chạm kính. Lượt hợp lệ đầu tiên mở C38 và nhận 3.396 XP, chơi lại 1.132 XP theo [bảng thưởng](../../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs). Kiểm tra không cấp hai lần khi quay lại từ nền. Bản thử mở sẵn tất cả phòng không dùng làm bằng chứng nhận XP.
