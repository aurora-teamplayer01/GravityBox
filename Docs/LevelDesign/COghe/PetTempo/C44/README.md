# C44 · High Window · Cửa sổ trên cao

## 1. Định danh, phạm vi và trạng thái

Tempo Lab · 23/12/2026 · Codex · Đang kiểm chứng. Giữ vị trí 44, ID `coghe.pet.c44`, cảnh `Assets/Playable/COgheSlimeS144.unity` và `Room44.asset`. [Hình học của phòng](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs) dùng bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Sơ đồ bên dưới và [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã nhận thao tác kéo thả, sáng ba chốt và đưa đủ 32 hạt qua lỗ |
| Hình ảnh và nghiệm thu | [Ảnh dọc](../../../../Verification/PetTempo/c44.png) · [Video chơi](../../../../Verification/PetTempo/c44.mp4) · [Kết quả kiểm thử](../../../../Verification/PetTempo/README.md). Cần nhận xét khi chơi tay trên điện thoại |

## 2. Mục tiêu và vị trí

C43 dùng chuyển động tròn để đổi góc nảy. Đến C44, người chơi phải nhận ra một luồng gió đang di chuyển có thể trở thành thang nâng. Tia gió chỉ đưa COghe qua cửa sổ khi thân, khe mở và quạt gặp nhau đúng lúc. Đây là lần tập nhìn đồng thời hướng chuyển động và khoảng mở trước cặp cửa lệch pha ở C45.

## 3. Hình học, camera và thao tác

![C44 nhìn chính diện](room.svg)

Hộp 2.510 × 2.080 mm. Bắt đầu ở sàn trái. Khe dưới vách trơn cao 61 mm, phù hợp cú trượt thấp. Cửa sổ ngang rộng 554 mm ở giữa hai bệ cao 1.132 mm, là lối nối duy nhất giữa hai tầng. E trên vách phải ở cao độ 1.664 mm. Máy quay chính diện theo thân và giữ khung khi ngắm, không xoay hộp. Giữ bản đồ để thấy quỹ đạo cùng các chốt, không hiện mũi tên chỉ cách giải.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Kết quả | Cách sửa |
| --- | --- | --- |
| Bật chếch trái rồi lao trở lại chân tường | A sáng ở vách trái, cao 461 mm | Nếu chưa sáng, leo qua chốt rồi trượt dọc vách |
| Trượt thấp dưới vách trơn, lướt qua laser và nhảy một cung ngắn lên lò xo | Thân bật ngược lên chốt B ở bụng bệ phải | Nếu dính dưới bệ nhưng lệch chốt, trở về sàn cạnh lò xo rồi bớt lực ngang |
| Từ B lao chéo xuống trái, dừng ngay dưới khoảng mở | Có điểm tựa thẳng dưới cửa | Lỡ đà thì trượt lại. Tránh chờ trên laser |
| Khi quạt quét về phải sắp đi qua khe và kim gần tới cung xanh, phóng thẳng lên | Một lần bật đủ xuyên khe và bám trần | Hụt nhịp thì thu về sàn hoặc bám dưới bệ, quan sát chu kỳ sau |
| Rời trần về bên trái và hạ xuống bệ cao | C sáng, lỗ E mở | Nếu hụt bệ, bật từ mặt trên tầng giữa lên lại |
| Chọn lúc đĩa lên cao để trượt qua chân rồi bật lên vách phải | Phải đưa đủ 32 hạt qua lỗ mới thắng | Tránh trượt trở lại lỗ sàn khi cửa còn mở, nảy trúng đĩa thì căn lại từ bệ |

Có thể đảo thứ tự A và B trước khi lên cao. Lối thay thế cần chơi tay thêm. Phòng không có cơ quan cắt hoặc ống chuyển. Bị laser đốt thì chọn Retry sau màn thất bại.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Tác dụng | Phục hồi |
| --- | --- | --- |
| Quạt quét ngang | Trục dịch giữa x = 620 và 1.660 mm, bề rộng gió 363 mm, gia tốc hướng lên tới 20 m/s² | Theo dõi quạt từ sàn, có thể đợi lượt quét tiếp |
| Cửa sổ | Chu kỳ 3,2 giây, mở hết trong 0,69 giây | Nếu đuôi còn ở khe, cửa giữ tại điểm chạm |
| Lò xo bên phải | Lần chạm mặt dài đầu tiên của cú phóng bật lên ít nhất 5,3 m/s | Nếu dừng dưới bệ, bám vách rồi lấy góc mới |
| Đĩa trượt | Đường kính 245 mm, chạy dọc theo x = 1.878 mm trên quãng 420 mm | Vượt ở đầu đối diện hoặc mượn vận tốc đĩa để bật |
| A, B, C | Ba chốt độc lập, không đổi trạng thái khi chạm lại | Mở E khi đủ ba, đặt lại khi bắt đầu lượt mới |

Tăng lực ở sàn trái, khiên ở đáy phải và cờ trên bệ phải. Các trợ lực không thay đổi điều kiện mở cửa.

## 6. Hình và âm

Giữ [ngôn ngữ hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md) của phòng kính. Cánh quạt dịch cùng luồng gió, đầu mũi tên nhỏ ở quạt chỉ chiều quét, các mũi tên trong luồng cho biết hướng nâng. Mặt đồng hồ trên cửa đánh dấu khoảng mở bằng cung xanh ngọc. Đèn ở giữa theo trạng thái thật, chuyển san hô khi sắp khép. Kiểm tra độ rõ của tín hiệu và âm nảy khi cả thân đi qua khe.

## 7. Độ khó và chi phí

Lời giải đã thử dùng 11 cú. Nhịp khó nhất là rời mặt sàn trước khi quạt quét qua đầu. Nhảy sớm quá sẽ hụt lực nâng, muộn quá thì vướng cửa. Đĩa có khoảng hở tối thiểu 140,5 mm khi đi hết quãng. Lỗ cách vùng nút gần nhất 492 mm theo kiểm tra của bộ dựng.

## 8. Chơi thử và hồi quy

Đã qua trên Mac ở cả nhịp mô phỏng 30 và 60 với thử lại, kể cả lượt không dùng trợ lực. Đã kiểm tra khung dọc có hoạt ảnh hướng quét và trạng thái cửa. Cần thử tay khi giữ ngắm qua một lần đổi hướng, rơi trở lại tầng dưới, đuôi ở khe lúc cửa rút và tiếp tục từ điểm hồi.

## 9. Hiệu năng thiết bị

Đo khi cửa, quạt quét ngang, laser và đĩa di chuyển cùng lọt vào khung máy quay. Nhịp mô phỏng trên Mac không thể thay thế số đo thực tế về thời gian khung hình, GC và nhiệt trên iPhone. Đối chiếu với [quy trình đo](../../../../COGHE_MOBILE_PERFORMANCE.md) và [bản kiểm thử](../../../../Verification/PetTempo/README.md).

## 10. Tích hợp và nghiệm thu

Giữ chỉ số lưu 1/43 trong Campaign, tính từ 0. Kiểm tra vào từ C43, mở C45, tiếp tục lượt cũ, thưởng sao và XP chơi lại. [Đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trong bản kiểm thử trên máy tính. Cú ném của người chơi không bị khóa theo vị trí hay thứ tự chốt.
