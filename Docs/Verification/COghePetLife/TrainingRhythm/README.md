# COghe · Nhịp tập, phơi nắng và ngủ

17/12/2026 · [Thiết kế](../../../../PLANS/COGHE_PET_LIFE_GDD.md) · [15 lịch chơi](economy.csv) · [Theo dõi từng lượt](session.csv) · [Kết quả kiểm tra](checks.txt)

## Chơi thử

Từ **E2**, vào Training bay để xem số lần thắng còn có thể nhận XP. Mỗi lần nhận thưởng hợp lệ dùng một trong bốn suất và cộng 2 XP. Đúng 24 giờ sau khi dùng, suất đó mở lại. Trước E2 cứ chăm theo nhắc nhở để làm quen. Phòng tập thử miễn phí không cấp XP.

| Lúc chọn môn | Thắng lượt thứ tư | Thắng lượt thứ năm |
|---|---|---|
| ![Còn bốn lượt](training.png) | ![Lần cuối còn cộng XP](win-4.png) | ![Vẫn có tài nguyên](win-5.png) |

Mỗi lần tập mới tiêu 12 năng lượng ở thao tác đầu tiên. Lượt thất bại có thể chơi lại trong cùng bài mà không trả thêm. Nếu cố ý bỏ lượt thì không được hoàn năng lượng. Mỗi lần thắng vẫn cấp 4 điểm chính, 1 điểm phụ và 5 Drops. Trước E9 có thêm 1 tinh thạch.

| Chờ suất XP mở lại | Thắng ở E9 | Bảng thưởng trên tablet |
|---|---|---|
| ![Đồng hồ thưởng](cooldown.png) | ![Sau E9](win-6.png) | ![Giao diện ngang rộng](tablet-win-4.png) |

## Khi nào cần ngủ?

Kéo bé theo vùng sáng đủ 12 giây để hồi tối đa 20 năng lượng. Thả tay sẽ tạm dừng. Thanh năng lượng chỉ lên tới 80 bằng nắng. Trong 24 giờ tính từ khi thực sự hồi lần đầu, đèn chỉ nạp tối đa 40 điểm. Ví dụ, khi đang ở 75 thì lượt đó chỉ tiêu 5 trong hạn mức. Việc mở phòng và đứng yên sẽ không làm hao hạn mức.

| Phơi nắng | Khi đèn hết | Buồng ngủ |
|---|---|---|
| ![Hạn mức](sun.png) | ![Đếm ngược đèn](lamp-empty.png) | ![Ngủ](nap.png) |

Chạm Energy khi bé mệt và đèn không đủ để vào bài. Trong Sleep pod, kéo chăn lên và tắt đèn. Có thể đóng game. Một giờ sau, năng lượng lên 100 rồi giảm tự nhiên theo thời gian. Đánh thức sớm không hồi năng lượng. Giấc ngủ không làm mới 4 suất XP hoặc hạn mức đèn.

| Chăm sóc khi đã cạn nắng | Phơi nắng trên tablet | Ngủ trên tablet |
|---|---|---|
| ![Care](care.png) | ![Sun](tablet-sun.png) | ![Sleep](tablet-nap.png) |

## Cân bằng

Hai phiên cách nhau 12 giờ, chọn món miễn phí, tập luân phiên bốn môn và thắng mọi lượt. Mô phỏng đi qua ba phòng kính và đạt E2 ngày đầu. Ở lịch bốn lượt thắng mỗi ngày, ngủ sau phiên thứ hai cho E3 ngày 3, E6 ngày 20 và E9 ngày 65. Cùng mục tiêu nhưng không ngủ thì thiếu lượt trong 83 ngày và đạt E9 ngày 98. [Mốc theo các lịch khác](../../../../PLANS/pet-life/CHECKS.md#nhịp-luyện-tập-và-nghỉ).

Ngay sau E2 có 74 năng lượng và 20 điểm nắng. Tập thêm 6 lượt còn 2, phơi nắng lên 22, tập lần thứ 7 còn 10. Đây là giới hạn của ví dụ khi không nghỉ. Số phút chơi thực tế còn tuỳ độ dài bài và số lần thử lại.

## Phạm vi xác minh

- Bản Unity macOS chạy bài thử với hồ sơ tạm. Các ảnh trong báo cáo dùng cửa sổ mô phỏng tỷ lệ điện thoại và tablet. Bài kiểm tra mới tạo hồ sơ E2, chơi năm hạng bằng thao tác mô phỏng, nhận thưởng qua nút Hold, dùng đèn, chuyển tới giường và kiểm tra thức đúng giờ. Kiểm tra thêm một lượt tập ở E9. Đồng hồ thử được đẩy tới các mốc, không cần chờ đủ một ngày thật.
- Kiểm thử mô hình bao gồm giới hạn nắng, nạp lại, lùi đồng hồ, lỗi ghi dữ liệu, lượt chưa nhận thưởng, ngủ khi đang phục hồi, quà tặng mở theo cấp, các định dạng lưu cũ. Đã thử nâng cấp trên bản sao cục bộ của một hồ sơ v1, chăm bằng đồ miễn phí, lên E2, nhận thưởng một lần và đọc lại. Không đưa hồ sơ hoặc định danh thiết bị vào tài liệu.
- iPhone 13 Pro Max dùng bản chơi bình thường **2026121705**, cài đè bản thử, giữ ứng dụng phát hành tách biệt. Đã kiểm tra chữ ký, cài, đối chiếu hai tệp lưu ngay sau cài và xác nhận tiến trình chạy. Các kịch bản tăng thời gian và kiểm tra thưởng được chạy trên Mac.

Từ thư mục gốc sau khi build macOS, có thể chạy lại bằng các lệnh sau.

```sh
sh Tools/Tests/PetLife.sh
sh Tools/Tests/PetGlassIntro.sh
sh Tools/Tests/PetGestures.sh
sh Tools/Tests/PetTrainingEconomy.sh
sh Tools/Tests/PetTrainingEconomy.sh --session
for suite in rhythm intro intro-tablet all orbit memories wash toys
do
    bash Tools/Tests/PetPlayer.sh "$suite" || break
done
```
