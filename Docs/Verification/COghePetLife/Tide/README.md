# Pet Life · Thử lại C11–20 trên macOS

21/12/2026 · Unity 6000.3.19f1 · [Hồ sơ thiết kế](../../../LevelDesign/COghe/PetFlood/) · [Kết quả trích từ nhật ký](checks.txt) · [Kịch bản tái hiện](../../../../Tools/Tests/PetPlayer.sh)

## Bố trí và cách chơi

Thay các phòng nhỏ bằng mạch kính vượt khung nhìn. Giữ mã phòng, vé chơi, phần thưởng và cách điều khiển. Kéo ngược rồi thả. Camera theo vị trí thật của thân trong cả hai trục, khóa phép chiếu khi ngắm. Chốt đang chờ có màu hổ phách, chốt đã nhấn có dấu kiểm, hướng đến chốt ngoài khung có mũi tên. Cần chạm ít nhất hai hạt vào đúng mặt và đúng thứ tự. Cửa chỉ mở khi chốt cuối sáng và hết hành trình bệ.

C11 có ba lần canh dải bám, một đường hạ thấp và hai lần leo đổi hướng. Từ C12 thêm dải hạ, đối trọng, đổi toa và quay lại trên cùng ray. C16 giới thiệu lực cản trong bể hở. C17 buộc giữ đường thấp dưới vách và vượt dòng chảy. C18 buộc trở lại một phao di chuyển theo hai trục. C19 có hai xi phông và thang phải gọi từ đáy. C20 kết hợp nhiều vùng nước, kiện hàng, thang, toa, van hai giai đoạn và phao nâng lên cửa mái.

## Đường giải và khung nhìn

Dùng [SlimePilot](../../../../Studies/PetLife/Assets/World/SlimePilot.cs) trên hồ sơ QA riêng. Sau một lần kích chốt, thử lại bằng nút HUD. Mỗi lượt dùng đầu vào kéo/thả và phải giữ đủ 32 hạt qua cửa. Hai số ở mỗi cột lượt là số lần bật từ khi bắt đầu lại tới lúc thoát, ứng với bước khung **60 / 30 Hz**. Chỉ số Sức mạnh, Linh hoạt, Sức bền cùng bằng 2 hoặc cùng bằng 50. Cột camera là độ lệch lớn nhất trên từng trục so với lúc xuất phát ở lượt 2 điểm, 60 Hz. Thời gian lặn là quãng liên tục dài nhất giữa hai lần hồi khí ở cùng lượt này.

| Phòng | Kích thước (mm) | Chốt | 2 điểm | 50 điểm | Camera X / Y (m) | Lặn (giây) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [C11 · Last Grip](../../../LevelDesign/COghe/PetFlood/C11/README.md) | 3600 × 2000 | 15 | 16/16 | 16/16 | 2,428 / 1,084 | – |
| [C12 · Switch Sides](../../../LevelDesign/COghe/PetFlood/C12/README.md) | 3650 × 2160 | 16 | 17/17 | 17/17 | 2,429 / 1,208 | – |
| [C13 · Crane Lift](../../../LevelDesign/COghe/PetFlood/C13/README.md) | 3950 × 2090 | 17 | 18/18 | 18/18 | 2,778 / 1,404 | – |
| [C14 · Rail Hop](../../../LevelDesign/COghe/PetFlood/C14/README.md) | 4110 × 2330 | 18 | 19/19 | 19/19 | 2,938 / 1,614 | – |
| [C15 · Reverse Rail](../../../LevelDesign/COghe/PetFlood/C15/README.md) | 4010 × 2460 | 19 | 20/20 | 20/20 | 2,838 / 1,748 | – |
| [C16 · Air Pocket](../../../LevelDesign/COghe/PetFlood/C16/README.md) | 4360 × 2220 | 20 | 21/21 | 21/21 | 3,188 / 1,358 | 1,24 |
| [C17 · Deep Dive](../../../LevelDesign/COghe/PetFlood/C17/README.md) | 4500 × 2390 | 21 | 22/22 | 22/22 | 3,328 / 1,453 | 1,47 |
| [C18 · Float Ferry](../../../LevelDesign/COghe/PetFlood/C18/README.md) | 4720 × 2450 | 22 | 23/23 | 23/23 | 3,548 / 1,762 | 1,47 |
| [C19 · Siphon](../../../LevelDesign/COghe/PetFlood/C19/README.md) | 5010 × 2440 | 23 | 24/24 | 24/24 | 3,838 / 1,690 | 2,54 |
| [C20 · High Tide](../../../LevelDesign/COghe/PetFlood/C20/README.md) | 5300 × 2720 | 24 | 26/26 | 26/26 | 4,128 / 1,832 | 2,54 |

