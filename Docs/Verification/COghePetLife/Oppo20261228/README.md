# Alien Pet Test trên OPPO · 28/12/2026

## Gói đã cài

Build bằng Unity 6000.3.19f1 trên OPPO CPH2591. Lượt đầu cài mới riêng Alien Pet Test và kiểm tra [màn chọn tuổi](oppo-start.png). Lượt sửa XP dùng cùng chữ ký và cập nhật tại chỗ. Máy vẫn ghi giờ cài đầu 09:20:49, giờ cập nhật 09:45:27. SHA-256 của gói cài trên máy trùng file build. Bản Google Play 1.0.9 (12) giữ nguyên phiên bản, ngày cài đặt và lần cập nhật.

| Thuộc tính | Giá trị |
|---|---|
| Ứng dụng thử | Alien Pet Test 2.0.0-qa (13), `com.gravityboxlab.venom.pettest` |
| File tại máy build | `Builds/COghePetLife/AlienPet-Test-XP-2.0.0-13.apk` |
| SHA-256 | `02b0e59fce797f7064d5b4117d4e94df9c252f1b149e0b19901dd4eeda0d2e77` |
| Nội dung | ARM64, Home và 50 phòng Campaign, Android min SDK 26, target SDK 36, không có Billing |
| Dịch vụ | Firebase DebugView, Google Mobile Ads với đơn vị thử. Không đưa doanh thu thử vào sự kiện doanh thu. |

Đây là APK cài song song, dùng hồ sơ riêng. Sau khi thử trên OPPO, đã tạo lại [AAB Production ngày 28/12 và gửi Google Play](../Live/GOOGLE_PLAY.md). Bản cài trên OPPO vẫn dùng quảng cáo thử.

### Phân biệt quảng cáo thử và quảng cáo thật

Đã đọc mã đơn vị trong các tệp DEX của hai gói. Kết quả tương ứng với cờ build trong [pet_play.py](../../../../Tools/pet_play.py). Bản Internal dùng cùng bộ đơn vị thử như QA. Việc chọn track trên Play Console không thay đổi bộ mã bên trong file.

| Gói đã kiểm tra | Đơn vị thử | Đơn vị thật | Xử lý doanh thu |
|---|---:|---:|---|
| AlienPet-Test.apk, bản sửa XP | 3 | 0 | Bỏ qua callback trả tiền thử |
| AlienPet-2.0.0-13.aab, Production ngày 25/12 | 0 | 3 | Có đường ghi `ad_revenue` |
| AlienPet-2.0.0-13.aab, Production ngày 28/12 | 0 | 3 | Đã khớp cả ba mã với AdMob. Chỉ đo doanh thu khi có lượt hiển thị thật và đủ quyền |

