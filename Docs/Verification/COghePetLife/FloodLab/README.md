# COghe Pet Life · Flood Lab

[Ảnh trong game](review.html) · [Tóm tắt các lượt kiểm thử](checks.txt) · [Cách xử lý hạt bị kẹt](../Campaign/Recovery.md) · [Kế hoạch gốc](../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md)

## Chơi thử trên Mac

Mở `Builds/COghePetLife/COghe - Campaign Lab.command`. Vào **Campaign → 11–20** ở góc trên bên phải để chọn bất kỳ phòng mới nào. Bé E4 dùng một phiên tạm trong bộ nhớ. Thoát hẳn hoặc chọn **Settings → Return to my pet** để quay lại hồ sơ thật. Ảnh bản đồ trong trang review chụp khi chơi theo thứ tự nên vẫn có hình ổ khóa.

- Giữ một ngón trong vùng chơi, kéo ngược rồi thả. Thân COghe phải đáp đúng mặt có đèn. Hai hạt tì vào mặt mới đóng được chốt. Màu hổ phách chỉ đích, xanh bạc hà có dấu ✓ là đã xong. Thả ngón ngoài khung vẫn tính cú bật.
- Ở dải có ba vạch, Sức mạnh cho từ 2,8 đến 4,2 giây bám. Các mặt kính thường giữ luật cũ. Lặn liên tục được 5–7 giây tùy Sức bền. Hết hơi sẽ ngắt ngắm, báo lý do và trở về điểm an toàn gần nhất. Chọn Retry để trở về đầu phòng với lượt đã trả.
- Trong hồ sơ thật, C11–15 cần E2 và 30 điểm, C16–20 cần E3 và 50 điểm, qua phòng trước và đủ sức vào bài. Mỗi phòng mới cho 20 XP lần đầu, cả 20 phòng cho tổng cộng 364 XP. [Lưu v12 và vòng ôn](../../../../Studies/PetLife/Assets/Model/README.md).
- **Train** mở thẳng Mini games. Vuốt lên để lộ các hàng dưới. 9 trò với 36 thử thách và 3 nhóm Power gym, Puzzle lab, Race track với 21 bài được giữ cùng một danh sách. Khi bổ sung trò mới, [danh sách](../../../../Studies/PetLife/Assets/Arcade/LifeTrainingShelf.cs) tính lại số hàng và khoảng cuộn từ danh mục.

## Đường giải đã chạy

Mỗi tên dẫn tới phác thảo, tọa độ, điều kiện mở, thay đổi so với kế hoạch và tình huống cần thử thêm. Số cú bật chỉ ghi một lượt tự động sau khi thử lại, không phải số cú tối thiểu. 60 Hz dùng bộ chỉ số thấp, 30 Hz dùng bộ chỉ số cao. Đây là nhịp mô phỏng trên Unity macOS, chưa phải số đo tốc độ khung hình trên điện thoại.

| Phòng | Chốt | Cú 60 Hz | Cú 30 Hz | Một đường đi |
| --- | ---: | ---: | ---: | --- |
| [C11 · Last Grip](../../../LevelDesign/COghe/PetFlood/C11/README.md) | 3 | 4 | 4 | Rời dải bên trái trước khi hết vạch, nghỉ ở gờ giữa rồi bật sang chốt. |
| [C12 · Switch Sides](../../../LevelDesign/COghe/PetFlood/C12/README.md) | 4 | 6 | 6 | Đáp đĩa để gọi dải phải xuống. Đổi vách lần thứ hai để chạm chốt. |
| [C13 · Crane Lift](../../../LevelDesign/COghe/PetFlood/C13/README.md) | 3 | 4 | 4 | Đè đối trọng bên trái, đón bệ đang nâng rồi bật lên chốt cao. |
| [C14 · Rail Hop](../../../LevelDesign/COghe/PetFlood/C14/README.md) | 6 | 7 | 7 | Gọi toa, bám dải và đổi từ toa ngang sang toa đứng. Leo nốt hai bậc. |
| [C15 · Reverse Rail](../../../LevelDesign/COghe/PetFlood/C15/README.md) | 4 | 5 | 5 | Đi toa tới chốt đảo chiều, rồi quay về trên chính toa vừa đi. |
| [C16 · Air Pocket](../../../LevelDesign/COghe/PetFlood/C16/README.md) | 3 | 4 | 4 | Lặn tới van, theo bọt lên túi khí, lấy hơi trước khi bật sang bè. |
| [C17 · Deep Dive](../../../LevelDesign/COghe/PetFlood/C17/README.md) | 4 | 9 | 10 | Luồn dưới vách kính, nghỉ trong túi khí rồi vượt dòng nước đến van. |
| [C18 · Float Ferry](../../../LevelDesign/COghe/PetFlood/C18/README.md) | 5 | 6 | 6 | Rời phao lên bến rồi đón lại phao từ dải bám trên vách. |
| [C19 · Siphon](../../../LevelDesign/COghe/PetFlood/C19/README.md) | 5 | 5 | 5 | Qua van và túi khí, đáp lên thùng để nó trượt vào vị trí rồi khóa cửa hút. |
| [C20 · High Tide](../../../LevelDesign/COghe/PetFlood/C20/README.md) | 6 | 9 | 9 | Mở van đáy, cân hai phao, đi toa tới van cao. Đáp lên bè để nước nâng tới cửa mái. |

