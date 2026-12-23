# C35 · Double Take · Cú bật hai tầng

## 1. Định danh, phạm vi và trạng thái

Flux Lab · 23/12/2026 · Codex · Đang kiểm chứng. Giữ vị trí 35, ID `coghe.pet.c35`, cảnh `Assets/Playable/COgheSlimeS135.unity` và `Room35.asset`. [Hình học của phòng](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) dùng bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Sơ đồ bên dưới và [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã nhận thao tác kéo thả, sáng ba chốt và đưa đủ 32 hạt qua lỗ |
| Hình ảnh và nghiệm thu | [Kết quả kiểm thử](../../../../Verification/PetFlux/README.md). Cần nhận xét khi chơi tay trên điện thoại |

## 2. Mục tiêu và vị trí

Sau vùng gel hãm đà của C34, người chơi cần chủ động truyền đà. Một cú rời mặt dưới bệ có thể bật qua lò xo, sượt trống xoay rồi được hứng lại ở tầng thấp. Bài toán tiếp theo là chọn góc vào quạt để vọt lên trần. C36 sẽ thay lực bật bằng ray dưới nước và dòng ngược.

## 3. Hình học, camera và thao tác

![C35 nhìn chính diện](room.svg)

Hộp 2.630 × 1.980 mm. Bệ xuất phát S cao 705 mm, lỗ E trên trần tại x = 664 mm. Vách trơn ở x = 2.035 mm chừa 53 mm sát sàn, đủ để ép cơ thể qua. Máy quay chính diện theo thân, không xoay hộp. Giữ bản đồ để quan sát tầng trên. Không hiển thị đường nhảy mẫu. Kéo thả theo cùng quy tắc trên sàn, vách và mặt dưới bệ.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Kết quả | Cách sửa |
| --- | --- | --- |
| Phóng chếch phải lên vách, trả sang trái về đầu băng tải | B sáng ở vách phải | Nếu bị ký sinh, viên thuốc nằm trên cao bên trái trống |
| Chúi xuống rồi trượt qua khe ở chân vách trơn, bật dọc tường và hất về trái | A sáng ở bụng bệ S | Nếu hụt, bám vách và bật lại. Không cần lấy B lần nữa |
| Từ A, lao sang trái hơi chếch xuống nhắm mặt lò xo giữa | Có thể bật liên tiếp năm lần, trở về tầng thấp | Nếu bị hất sang phải hãy rời đoạn laser, lấy góc khác từ sàn |
| Bật chéo vào lò xo trái, bám vách rồi kéo xuống | C sáng khi thân vượt qua chốt ở cao độ 531 mm | Nếu qua phía trên, phóng dọc tường xuống rồi leo lại |
| Lấy độ cao bên trái, nhắm mép quạt để lao tới trần | E đã mở, đủ 32 hạt qua miệng mới thắng | Nếu trượt lên trần quá sớm, bám lại tường bên trái rồi bớt góc |

Người chơi cũng có thể thử tận dụng băng tải trái để luồn qua cổng trước khi xuống tầng thấp. Đường vòng này chưa kiểm chứng độc lập. Không có cơ quan tách hoặc ống chuyển. Nếu laser kích hoạt, dùng Retry sau màn thất bại.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Tác dụng | Cách sử dụng |
| --- | --- | --- |
| Hai lò xo nghiêng +4° và −5° | Mặt dài đẩy lần đầu ở mỗi cú phóng với tốc độ tối thiểu lần lượt 5,15 và 5,1 m/s | Dùng góc tới để chọn phía bật ra |
| Trống xoay và vách nảy | Vành trống quay ngược chiều kim đồng hồ, tốc độ tiếp tuyến 4,1 m/s. Vách nghiêng −14° | Chạm mép trống để đổi hướng. Vách nảy đẩy thân ra khỏi góc kẹt |
| Cửa trượt, băng tải và quạt | Cửa chu kỳ 2,5 giây, băng tải chạy sang trái, quạt đẩy lên | Chờ cửa từ bệ hoặc đi vòng dưới cửa |
| A, B, C | Ba tín hiệu độc lập cùng mở E | Chốt sáng vẫn giữ nguyên khi chạm lại, xóa khi bắt đầu lượt mới |

Tăng lực ở S, khiên trên bệ cao bên phải, cờ ở bệ trái. Đã thử trọn đường không dùng trợ lực.

## 6. Hình và âm

Giữ [ngôn ngữ vật liệu](../../../../ArtDirection/COghe/STYLE_RULES.md). Lò xo là đường gấp khúc xanh sáng có độ nén, trống có mũi tên cam chạy quanh vành. Khi hết xung trong cú hiện tại, dấu truyền lực mờ đi. Kiểm tra chuỗi âm va chạm dồn nhanh và dấu chốt ở mặt dưới bệ.

## 7. Độ khó và chi phí

Đường thử dùng 13 cú, có một chuỗi năm lần bật. Độ cao lúc rời tường trái ảnh hưởng rõ rệt đến góc phóng cuối. Trong lượt thử, chênh khoảng 50 mm đã có thể làm cú ném chạm trần trước miệng. Không bắt buộc đạt chuỗi bật để thắng.

## 8. Chơi thử và hồi quy

Đã qua ở cả nhịp 30 và 60 trên Mac. Các lượt lặp có thể lệch sau va chạm liên tiếp, cần thử tay khả năng sửa sai ở chân trái và trần. Thử thêm khi trượt hụt khe, đổi ứng dụng lúc đang kéo, rời băng tải đúng lúc cửa khép và bật từ mép ngắn lò xo.

## 9. Hiệu năng thiết bị

Đo đoạn năm va chạm liên tiếp và lúc cổng, trống, quạt, sao cùng nằm trong khung hình. Nhịp mô phỏng trên Mac không thể thay thế số đo thực tế về thời gian khung hình, GC và nhiệt trên iPhone. Đối chiếu với [quy trình đo](../../../../COGHE_MOBILE_PERFORMANCE.md) và [bản kiểm thử](../../../../Verification/PetFlux/README.md).

## 10. Tích hợp và nghiệm thu

Giữ chỉ số lưu 1/34 trong Campaign, tính từ 0. Kiểm tra vào từ C34, mở C36, tiếp tục lượt cũ, thưởng sao và XP chơi lại. [Đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trong bản kiểm thử trên máy tính. Cú ném của người chơi không bị khóa theo vị trí hay thứ tự chốt.
