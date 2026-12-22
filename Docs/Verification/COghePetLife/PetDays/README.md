# Một ngày của COghe

Ngày 18/12/2026 · Pet Life · macOS · Unity 6000.3.19f1

![E2 thiếu một ngày, đang ngủ và sẵn sàng lên E3](day.jpg)

Ba ảnh trên chụp trong Unity với cùng một COghe. Hồ sơ thử đã đạt các yêu cầu của E3 ngoại trừ ngày. Chạm **Days together** mở buồng ngủ ngay cả khi năng lượng đầy. Sau khi nhận thưởng thử, bé sang ngày 2 và có thể tiến hoá. Ảnh dùng đồng hồ mô phỏng cho Lv6.

## Tự thử trên Mac

1. Mở `Builds/COghePetLife/COghe - Day One.command`. Hồ sơ tạm bắt đầu ở Lv1 với 65 năng lượng. Kéo chăn lên, bấm **Lights out**. [Đồng hồ bắt đầu từ 30 giây](level-one.png).
2. Thử **Wake early → Wake up**. Bé vẫn ở ngày 1 và chưa hồi năng lượng. Vào **Care → Sleep** rồi kéo chăn lên lần nữa.
3. Bấm **Watch ad · Skip sleep** khi bé đang ngủ hoặc chờ đủ giờ. Cả hai cách đều trả bé về Home với 100 năng lượng ở ngày 2. Nút thử mô phỏng nhận thưởng tại chỗ. Không gọi SDK quảng cáo. Nhờ hồi đủ 35 năng lượng, bé nhận 10 XP. Lần ngủ kế tiếp ở Lv2 kéo dài 90 giây.
4. Tập năm lượt để dùng 30 năng lượng. Chọn **Energy** và kéo bé theo vệt nắng đủ 12 giây. Khi hoàn thành, đèn nghỉ cho đến lần ngủ đủ kế tiếp. Đóng hồ sơ thử để kết thúc phiên.
5. Dùng `COghe.app` cho hồ sơ có lưu. Hướng dẫn đầu game thường đưa bé lên Lv3 trước giấc ngủ đầu tiên, nên đồng hồ khi đó là 2 phút 30 giây.

## Kết quả

- Thanh 100 trả được 16 lượt, còn 4 điểm. Hồi đủ 30 từ đèn cho thêm 5 lượt. [Hai phiên mô phỏng](session.csv) dùng táo miễn phí lúc đói và bỏ qua hao tự nhiên trong phiên. Phiên ngay sau E2 bắt đầu ở 72 với đèn chưa dùng, đủ 17 lượt. Phiên nghỉ đủ bắt đầu ở 100, đủ 21 lượt. Một lần chơi lại trong cùng lượt giữ nguyên giá.
- [15 lịch mô phỏng](schedules.csv) tách ngày thực khỏi ngày nuôi. Với 4 lượt thắng mỗi ngày, ngủ mỗi tối, E3 đạt ở ngày thực thứ 3 và E9 ở ngày thứ 65. Lịch không ngủ không vượt được E2. Giá trị 0 ở cột ngày tiến hoá nghĩa là chưa đạt mốc trong mô phỏng. Các kết quả này không phải dữ liệu người chơi thật.
- Thời gian ngủ tăng 60 giây mỗi Lv, tối đa một giờ. Trường hợp phục hồi sau kiệt sức giữ yêu cầu một giờ và không có nút bỏ qua. Một lần hoàn thành giấc ngủ tăng một ngày và đặt lại đèn. Mốc XP tiếp tục chạy theo 24 giờ thực. Ngủ khi đóng game vẫn tính, hao tự nhiên tiếp tục sau lúc tỉnh.
- Hồ sơ v9 giữ album, điểm và tài nguyên. Khi chuyển hồ sơ cũ, thời lượng giấc đang chạy và mức hoàn năng lượng của lượt đã trả phí được giữ theo bản cũ. Xem [GDD](../../../../PLANS/COGHE_PET_LIFE_GDD.md).

## Kiểm tra tự động

| Lệnh từ thư mục gốc | Phạm vi đã đạt |
| --- | --- |
| `sh Tools/Tests/PetDays.sh` | 555 kiểm tra từ Lv1 đến Lv75, chín lần tiến hoá, đóng mở giữa giấc, lỗi ghi dữ liệu, tín hiệu thưởng trễ, trùng và sai giấc |
| `sh Tools/Tests/PetLife.sh`, `sh Tools/Tests/PetCareHistory.sh`, `sh Tools/Tests/PetGlassIntro.sh` | 191.669 + 359 + 9.104 kiểm tra logic, chuyển hồ sơ, phục hồi, XP và hướng dẫn |
| `bash Tools/Tests/PetPlayer.sh days` | Cử chỉ phơi nắng, kéo chăn, đánh thức, bỏ qua và giữ nút tiến hoá E3 tại 430×932 và 768×1024 |
| `bash Tools/Tests/PetPlayer.sh rhythm` | Chi phí lượt đầu, chơi lại, giới hạn XP, cạn năng lượng, ngủ đủ và mở lại hạn mức ở hai tỷ lệ |
| `bash Tools/Tests/PetPlayer.sh intro` và `intro-tablet` | Xem hoặc bỏ qua intro, từ ba phòng kính đến E1, phòng bốn, mini game, đèn và E2 |
| `bash Tools/Tests/PetPlayer.sh all`, `bash Tools/Tests/PetPlayer.sh mini-games` | 24 bài Classic, 7 phòng kính ở E0 và E9, 16 mini game ở hai tỷ lệ |
| `bash Tools/Tests/PetPlayer.sh motion`, `bash Tools/Tests/PetPlayer.sh memories` | Chín lần biến đổi, xem lại, khôi phục, Album và lịch sử |
| `sh Tools/Tests/PetTrainingEconomy.sh` và cùng lệnh với `--session` | 15 lịch và hai phiên chi tiết ở trên |

Các lượt kiểm tra giao diện dùng bản Unity chạy trên Mac với đầu vào mô phỏng và hồ sơ riêng. Chưa đo trên điện thoại thật.