## Phạm vi xác minh ngày 19/12/2026

- Đã vào từ bản đồ và thắng liên tiếp C01–C20 bằng bộ điều khiển kéo thả. Tự động chuẩn bị điều kiện chăm sóc và luyện tập giữa các phòng. Kiểm tra XP, số lần thắng, tài nguyên và hồ sơ sau mỗi lượt.
- Mỗi phòng mới đã chạy hai lượt giải có Retry. Phải giữ vé, giữ camera đứng yên lúc ngắm, mở đủ chốt và đưa 32/32 hạt ra ngoài. Thêm 10 cú bật tự do mỗi phòng từ C01 đến C20, tổng cộng 200 cú. Thử quá giờ bám C11, cạn hơi C18 và cạn hơi giữa cú kéo C17. Ở C20, rời cảnh khi toa đang chạy, tải lại ở chốt 4/6 rồi đi tiếp qua cửa mái cùng vé cũ.
- Hai lượt chơi lại đủ 20 phòng với hai hồ sơ đều đạt 3/3 sao. Đối chiếu 11 cách đặt sao mỗi phòng trên hai đường bay, tổng 440 trường hợp. Các sao ở phao, van và cửa hút được đặt gần hướng đáp, tránh trường hợp đáp hợp lệ mà hụt sao trên cùng bệ.
- Bảy tình huống kẹt dựng lại ở C08/C10 đều bật tiếp được trong 0,75–1,70 giây. Kết quả này chỉ bao phủ các điểm đã thử. Nếu gặp góc mới, ghi số phòng, vị trí bám và hướng kéo cuối.
- [Ảnh C20 trên khung tablet](images/Tablet.png) đã đối chiếu với màn hình hẹp sau khi sửa biên lớp nước. Màn hình và thao tác Train chạy trên Mac ở khung 430 × 932 và 768 × 1024. Các bài kiểm tra bao gồm cuộn, chạm, quay lại, khóa bài, thử lại, ghi hạng, phần thưởng và mở màn. Chưa đo hiệu năng máy di động, tỷ lệ hoàn thành của người chơi hoặc khả năng tự tìm ra lời giải lần đầu.

Các lượt kiểm tra trên được chạy theo từng thay đổi. Sau khi chỉnh khoảng đệm nhả tay, đã chạy lại cả bảy tình huống kẹt với hình ảnh và ở chế độ không kết xuất, kiểm tra nạp lại C20 và thử lại các phòng có nguy cơ vướng. Các lượt giải trọn tuyến được ghi trước chỉnh sửa cuối này.

## Chạy lại

Chạy từ gốc dự án trên máy có Unity và Mono. Các lệnh QA dùng hồ sơ thử.

```sh
bash Tools/Tests/PetCampaign.sh
python3 -B Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh recovery
bash Tools/Tests/PetPlayer.sh wander
bash Tools/Tests/PetPlayer.sh campaign
bash Tools/Tests/PetPlayer.sh tanks
bash Tools/Tests/PetPlayer.sh ranks
bash Tools/Tests/PetPlayer.sh ui
bash Tools/Tests/PetPlayer.sh mini-games
bash Tools/Tests/PetPlayer.sh agility
bash Tools/Tests/PetPlayer.sh agility-tablet
```
