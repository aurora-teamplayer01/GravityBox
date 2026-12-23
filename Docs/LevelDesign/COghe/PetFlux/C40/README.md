# C40 · Supernova · Vòng về đáy bể

## 1. Định danh, phạm vi và trạng thái

Flux Lab · Codex · 23/12/2026 · `coghe.pet.c40` · Campaign 40 · `Assets/Playable/COgheSlimeS140.unity` · `Room40.asset`.

[Bản Magnet Lab đã lưu](../../PetMagnet/C40/README.md) · [Bố cục hiện hành](../../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs) · [Luật chung](../README.md). Đã dựng, chơi và quay một đường thoát trên Mac. [Nhật ký chương](../../../../Verification/PetFlux/README.md) tách kết quả mô phỏng và thiết bị.

## 2. Mục tiêu trải nghiệm

Boss kết chương. Lúc đầu cửa thoát nằm gần phía người chơi nhưng ở dưới nước, bên kia một vách. Sang phải để gom hai chốt xa rồi quay về từ phía đối diện. Khoảnh khắc đặc trưng là từ gầm bệ A bật ngang sang trái vào dòng trồi, xuyên mặt nước, để gió đưa lên cao hơn hai mét. Một cú thả đưa COghe từ đáy bể đến sát trần.

Sau C39, cần đã học điều khiển, cấp 3, E6, tổng tập từ 390, đang thức và không kiệt sức, no từ 25 và năng lượng từ 6. Campaign Lab cho thử riêng. Giữ bí mật đường về. Không ép bật Power, miễn xem quảng cáo và cho phép lấy ba chốt theo bất kỳ thứ tự nào.

## 3. Hình học và điều khiển

![C40, cửa ở đáy và cột gió bên phải](room.svg)

Hộp 3.110 × 2.200 mm. S ở (181,651), E ở (688,0). Nước cao 455. Chốt A quay xuống (2800,619), B trên vách phải (3110,1354), C trên vách trái (0,1671). Vách bên phải chừa khe cao 64,5 mm cho thân đi sát sàn. Ngắm bằng cách kéo ngược, cùng một cơ chế trên trần, dưới nước và trong không khí. Camera theo thân. Giữ bản đồ để xem lại ba chốt và cửa đáy.

## 4. Một đường giải đã quay

| Đoạn | Thao tác, trạng thái | Khi hụt |
| --- | --- | --- |
| S → C | Bật về trái, leo sát vách xuyên mép gel. Lấy C trên cao, nhả chéo xuống bệ R. | Hụt R có thể trở lại trụ xuất phát. C đã sáng vẫn giữ. |
| C → khe | Căn lúc cửa rút, bắn ngang từ R. Ray đưa thân qua khu vực trống quay xuống bể. Ép sát sàn để xuyên chân vách tím. | Rơi sớm thì chọn bệ có H hoặc vòm thở ở nửa giữa. |
| Khe → A | Chếch lên phải trong luồng trồi hẹp, bám gầm bệ có màng ở mặt trên. | Gặp cá thì rời vùng săn hoặc dùng khiên. Nếu bật trúng mặt trên, vòng theo mép phải. |
| A → B | Bật ngang sang trái. Dòng trồi rộng nối với gió đẩy lên trần. Từ trần căn góc chéo xuống bên phải để quét qua B. | Bám nhầm phía trên B thì bật dọc vách trở xuống, tránh ký sinh ở thấp hơn. |
| B → E | Bật trái qua vành quay, rơi về mặt nước và mượn dòng đáy đập vách giòn. Khi vỡ, trượt sát đáy tới E. | Đã qua vách thì giảm lực, tránh vọt qua E. Nếu ở phía trái cửa, bật ngược lại. Nghỉ ở vòm khí trước khi phá. |

[Video trong Unity](../../../../Verification/PetFlux/c40.mp4). Có thể thử vòng trên bằng ray chạy sang trái, lấy C sau cùng rồi rơi về E. Đường thay thế này còn cần kiểm chứng.

## 5. Cơ quan và trạng thái

- Phía trái có băng, cửa 2,5 giây, vùng gel hãm đà, chốt tường và mốc R. Phía trên có một cực đổi hướng theo chu kỳ 3,4 giây và ray hồi trái.
- Phía giữa có ray ngang, trống quay, bệ có H và laser, nước xoáy, dòng ngang và vách giòn. Tấm giòn vỡ sau hai va đủ lực hoặc một va đủ mạnh với Power.
- Phía phải có hai dòng trồi cường độ khác nhau. Cột gió tiếp dòng trồi trái. Màng ở đầu bệ tạo đường lên độc lập với khe dưới.
- P và O ở hai đầu bệ xuất phát. H ở bệ giữa và R trên bệ trái. Hai chỗ nghỉ thở nằm sát đáy ở x=1335 và 2000. Chốt và sao độc lập. Khi đủ chốt, cửa mở và cần cả 32 hạt ra hết để thắng.

## 6. Hình ảnh và âm thanh

Phân biệt hướng dòng trồi và đèn laser đáy. Kiểm tra tia nước bắn khi thân rời bể, độ rõ của vành quay so với chốt B, tiếng nứt và vỡ kính, âm xác nhận đủ chốt. Kiểm tra cờ hồi không che cửa khi camera về đáy.

## 7. Độ khó và phần thưởng

Sau C39, phải đổi hướng từ một mặt bám nhỏ trên mặt nước và căn đường về khi còn hơi. Đo tỉ lệ bật trượt B, số lượt hụt E sau khi đủ chốt, số lần ngạt khi vách đã vỡ. Lần đầu 5.169 XP, chơi lại 1.723 XP. Thắng với ba sao thêm 3 Drops.

## 8. Thử và hồi quy

Chạy [đường thử](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với và không có trợ lực. Thử gạt vào mép rotor, chui ngược khe, phá tường hai phía, hết oxy lúc đang nứt, hồi về R, tải lại khi chốt sáng hết. Xác nhận vẫn điều khiển được sau khi chuyển nền. Đối chiếu từng bằng chứng trong nhật ký, các phép thử chưa có log còn để mở.

## 9. Hiệu năng trên thiết bị

Cần đo thời gian dựng khung trong cú vọt từ dưới bệ lên trần và khi vỡ kính dưới nước. Đối chiếu tái sử dụng mảnh vỡ, số hạt thoát và phản hồi góc máy. Chưa xác nhận FPS iPhone riêng cho màn này.

## 10. Tích hợp và nghiệm thu

Giữ ô 1/39, không mở C41 ở cuối. Kiểm tra chơi lại, bảo toàn tiến độ của người đã qua Magnet Lab, tiêu hao một vé, nguyên tắc cộng thưởng một lần và kỷ lục sao. [Bằng chứng toàn chương](../../../../Verification/PetFlux/README.md).