Ba định dạng là banner, xen kẽ và video thưởng. Kiểm tra file chỉ xác minh cấu hình. Việc phân phối còn phụ thuộc nhóm tuổi, lựa chọn của người chơi, UMP và quảng cáo có sẵn. Xem [hướng dẫn kiểm thử của Google](https://developers.google.com/admob/android/test-ads).

## Công tắc và quảng cáo

Ảnh dưới đây chụp ở lượt kiểm tra đầu trên máy giả lập Android, trước khi xác nhận quyền. Bản sửa XP giữ nguyên màn này.

| Người lớn lần đầu | Tắt quảng cáo | Tắt đo lường | Tắt cả hai |
|---|---|---|---|
| [![Hai công tắc bật](privacy-first.png)](privacy-first.png) | [![Chỉ đo lượt chơi](privacy-ads-off.png)](privacy-ads-off.png) | [![Chỉ cho quảng cáo](privacy-analytics-off.png)](privacy-analytics-off.png) | [![Tắt cả hai](privacy-both-off.png)](privacy-both-off.png) |

Từ 18 tuổi, hai công tắc ở vị trí On khi mở bảng lựa chọn lần đầu. Người chơi có thể đổi từng mục, từ chối cả hai hoặc cho phép theo lựa chọn. Chỉ gửi quyền sau khi xác nhận. Không ghi đè lựa chọn đã lưu. Đã thử từ chối, đóng và mở game lại. Game tiếp tục intro, không khởi động Analytics hoặc yêu cầu quảng cáo. Dưới 18 tuổi và chưa xác định tuổi đều tắt hai dịch vụ.

Ở lượt cài mới trước khi sửa XP trên OPPO, lần khởi động đầu không có sự kiện dịch vụ trước xác nhận. Sau khi người chơi bật hai mục, quảng cáo xen kẽ sẵn sàng lúc 09:22:02, video thưởng sẵn sàng lúc 09:22:03. C01–C03 không có quảng cáo. Bảng thắng C04 có banner. Hai quảng cáo xen kẽ đầu tiên xuất hiện sau khi rời bảng thắng C04 và C06. Sau C05 và cặp bài tập đầu, game vẫn trong khoảng nghỉ sau video quà ngày. Bộ đếm yêu cầu 90 giây chơi và hai thao tác sau quảng cáo toàn màn hình.

### Đối chiếu trên máy giả lập

Đã chạy lại bảy kịch bản quyền và dịch vụ trên chính APK sửa XP bằng `PetPlayAndroid.py --side-by-side`. Cả bảy đều đạt. Các lượt xem video, đóng sớm và nhận thưởng ở cuối bảng được kiểm tra ở lượt APK trước khi thay điều kiện XP.

| Ca kiểm tra | Kết quả |
|---|---|
| Trẻ em, 13–17, không chọn tuổi, người lớn từ chối | Cả bốn trường hợp không khởi động dịch vụ quảng cáo hay đo lường |
| Chỉ Analytics | Gửi C04 thua laser, thử lại rồi thắng. Đúng thứ tự `level_start → level_end → level_fail → level_retry → level_start → level_end → level_complete`. Google phản hồi HTTP 204. Đây là sự kiện do kịch bản điều khiển, tách riêng khỏi các lượt chơi thật. |
| Chỉ quảng cáo | Banner 112 px, có sẵn quảng cáo xen kẽ và thưởng. Không có sự kiện chơi do game gửi. |
| Thu hồi quyền | Banner về 0, hai cờ dịch vụ tắt, sự kiện sau thu hồi không được gửi |
| Quảng cáo xen kẽ sau C04 | Hiện và đóng một lần, vào trang tiếp theo một lần, không tự cộng Drops |
| Xem đủ video thưởng sau C04 | [3 Drops tăng lên 6](campaign-result.png). Một lần nhận thưởng, không có quảng cáo xen kẽ chờ nối tiếp. |
| Đóng video quà ngày trước khi đủ thời gian | [Giữ nguyên 10 Drops đã nhận](skip-screen.png), có thể chọn xem lại. Không cộng thưởng. Lượt đã hiển thị vẫn tính vào hạn mức video. |

## Đo trên OPPO trước khi cập nhật XP

Máy chạy bản thử v21 từ 09:21. Người chơi hoàn thành 6 phòng và 11 trận tập. Ba lần xen kẽ xuất hiện khi rời C04, C06 và sau trận luyện thứ 10. Hai video xem đủ cho thêm 10 Drops ở quà ngày và bỏ qua một giấc ngủ. Mỗi lượt chỉ ghi một lần nhận thưởng. Đã đối chiếu 5 lần hiện banner, 3 lượt xen kẽ và 2 video thưởng. Đơn vị thử không ghi doanh thu thật.

Game ghi 126 sự kiện. Dịch vụ Analytics trên máy ghi nhận đủ 126 và nhận 109/109 phản hồi tải lên thành công. Mỗi lượt thắng có đúng bộ `level_start`, `level_end` và `level_complete`. Ảnh chụp số liệu DebugView lúc 09:30 có 13 bộ thắng và hai lượt nhận thưởng. Bốn lượt thắng tiếp theo được kiểm tra qua log phản hồi. Lượt chơi này chỉ có thắng, nhánh thua và thử lại được kiểm tra riêng trên giả lập.

Đo khoảng cách giữa các khung hình Unity đã hiển thị qua SurfaceFlinger trong khoảng từ sự kiện bắt đầu đến kết thúc từng lượt. Không gộp thời gian Home, chuyển cảnh và quảng cáo.

| Phạm vi | Giây lấy mẫu | FPS | p95 | Trên 50 ms | Trên 100 ms |
|---|---:|---:|---:|---:|---:|
| 6 phòng | 103,6 | 51,4 | 33,2 ms | 3 | 0 |
| 11 trận tập | 71,6 | 48,0 | 33,2 ms | 1 | 0 |
| Tổng 8.766 khoảng khung hình | 175,2 | 50,0 | 33,2 ms | 4 | 0 |

PSS cao nhất 429,8 MiB. C03 thấp nhất trong 6 phòng, 45,5 FPS. C01 có một khoảng 99,4 ms. Có khoảng gián đoạn 1,21 giây khi mở đầu trước khi chơi C01. Dữ liệu thời điểm hiển thị chưa xác định được nguyên nhân.

## Kiểm tra lên E2 trên cùng hồ sơ

| Màn | Trước cập nhật | Sau cập nhật |
|---|---|---|
| Evolution | [Chặn ở 5:32 / 10 phút](oppo-e1-old.png) | [Ready to evolve, 133 / 125 XP](oppo-e2-ready.png) |
| Details | [Đã đủ chỉ số và ngày nuôi](oppo-e1-details-old.png) | [11/7 trận, đủ mọi điều kiện](oppo-e1-details.png) |

Lượt 09:03 trước đó lên E2 chỉ 150 giây sau E1. Thử kéo dài bằng số phút tương tác ở v21 lại gây kẹt khi đã đủ mọi điều kiện khác. Bản v22 thay tiêu chí này ở mọi kỳ bằng [XP tích luỹ](../../../../Studies/PetLife/Assets/Model/README.md). Sau cập nhật, [Home](oppo-home-xp.png) giữ E1 ngày 2, đủ 65 điểm luyện, 98 Drops và 12 tinh thạch. Chọn Room 7 đang khoá dẫn thẳng tới nút giữ để tiến hoá. Game không tự tiêu tài nguyên.

Đã tạo riêng một hồ sơ bằng mã v21 với 6 phòng, 11 trận tập và 332 giây tương tác. Sau nâng cấp, bốn lần mở đều có 133 XP thay cho 119 XP, đủ điều kiện, không cộng lặp. C07 khoá trước khi tiến hoá và mở sau E2. Trên macOS, hai lượt intro đầy đủ và Skip đi qua E1, C04, Smash Lab và C05 với 80 XP. Lượt thứ ba giữ được đường lên E2 của hồ sơ cũ.

Trên OPPO, người chơi đã tự cho trứng nở lúc 09:49:54. Log ghi `pet_evolution` với `stage=2`, sau đó là `level_start` cho `pet_C07` lúc 09:50:30. Cả hai đều có phản hồi tải lên thành công. [Ảnh Room 7 trên máy](oppo-room-07.png).

## Mô phỏng tiến độ

Mỗi ngày chia hai phiên, ngủ mỗi tối. Một lượt thắng trong mô phỏng dài 60 giây để tính tiêu hao và hồi phục. Thời gian này không phải điều kiện tiến hoá. Các cột dưới là ngày đạt từng mốc tính sau phần mở đầu. Lựa chọn phòng và tỷ lệ thắng thực tế sẽ thay đổi kết quả.

| Lượt thắng mục tiêu mỗi ngày | E3 | E6 | E9 | E10 |
|---|---:|---:|---:|---:|
| 2 | 8 | 35 | 173 | 244 |
| 4 | 4 | 23 | 95 | 130 |
| 6 | 3 | 17 | 66 | 91 |
| 8 | 3 | 15 | 52 | 74 |
| 12 | 3 | 15 | 45 | 61 |

### Lượt tập cuối trước E2

Khi lần thắng vừa đủ XP mở E2, thẻ kết quả chỉ còn một nút tiến hoá. Bản sửa giao diện sau lượt chơi OPPO được kiểm tra trên bản chạy macOS với khung điện thoại và tablet. Nhấn nút này dẫn tới trang tiến hoá. Mức thưởng và điều kiện vào phòng 7 giữ nguyên.

[Thắng lượt cuối](last-win.png) · [Đủ XP lên E2](earned-e2.png) · [Khung tablet](tablet-reward.png)

## Chạy lại

`--side-by-side` tạo `Builds/AlienPet/GooglePlay/AlienPet-Test.apk` trong phiên build kế tiếp. Chỉ dùng với `--android --play qa`. Script kiểm tra riêng chữ ký APK, căn chỉnh, package, phiên bản, tên hiển thị, Home và 50 phòng trước khi dùng. Tên file có thể khác gói đã cài ở trên. Chữ ký QA phải khớp để cập nhật tại chỗ.

```sh
python3 Tools/build-pet-life.py --android --play qa --side-by-side --play-code 13 --play-version 2.0.0
bash Tools/Tests/PetPlay.sh
bash Tools/Tests/PetGrowth.sh
bash Tools/Tests/PetPlayer.sh growth-xp
bash Tools/Tests/PetGlassIntro.sh
bash Tools/Tests/PetTrainingEconomy.sh
bash Tools/Tests/PetTrainingEconomy.sh --session
```

Với bản macOS vừa build từ cùng mã nguồn, chạy `bash Tools/Tests/PetPlayer.sh intro`, `intro-tablet` và `intro-legacy`. Để dùng [kịch bản Android](../Live/README.md) trên máy giả lập, chọn đúng package `com.gravityboxlab.venom.pettest` cho Firebase debug và thêm `--side-by-side` vào lệnh `PetPlayAndroid.py`. Không thay đổi application ID của gói sản xuất.
