# COghe Pet Life · Storm Lab · C21–C30

> Xem [phụ lục phòng mở rộng](../PetExpedition/README.md) và [bản đồ hiện tại](../../../Verification/PetExpedition/review.html#c30) cho bố cục mới. Phần dưới lưu lại bản gốc.

**Thiết kế ngày 23/12/2026.** Sau [mười phòng tự tìm đường](../PetFreeGlass/README.md), người chơi đã biết bám dưới bệ, lướt qua khe và dùng gió đổi hướng. Chương này tập trung vào một câu hỏi khó hơn. Nếu muốn đáp đúng chỗ sau hai hoặc ba lần đổi hướng, phải thả từ đâu và lúc nào?

Giữ số phòng, vé, mức thưởng và tiến độ trong Pet Life. [Hồ sơ PetFoundry trước đây](../PetFoundry/README.md) lưu để so sánh. C01–C10 vẫn dạy thao tác cơ bản. [C31 · Pole Position](../PetMagnet/C31/README.md) mở đầu chương kế tiếp. Đây là nhánh Pet Life, độc lập với 65 màn Spatial của bản phát hành.

## Mười tình huống cần khám phá

| Phòng | Quyết định khó nhất | Khoảnh khắc người chơi có thể tạo ra |
| --- | --- | --- |
| [C21 · Slipstream](C21/README.md) | Để thân lướt ngang hay tung người lên trước lá trơn? | Ép dẹt qua hai khe trong một cú thả, bám ngược rồi mượn gió quay về. |
| [C22 · Pinwheel](C22/README.md) | Va ở rìa trống hay đi vòng ngoài giếng gió? | Nảy liên tiếp qua các mặt tròn để lên tầng cao. |
| [C23 · Gravity Hook](C23/README.md) | Dùng cực đẩy để bám gầm hay xuyên qua tấm giòn bên dưới? | Lượn trên vách theo đường cong của trường lực. |
| [C24 · Whirlpool](C24/README.md) | Vào bên nào của xoáy để chạm đáy và còn đủ hơi? | Lặn xuyên khe dưới nước, ngoi lên ngay cạnh trống nảy. |
| [C25 · Counterflow](C25/README.md) | Phóng khi nào để vừa qua cửa vừa còn đà đập tường? | Đảo chiều bằng băng trên cao để quay xuống đúng mặt chốt. |
| [C26 · Undertow](C26/README.md) | Theo dòng qua cửa ngầm hay lấy đường trên có không khí? | Từ khe nước lao vào xoáy và bật lên mạn bên kia. |
| [C27 · Polarity](C27/README.md) | Khi nào cực thứ nhất đẩy tới đúng chỗ cực thứ hai đang hút? | Vượt đoạn trống nhờ hai vùng lực đổi dấu ngược pha. |
| [C28 · Bank Run](C28/README.md) | Phá vách ngay hay lấy hai chốt phía trái trước? | Từ đường băng sát sàn lên giếng nảy, thoát qua trần. |
| [C29 · Maelstrom](C29/README.md) | Dùng túi khí nào để bơi ngược dòng giữa hai xoáy? | Lướt dọc gầm bệ và lấy hai chốt trong một cú, rồi chui về qua đáy. |
| [C30 · Storm Core](C30/README.md) | Từ vách phải trở lại lỗ trên trần bằng đường nào khi cực đổi dấu? | Phối hợp băng, nước và giếng gió để chạm ba mặt khác nhau. |

C21–C24 lần lượt giới thiệu băng, trống, cực và xoáy. C25–C28 ghép chúng với cửa theo nhịp hoặc vách đổi hướng. C29–C30 yêu cầu người chơi tính cả lối quay về. Khi đánh giá độ khó, nên ghi chỗ mất đà, hướng chọn sai và số lần tự đổi chiến thuật. Một lời giải ngắn nhờ đọc đúng lực cũng là kết quả mong muốn.

## Cách đọc bản vẽ

Mỗi hồ sơ có một sơ đồ chính diện theo [StormPlan](../../../../Studies/PetLife/Assets/Editor/StormPlan.cs). Kích thước và tọa độ tính bằng mm, gốc ở góc dưới trái. Nhãn được dịch vào trong hộp để dễ đọc. Vạch màu trên mặt vật liệu mới là vị trí tiếp xúc. Sơ đồ mô tả vị trí gốc của cơ quan động, cá và ký sinh trùng. Các mũi tên thể hiện hướng lực, kể cả khi pha đổi chiều trong lúc chơi.

| Ký hiệu | Ý nghĩa |
| --- | --- |
| S, E, A/B/C | Điểm xuất phát, lỗ cuối và ba chốt độc lập. Chữ chỉ dùng trong hồ sơ. |
| Xám, tím, hổ phách, đỏ | Kính bám, lớp trơn, vách vỡ, cửa rút. Vạch đỏ ngắn nằm ngang là laser. |
| Nâu có mũi tên, vòng xanh lá, thanh xanh lá | Băng chuyền, trống nảy và mặt bật phẳng. |
| Xanh lam, vòng xanh ngọc, vòm có bọt | Gió hoặc dòng nước, xoáy và túi khí. Nước phủ phần đáy tô xanh đậm. |
| Vòng có dấu + hoặc − | Đẩy ra hoặc hút vào. Vòng tím đổi cực theo nhịp. |
| P, H, O, R | Tăng sức bật, khiên, bình oxy và mốc hồi. |
| Sao vàng, ×, ><, dấu + nhỏ xanh lá | Sao, ký sinh trùng, cá và thuốc. |

## Luật chơi chung

- Dùng cùng cách kéo ngược rồi thả trong mọi phòng. Camera theo thân, giữ khung khi ngắm. Giữ bản đồ để xem cả ba chốt. Không xoay hộp hay thêm thao tác điều hướng khi đang bay.
- [GlassCircuit](../../../../Studies/PetLife/Assets/GlassCircuit.cs) cần ít nhất hai tiếp xúc đỡ đúng mặt chốt, với tâm thân ở gần vùng đánh dấu. [FreeGlass](../../../../Studies/PetLife/Assets/FreeGlass.cs) ghi từng chốt độc lập. Chạm lặp không tắt. Chỉ khi đủ ba chốt mới mở E. Cần cả 32 hạt của cơ thể qua lỗ cuối mới thắng.
- [FreeGlassMotion](../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) tính lực theo từng hạt và phản xạ theo pháp tuyến nơi chạm. Cửa chờ hạt cuối rời khi đang khép. [TankChamber](../../../../Studies/PetLife/Assets/TankChamber.cs) xử lý sức cản, dòng nước và thời gian nín thở. Không đặt đích tự hút COghe vào chốt.
- Trợ lực có thể bỏ qua. Power cho phép tăng lực tối đa lên 150%, khiên có ba lần bảo vệ, bình oxy giảm một nửa tốc độ tiêu thụ dưới nước. Sau khi nhận R, giữ nút hồi 2 giây để trở về bệ. Mốc hồi không tự làm sáng chốt.
- C21–C25 yêu cầu E4 và tổng 120 điểm luyện tập, C26–C30 yêu cầu E5 và 230 điểm. Giữ [quy tắc vé và thưởng](../../../../Studies/PetLife/Assets/Model/README.md). Chơi lại được một phần ba XP, đạt đủ ba sao và thắng cùng lượt được thêm 3 Drops.
- Giữ số phòng trong hồ sơ cũ. Với vé đang chơi của bố trí cũ, vào lại từ đầu phòng, bỏ trạng thái điểm dừng và vật nhặt theo vị trí cũ. Không chuyển số thứ tự bệ thành chốt đã mở. Lượt mới lưu chốt theo từng bit, quyền hồi và tình trạng vách vỡ nếu có.

## Kiểm thử

Đối chiếu [tuyến thao tác](../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với [biên bản theo bản dựng](../../../Verification/PetStorm/README.md). Các tuyến ở mục 4 của từng hồ sơ là gợi ý cho người kiểm thử. Game không hiển thị lộ trình đó. Việc mở đủ ba chốt chưa xác nhận đã thắng.

| Phạm vi | Điều cần kiểm tra |
| --- | --- |
| Phòng mới | Chơi từ đầu ở lực cơ bản, tắt trợ lực, thử lại ở 30 và 60 Hz. Thử đổi thứ tự chốt, chạm nhầm mặt, chạm cửa sớm, đi đường vòng và thu sao. |
| Phục hồi | Lao vào khe lệch góc, đứng dưới cửa đang khép, hụt bệ khi rời xoáy, thử thiếu hơi, bị cắn, dính ký sinh hoặc gặp laser. Kiểm tra Retry, hồi về R và tải lại vé. |
| Giao diện | Xem ở màn dọc điện thoại và máy tính bảng. Kiểm tra vùng kéo, thu phóng bản đồ, dấu tiếp xúc, khiên và bọt không che hướng lực. Kiểm tra tạm dừng và đưa app xuống nền. |
| Tiến trình | Kiểm tra C20 → C21, C25 → C26, C30 → C31, lưu cũ giữa chừng, nhận thưởng một lần, chơi lại và mức XP. |
| Thiết bị | Ghi máy, hệ điều hành, mã bản dựng, độ phân giải, nhiệt, thời gian lấy mẫu, phân vị thời gian khung hình và cấp phát bộ nhớ. Tách kết quả trên máy thật khỏi nhịp mô phỏng của lượt tự động. |

[Mẫu hồ sơ](../LEVEL_TEMPLATE.md) · [Quy tắc thiết kế](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Phong cách](../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../COGHE_MOBILE_PERFORMANCE.md)
