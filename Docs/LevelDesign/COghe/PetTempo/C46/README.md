# C46 · Tide Lock · Cửa đáy

## 1. Định danh, phạm vi và trạng thái

Tempo Lab · 23/12/2026 · Codex · Đang kiểm chứng. Giữ vị trí 46, ID `coghe.pet.c46`, cảnh `Assets/Playable/COgheSlimeS146.unity` và `Room46.asset`. [Hình học của phòng](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs) dùng bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Sơ đồ bên dưới và [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã nhận thao tác kéo thả, sáng ba chốt và đưa đủ 32 hạt qua lỗ |
| Hình ảnh và nghiệm thu | [Ảnh dọc](../../../../Verification/PetTempo/c46.png) · [Video chơi](../../../../Verification/PetTempo/c46.mp4) · [Kết quả kiểm thử](../../../../Verification/PetTempo/README.md). Cần nhận xét khi chơi tay trên điện thoại |

## 2. Mục tiêu và vị trí

Khác với đường lướt trên sàn khô ở C45, ở đây tốc độ thay đổi khi lặn và khi rời nước. Khi cửa đáy mở, dòng nước có thể đẩy cả thân qua chân vách rồi cuốn COghe trôi quá chốt dưới sàn. Canh lúc đĩa nảy đi lên để tránh nó, rồi đổi từ dòng nước dựng đứng sang luồng gió để vọt lên tầng trên.

## 3. Hình học, camera và thao tác

![C46 nhìn chính diện](room.svg)

Hộp 2.710 × 1.910 mm. Mặt nước ở cao độ 417 mm, S cao 578 mm bên trái, E trên trần tại x = 2.350 mm. Vách đứng ở x = 1.080 mm kéo từ mặt nước lên tận trần. Chỉ có lối sang ở dưới nước qua cửa thu cao 418 mm. Kéo thả cùng một ngón trong nước và trên không, khung hình chính diện theo COghe, giữ yên khi ngắm. Giữ bản đồ để xem hai khoang và các chốt.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Kết quả | Cách sửa |
| --- | --- | --- |
| Lướt khỏi mép S, lặn sát đáy rồi bật chếch trái về dưới bệ | Có điểm tựa trên sàn trái | Nếu quá xa hoặc lỡ sang khoang phải, đợi chu kỳ cửa kế và lấy hơi ở túi khí |
| Từ gần góc đáy bật chếch lên phải vào bụng bệ | A sáng ở y = 536 mm | Nếu thiếu độ cao, chọn điểm bật ngay dưới chốt và giảm lực ngang |
| Lao chếch xuống phải tới túi khí, đợi kim gần tới cung xanh rồi lướt thấp qua cửa | Dòng đáy đưa COghe qua lối ngập và làm sáng B | Nếu trôi quá chốt, chờ đĩa đi lên rồi quay lại bằng cú hất nhẹ |
| Tạt qua đáy dưới đĩa và bật chéo theo cột nước lên bệ có cờ | Luồng gió tiếp tục nâng cơ thể khi rời mặt nước | Không dừng ở đàn cá. Nếu bật sớm vướng đĩa, lấy hơi tại B rồi căn lại |
| Bật lên vách phải từ bệ, vượt chốt C rồi leo lên trên vách nảy | C sáng ở 1.080 mm, E mở | Nếu dính ký sinh, tầm nhảy giảm. Có thể lấy viên thuốc trên cao |
| Phóng chéo lên trái về cửa trên trần | Đủ cả 32 hạt ra ngoài mới thắng | Nếu trượt về phía giữa, dùng cột nước để lên lại mà không phải mở chốt lần nữa |

Có thể thử chuyển từ cột gió thẳng lên E sau khi đã lấy C. Đường thay thế này cần kiểm chứng thêm. Không có cơ quan tách hoặc ống chuyển. Nếu hết hơi, dính laser hoặc bị cá cắn, chọn Retry khi bảng kết quả hiện ra.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Tác dụng | Phục hồi |
| --- | --- | --- |
| Cửa đáy | Tâm x = 1.080 mm, mở hết trong 0,61 giây mỗi chu kỳ 2,5 giây | Nếu hụt, túi khí ở x = 764 mm cho phép lấy hơi |
| Dòng ngang | Đẩy sang phải với gia tốc 8 m/s², nâng nhẹ 1 m/s² | Có thể hãm lại trước túi khí trên B |
| Đĩa trượt | Đường kính 231 mm, tâm cao từ 259 đến 989 mm | Khi đĩa hạ thấp hãy chờ ở túi khí hoặc đi sát đáy |
| Cột nước và gió | Cùng trục x = 2.134 mm, gia tốc hướng lên 16 m/s² | Hụt bệ phải thì quay vào cột để lấy lại độ cao |
| A, B, C | Chốt dưới bệ S, đáy và vách phải cùng mở E | Giữ tín hiệu khi đổi khoang, xóa khi thử lại |

Oxy và tăng lực ở bệ xuất phát, khiên và laser trên bệ cao giữa, cờ trên bệ phải. Viên thuốc ở tầng trên giúp loại ký sinh. Luôn có thể đợi ngoài vùng cá.

## 6. Hình và âm

Theo [quy tắc hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md), hướng bọt và vệt gió cho biết chỗ chuyển môi trường. Đĩa trượt có viền xanh lá để nhận ra bề mặt nảy, lõi xanh lam chỉ chiều chuyển động. Hai túi khí cần đọc rõ khi COghe đang bám đáy. Kiểm tra âm chạm nước, âm bật khỏi đĩa và cảnh báo cá.

## 7. Độ khó và chi phí

Lời giải đã thử trên Mac dùng 11 cú. Khó nhất là chờ cửa khi oxy đang giảm và đón đúng dòng đẩy lúc đĩa đi lên. Ký sinh làm cú cuối từ vách phải ngắn hơn. Đã dịch E từ x = 2.210 tới 2.350 mm để người chơi còn đủ tầm với từ vách. Hành trình đĩa có khoảng hở tối thiểu 141,4 mm. Lỗ cách vùng nút gần nhất 713,5 mm theo bộ dựng.

## 8. Chơi thử và hồi quy

Đã qua trên Mac ở cả nhịp mô phỏng 30 và 60 với thử lại, kể cả lượt không dùng trợ lực. Kiểm tra lại khi trượt khỏi trần, rơi vào nước, nửa thân ở cửa sắp đóng, hết hơi, cá cắn, đổi ứng dụng và tiếp tục từ cờ trên bệ phải. Theo dõi cả 32 hạt trong lần rơi lại xuống đáy.

## 9. Hiệu năng thiết bị

Đo lúc đĩa đổi hướng bên cạnh đàn cá, bọt khí và quạt, rồi đo lúc thân rơi từ trần xuyên qua mặt nước. Nhịp mô phỏng trên Mac không thể thay thế số đo thực tế về thời gian khung hình, GC và nhiệt trên iPhone. Đối chiếu với [quy trình đo](../../../../COGHE_MOBILE_PERFORMANCE.md) và [bản kiểm thử](../../../../Verification/PetTempo/README.md).

## 10. Tích hợp và nghiệm thu

Giữ chỉ số lưu 1/45 trong Campaign, tính từ 0. Kiểm tra vào từ C45, mở C47, tiếp tục lượt cũ, thưởng sao và XP chơi lại. [Đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trong bản kiểm thử trên máy tính. Cú ném của người chơi không bị khóa theo vị trí hay thứ tự chốt.