**Chuyển từ C10 sang C11.** Trong lượt giải riêng tại 60 Hz với chỉ số 2 và 30 Hz với chỉ số 50, C10 có 6 chốt và cần 15 cú bật khi không hụt. Trong lượt đi liên tục từ đầu chiến dịch, COghe hụt ở cột phải rồi quay về đáy. Người lái thử tự động phải lặp hai cú 100° và 50°, nâng tổng lên 17. C11 có 15 chốt, 3 dải bám giới hạn thời gian và đường giải 16 cú. Các chốt của C11 đòi hỏi hai lần đổi hướng trên vách trái và một lần bám có hẹn giờ ở vách phải.

Đây là các đường giải đã chơi được. Chưa chứng minh số lần bật tối thiểu, thời gian hoàn thành của người mới hoặc tỷ lệ thắng. C20 cần thêm một cú khi vượt dòng ngược. Những dải hẹn giờ và van là nơi cần quan sát khi thử độ khó với người chơi.

## Ảnh trong game

Các lượt chụp 430 × 932 riêng trên macOS cũng giải xong C14, C17, C20.

| C14 · Lấy đà | C17 · Dòng ngược | C20 · Luồn dưới vách | C20 · Phao cuối |
| --- | --- | --- | --- |
| ![Đầu ray](C14-0.png) | ![Ngược dòng](C17-3.png) | ![Dưới vách](C20-5.png) | ![Phao cuối](C20-23.png) |

## Nước

[TankChamber](../../../../Studies/PetLife/Assets/TankChamber.cs) xét độ ngập mỗi hạt qua vùng chuyển tiếp ±18 mm. Khi ngập, cộng 6,30 m/s² hướng lên và lực cản theo vận tốc `−v (2,1 + 0,31 |v|)` vào gia tốc. Trên phần nước tĩnh gia tốc rơi ban đầu còn 3,51 m/s². Vùng dòng chảy có hướng riêng được báo bằng vệt bọt. Chấm ngắm dùng cùng công thức và dòng đang mở. Khi đã bám, bộ bám cân bằng trọng lực. Tắt lực nước lúc đó để tránh lực nổi cộng hai lần làm rớt cú kéo. Khi thả, lực nước trở lại ngay.

**Phép thử đối chứng.** Trong C16 giữ nguyên bệ, 32 hạt và tọa độ kéo, đổi mực nước để thử hoàn toàn khô rồi hoàn toàn ngập. Lấy mẫu sau khoảng 0,17 giây kể từ lúc ghi nhận phóng, trước khi va chạm.

| Chỉ số | Khô | Ngập |
| --- | ---: | ---: |
| Quãng ngang | 0,431 m | 0,326 m |
| Độ cao tăng | 0,134 m | 0,193 m |
| Vận tốc ngang | 2,137 m/s | 1,236 m/s |
| Vận tốc dọc | −0,274 m/s | +0,421 m/s |

Trong lượt ngập, COghe đi ngang ngắn hơn khoảng 24% và vận tốc ngang ở thời điểm lấy mẫu thấp hơn khoảng 42%. Đó là kết quả của một lực kéo cụ thể. Mức giảm phụ thuộc vận tốc, phần thân ngập và hướng dòng.

## Hồi quy

- 10 cú tự do mỗi phòng, tổng 100. Không mất hạt, mở cửa sớm hoặc trừ lần chơi thứ hai. Để yên ở dải C11 đến khi hết bám và ở đáy C18 đến khi hết hơi. Đã tạm dừng và kiểm tra bộ đếm đứng yên.
- Thử cố ý hụt bệ cao C11. Khi dừng dưới mục tiêu hơn 640 mm suốt 1,2 giây, trở lại bệ ngang đã đặt chân. Qua tiếp bằng 17 lần bật, có một lần cứu, giữ vé và chốt. Khi còn đang ngắm không tự đưa về.
- Mở lại C20 khi đang đi toa sau chốt 4. Toa về đúng điểm đỗ, vẫn dùng vé cũ, tiếp tục thắng với đủ hạt. Kiểm tra phao cuối theo mặt nước. Đọc lại vé ở chốt 23 và vé cũ ở chốt 5 qua `bash Tools/Tests/PetCampaign.sh`.
- Lượt có sao dùng `rank-fresh` cho 4 lần đã qua và `mix-rank-strong-slow` cho 9 lần. Cả hai thu đủ ba sao trên cả mười phòng. Các lượt `slow` (2 điểm) và `strong` (50 điểm) kiểm tra đường chính.
- Chạy lại bằng `python3 Tools/build-pet-life.py` rồi `bash Tools/Tests/PetPlayer.sh tanks`. Để kiểm tra chéo, đặt `PET_ROOM=11` tới `20` và `PET_QA` trỏ đến thư mục riêng kết thúc bằng `slow-controls-slime` hoặc `strong-controls-slime`. Cấu hình lượt thử trong [LifeGlassControls](../../../../Studies/PetLife/Assets/LifeGlassControls.cs).
- Thử nghiệm dùng các lượt build macOS và chạy lại phần điều khiển C# trên bản sao ứng dụng QA. Tần số mô phỏng cố định phục vụ đối chiếu. Chưa kiểm tra FPS, GC, nhiệt trên điện thoại hoặc thao tác của người thật trên phòng mới.
