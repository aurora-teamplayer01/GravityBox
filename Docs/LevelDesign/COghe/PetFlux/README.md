# Flux Lab · Campaign 31–40

> Xem [phụ lục phòng mở rộng](../PetExpedition/README.md) và [bản đồ hiện tại](../../../Verification/PetExpedition/review.html#c40) cho bố cục mới. Phần dưới lưu lại bản gốc.

Bản Pet Life ngày 23/12/2026 · [Video 10 phòng](../../../Verification/PetFlux/review.html) · [Biên bản thử](../../../Verification/PetFlux/README.md) · [Bản trước](../PetMagnet/README.md)

## Luật chơi

Kéo ngược hướng muốn bật và thả khi COghe đang bám. Camera theo thân, đứng lại khi ngắm. Chạm giữ bản đồ để quan sát cả phòng. Người chơi tự chọn đường làm sáng ba chốt rồi đưa trọn 32 hạt ra ngoài. Có thể trở lại chốt đã lấy. Không phải đáp hết các bệ. Không có mũi tên chỉ thứ tự.

Bố cục thay cho chương Magnet Lab trong **Pet Life**. Giữ C01–30, chỉ số, cách điều khiển, phần thưởng, tiến độ phòng và quy tắc vé của nhánh này. Các phòng có tầm nhìn dọc hoặc ngang vượt màn điện thoại. Thử thách tăng theo độ chính xác, phán đoán lực và số yếu tố phải kết hợp trong *cùng một cú thả*. Một đường tắt thành công được phép ngắn hơn phòng trước.

## Từng phòng

| Phòng | Bài toán | Cú đáng thử | Mức thử thách tăng ở đâu |
| --- | --- | --- | --- |
| [31 · Moon Bounce](C31/README.md) | Tìm chốt ở mặt dưới | Trượt theo băng, rơi xuống màng rồi bật lên gầm bệ | Điểm rơi quyết định mặt tiếp xúc |
| [32 · Spin Cycle](C32/README.md) | Đổi hướng theo vành quay | Sượt vành để vào cột gió | Hai bánh ngược chiều, hai chốt úp |
| [33 · Sky Rail](C33/README.md) | Chọn ray đi và về | Ép thân qua hai khe, phá vách rồi bật vào gió | Phải căn cao độ từ trước lúc tăng tốc |
| [34 · Soft Landing](C34/README.md) | Kiểm soát quán tính | Lao vào gel hãm đà, lợi dụng trụ để bám dưới bệ | Vừa chọn điểm hãm vừa tìm đường về cửa đáy |
| [35 · Double Take](C35/README.md) | Ghép các góc nảy | Bật liên tiếp giữa hai màng nghiêng và vách xiên | Một thay đổi nhỏ ở góc đầu làm đổi hẳn điểm rơi cuối |
| [36 · Tidal Bore](C36/README.md) | Đọc lực cản của nước | Trượt vào ray chìm, xuyên cửa ngược dòng | Cửa và thời gian giữ hơi giới hạn thời điểm |
| [37 · Switchback](C37/README.md) | Chọn nhịp hoặc đổi đường | Chớp lúc ray đổi hướng hay phá kính phía trên | Chu kỳ 3,6 giây của ray lệch với 2,5 giây của cửa |
| [38 · Cyclone](C38/README.md) | Căn đường dọc | Lấy gió giữa ba bánh, phóng xuyên cửa trên trần | Phải dự đoán thời điểm đến cửa trước lúc cất mình |
| [39 · Deep Freeze](C39/README.md) | Đọc chiều xoáy và đường thở | Từ chốt đáy bắn ngược lên chốt úp trên mặt nước | Đổi môi trường, vuột chốt sẽ tốn thêm hơi |
| [40 · Supernova](C40/README.md) | Tìm đường vòng về đáy | Dùng nước trồi nối gió, vọt lên trần rồi phá kính trở về | Kết hợp khe ngập, lực đẩy, góc va và điểm hãm dưới nước |

## Cơ quan và phản hồi

- **Màng nảy** có đường lò xo màu chanh. Độ nghiêng của mặt và tốc độ va quyết định hướng văng. Va cạnh không được cộng cùng xung như va mặt.
- **Trống quay** có vành mũi tên. Mép bánh truyền vận tốc theo tiếp tuyến. Chạm cùng một bánh ở hai đầu đường kính cho hai hướng khác nhau.
- **Ray gia tốc** dùng mũi tên dọc lòng. Ray kéo từng hạt về trục và truyền lực dọc vùng sáng. Ra ngoài vùng, thân tiếp tục theo quán tính. Ray C37 đổi chiều và nhả lực ngang khi qua điểm dừng.
- **Gel hãm** là vùng hổ phách có bọt. Lực cản tăng theo vận tốc. COghe vẫn chìm xuống khi mất đà. Có thể dùng gel để dừng một cú vượt dài.
- Mỗi màng hoặc trống cấp lực tối đa một lần trong mỗi cú thả. Cú chạm lại cùng thiết bị tiêu hao năng lượng để tránh lặp vô hạn, nhưng chạm thiết bị khác vẫn nhận lực. [Mô phỏng](../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) và [đồ họa](../../../../Studies/PetLife/Assets/World/FreeGlassFlux.cs) tách biệt. Hình học nằm trong [FluxPlan](../../../../Studies/PetLife/Assets/Editor/FluxPlan.cs). [Các cú thử](../../../../Studies/PetLife/Assets/World/FreeReplay.cs) chỉ dùng trên bản máy tính khi chạy kiểm thử.

## Chú giải và tiến trình

Trong bản vẽ SVG, S là điểm vào, E là lỗ thoát. A, B, C là các chốt riêng. Tọa độ trong hồ sơ tính bằng mm từ góc dưới trái. P tăng lực kéo tối đa, H chắn ba lần, R mở nút hồi giữ hai giây, O giảm một nửa tốc độ hao oxy. Ba phòng nước là 36, 39 và 40. Sao, chốt và trợ lực độc lập. Từng lượt thắng đủ ba sao cộng 3 Drops.

Trong bản thường, C31–35 yêu cầu E5 và tổng tập 230, C36–40 yêu cầu E6 và tổng tập 390. [Bảng XP và điều kiện vào](../../../../Studies/PetLife/Assets/Model/README.md). Campaign Lab cho thử cả 40 phòng. Giữ dữ liệu của bản đang chơi, không tự chuyển tiến độ thử thành chiến thắng.

[Quy trình thiết kế](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Phong cách](../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../COGHE_MOBILE_PERFORMANCE.md). Khi thử bằng tay, theo dõi số lần phải ngắm lại sau khi trượt chốt, việc đọc được chiều lực ngay lần đầu và thời gian từ chốt cuối đến lỗ. So các phòng liền nhau bằng các chỉ số này trước khi kết luận độ khó tăng đều.
