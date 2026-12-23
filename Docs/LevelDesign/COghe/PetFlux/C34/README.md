# C34 · Soft Landing · Hãm đà giữa không trung

## 1. Định danh, phạm vi và trạng thái

Flux Lab · 23/12/2026 · Codex · Đang kiểm chứng. Giữ vị trí 34, ID `coghe.pet.c34`, cảnh `Assets/Playable/COgheSlimeS134.unity` và `Room34.asset`. [Hình học của phòng](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) dùng bộ dựng [FreePlan](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Bằng chứng |
| --- | --- |
| Thiết kế | Sơ đồ bên dưới và [quy tắc thiết kế](../../../../COGHE_LEVEL_DESIGN_RULES.md) |
| Chơi được | Unity Player trên Mac đã nhận thao tác kéo thả, sáng ba chốt và đưa đủ 32 hạt qua lỗ |
| Hình ảnh và nghiệm thu | [Kết quả kiểm thử](../../../../Verification/PetFlux/README.md). Cần nhận xét khi chơi tay trên điện thoại |

## 2. Mục tiêu và vị trí

C33 dạy cách lấy đà theo ray. Ở đây lối ra nằm ngay dưới người chơi, nhưng hai chốt cao ở hai mặt khác nhau và một chốt thấp nằm phía xa. Khoảnh khắc chính là lúc COghe được phóng xuyên phòng, giảm tốc trong gel rồi bật từ tường về đúng mặt chốt. Sau đó cần dùng lò xo và vách kính để đảo hướng, chuẩn bị cho chuỗi bật của C35.

## 3. Hình học, camera và thao tác

![C34 nhìn chính diện](room.svg)

Hộp 2.540 × 1.910 mm. Bệ S cao 1.255 mm hướng sang phải, lỗ E trên sàn ở x = 538 mm. Bệ giữa có mặt dưới ở 803 mm. Vách kính rộng 59 mm bên dưới chừa khe sát sàn cao 48 mm. Người chơi có thể ép mình luồn qua khe hoặc leo trên vách. Kéo thả như C11, không xoay hộp. Góc nhìn chính diện theo thân, giữ khung khi ngắm. Giữ bản đồ để xem các chốt, không có mũi tên chỉ từng bước.

## 4. Lời giải mẫu và sửa sai

| Thao tác | Kết quả | Cách sửa |
| --- | --- | --- |
| Phóng ngang từ S qua ray và gel, bật ngược trở lại từ vách phải | Chốt A sáng ở mặt trên bệ phải | Nếu rơi sớm, dùng lò xo dưới bệ để lấy lại độ cao |
| Bật qua mép phải, trượt thẳng xuống dọc kính | C sáng trên vách ngay cạnh lò xo | Nếu đến từ phía dưới, leo dọc tường lên chốt |
| Phóng vào đầu lò xo để lấy lại độ cao. Bật trái qua khoảng trống khi trở lại vách | Vượt cửa xuống khoảng giữa cửa và trụ kính | Nếu hụt, rời laser và chờ lần cửa thu kế tiếp |
| Bám cạnh phải trụ kính rồi phóng chếch lên trái | B sáng ở mặt dưới và mở E | Nếu bám sai mặt trên, vòng qua đầu bệ rồi lấy góc lại từ trụ |
| Chúi xuống bên trái trụ và trượt ngang về E | Thoát khi đủ 32 hạt qua lỗ | Nếu lướt quá xa, giảm lực để quay về miệng |

Người chơi cũng có thể thử đường vòng bên trái qua quạt, lấy B trước A. Lộ trình này cần kiểm chứng thêm. Không có cắt hoặc ống chuyển. Nếu bị laser đốt, chọn Retry để bắt đầu lượt mới.

## 5. Cơ quan, trạng thái và liên kết

| Bộ phận | Tác dụng | Phục hồi |
| --- | --- | --- |
| Ray và gel | Ray cao 225 mm tăng tốc sang phải, hướng tới 4,7 m/s. Gel rộng 536 mm hãm cả hai trục | Qua mép gel sẽ hết lực hãm, có thể quay lại từ vách phải |
| Lò xo và trống | Mặt dài lò xo nghiêng 4°, lực bật hướng ra đạt tối thiểu 5,2 m/s ở lần chạm đầu trong cú. Trống trái quay thuận chiều kim đồng hồ | Lấy lại lực bật bằng cú phóng mới, có thể chọn đường qua trụ nảy bên phải |
| Cửa x = 1.507 mm | Chu kỳ 2,5 giây. Rút lên sát đỉnh cao 264 mm | Canh cửa thu hoặc nhảy qua đỉnh |
| A, B, C | Ba chốt mở E, chạm lại không đổi trạng thái | Bắt đầu lượt mới thì đặt lại chốt |

Tăng lực ở S, khiên trên bệ giữa, cờ gần E. Trợ lực là tùy chọn, không mở chốt hộ người chơi.

## 6. Hình và âm

Giữ [ngôn ngữ hình ảnh](../../../../ArtDirection/COghe/STYLE_RULES.md) của phòng kính. Ray tăng tốc có cặp mũi tên xanh, khối gel hổ phách chứa bọt nhỏ. Cạnh trụ giữa là kính bám. Kiểm tra tín hiệu âm khi bật khỏi lò xo và nhịp xác nhận chốt trên vách.

## 7. Độ khó và chi phí

Lời giải trên Mac dùng 10 cú. Trong nguyên mẫu đầu, lớp trơn trên trụ khiến chốt B cao hơn tầm bật từ sàn. Đổi sang kính bám cho phép người chơi tự tạo điểm tựa, vẫn giữ được khe luồn và đường vòng. Cú cuối cần bớt lực để không trượt quá miệng.

## 8. Chơi thử và hồi quy

Đã kiểm chứng sau khi đổi vật liệu trụ ở nhịp mô phỏng 30 và 60, có thử lại, cả lượt không dùng trợ lực. Thử tay thêm lúc chạm mép gel, hụt góc lò xo, chui dưới trụ, rời bệ laser, mở bản đồ và chuyển ứng dụng giữa cú phóng.

## 9. Hiệu năng thiết bị

Đo đoạn camera lướt theo ray vào gel và chuỗi va chạm ở đáy phòng. Nhịp mô phỏng trên Mac không thể thay thế số đo thực tế về thời gian khung hình, GC và nhiệt trên iPhone. Đối chiếu với [quy trình đo](../../../../COGHE_MOBILE_PERFORMANCE.md) và [bản kiểm thử](../../../../Verification/PetFlux/README.md).

## 10. Tích hợp và nghiệm thu

Giữ chỉ số lưu 1/33 trong Campaign, tính từ 0. Kiểm tra vào từ C33, mở C35, tiếp tục lượt cũ, thưởng sao và XP chơi lại. [Đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trong bản kiểm thử trên máy tính. Cú ném của người chơi không bị khóa theo vị trí hay thứ tự chốt.
