# Alien Pet · Google Play 2.0.0 (13)

[Ảnh so sánh trong game](review.html) · [Ghi chú cửa hàng và quyền riêng tư](GOOGLE_PLAY.md) · [Kịch bản Ad Lab trước đây](../../../../PLANS/pet-life/campaign-ads/PLAN.md)

## Phạm vi bản Android

**Cập nhật 28/12.** Đã tạo lại [AAB gửi Google Play](GOOGLE_PLAY.md) bằng `--play production` với ba đơn vị AdMob thật, sau khi [kiểm tra XP trên OPPO](../Oppo20261228/README.md). Bản này dùng XP thay cho số phút tương tác ở E1–E10. `--play qa` và `--play internal` chỉ chứa đơn vị thử, kể cả khi đưa file sang track khác.

Cập nhật cùng hồ sơ `com.gravityboxlab.venom` và cùng chứng chỉ tải lên với 1.0.9 (12). Gói phát hành dùng bản Pet Life thông thường, bắt đầu từ chọn tuổi và intro. Không có mở khóa thử, mua thử, lời mời Remove Ads, khôi phục mua hàng hay thư viện Billing. Hai bộ ảnh First Light và Tide chỉ cho xem trước. Giữ nguyên Ad Lab độc lập để thử nghiệm về sau.

Bản cũ và Pet Life có quy tắc tiến triển khác nhau. Bản mới ghi vào thư mục `PetLife`, giữ lại tệp cũ và bắt đầu một hành trình riêng. Điểm, Drops, phòng đã qua và lựa chọn quyền của Escape Puzzle không được tự động chuyển. Không gỡ bản cũ khi kiểm tra cập nhật.

| Thành phần | Gói Google Play |
|---|---|
| Đầu ra tại máy build | `Builds/AlienPet/GooglePlay/AlienPet-2.0.0-13.aab` |
| Kiến trúc | ARM64, IL2CPP, min SDK 26, target SDK 36, 51 scene |
| Quảng cáo | Google Mobile Ads 25.6.0, UMP 4.0.0, đơn vị Android hiện có của Alien Pet |
| Đo lường | Google Analytics for Firebase 24.0.0, dự án `coghe-57f21`, ứng dụng Android hiện tại |
| Luồng phân phối | Đã gửi Production ngày 28/12/2026. Chưa đo doanh thu thật tại thời điểm gửi |

## Ai nhìn thấy gì

Bản thử OPPO ngày 28/12 dùng hai công tắc On trong phần thiết lập ban đầu cho người lớn. Người chơi có thể tắt riêng từng công tắc trước khi bấm nút cho phép hoặc chọn Decline both. Chỉ lựa chọn đã xác nhận mới được chuyển tới dịch vụ. Khi vào lại Settings, giữ nguyên lựa chọn đã lưu. Ảnh và chữ ký gói ngày 25/12 ở dưới thuộc lần kiểm tra trước. [Đối chiếu ngày 28/12](../Oppo20261228/README.md).

| Lựa chọn trên thiết bị | Đo lượt chơi | Quảng cáo |
|---|---|---|
| Chưa chọn tuổi, không khai tuổi, dưới 13, 13–17 | Tắt | Tắt |
| 18+ chưa xác nhận, bấm Back hoặc từ chối cả hai | Tắt | Tắt |
| Chỉ bật Gameplay analytics | Có | Tắt |
| Chỉ bật Non-personalized ads | Tắt | Theo lựa chọn quyền quảng cáo ở khu vực đó |
| 18+ bấm Allow both | Có | Theo lựa chọn quyền quảng cáo ở khu vực đó |

Người chơi vào **Settings → Privacy** để đổi từng lựa chọn rồi nhấn **Done**. Không suy ra quyền quảng cáo từ Analytics. Không chạy Tenjin, Unity Ads, yêu cầu quyền GAID hoặc gửi mã nhận dạng quảng cáo cho Analytics. Ở chế độ chỉ quảng cáo, thư viện đo lường có thể được nạp để đặt trạng thái tắt. Việc đó không cấp quyền chia sẻ sự kiện chơi.

Gói bỏ hai trình khởi tạo tự động của Firebase và AdMob, mặc định từ chối mọi phạm vi lưu trữ. Khi bật Analytics, chỉ `analytics_storage` được cấp. Game lưu bằng chứng lựa chọn tại `getNoBackupFilesDir()` và đối chiếu với hồ sơ thú cưng. Thiếu bằng chứng sau khi khôi phục dữ liệu sang thiết bị khác thì cả hai dịch vụ vẫn tắt. [Cơ chế sao lưu của Android](https://developer.android.com/identity/data/autobackup).

Sau khi người lớn bật quảng cáo, UMP cập nhật thông tin quyền. Chỉ yêu cầu quảng cáo khi SDK cho phép, cấu hình nội dung G và không cá nhân hóa. Trong khu vực áp dụng TCF, game còn kiểm tra quyền lưu trữ trên thiết bị và lựa chọn Google Advertising Products. Nếu người chơi từ chối ở hộp thoại Google, game không gửi cả yêu cầu quảng cáo giới hạn. Vẫn có thể mở **Google ad privacy** trong Settings để đổi ý. [Cách Google đọc tín hiệu TCF](https://developers.google.com/admob/android/privacy/gdpr) và [quảng cáo giới hạn](https://support.google.com/admob/answer/10105530?hl=en).

## Vị trí và tần suất

- Banner tự thích ứng dành chỗ dưới giao diện từ E1 tại Home, menu, bản đồ, một số màn kết quả và phòng đủ chỗ. Ẩn khi điều khiển, hướng dẫn, có hộp thoại, ngủ, ủ trứng, chụp ảnh hoặc chưa tải được.
- Xen kẽ được xét khi rời màn thắng Campaign từ C04 hoặc sau mỗi hai lần hoàn thành luyện tập. Giữa hai lần cần 90 giây chơi chủ động và hai thao tác theo quy tắc game. Giới hạn bốn lần mỗi phiên, mười lần trong 24 giờ. Sau 30 phút không hoạt động tính phiên mới. Không dồn lần bị bỏ qua vào màn sau.
- Video là lựa chọn riêng của người chơi. Giới hạn tám lượt mở trong 24 giờ, kể cả đóng sớm. Riêng nâng booster tối đa ba video mỗi phiên và sáu trong 24 giờ. Không tự phát khi đứng ở bệ. Có thể giữ trợ lực cơ bản và tiếp tục chơi.
- Chỉ nhận thưởng khi Google báo đã kiếm được thưởng cho đúng lượt đang hiện. Đóng, nhấn vào quảng cáo, lỗi tải, callback cũ, callback lặp hay đồng hồ hết thời gian đều không tự cấp thưởng. Không chồng xen kẽ lên video thưởng của cùng lượt.

| Vị trí | Chứng cứ từ thử nghiệm có quảng cáo Google gắn nhãn Test Ad |
|---|---|
| `daily_gift` | 10 → 20 Drops. Đóng sớm giữ 10 |
| `campaign_win` | C04, 3 → 6 Drops, vẫn 21 XP |
| `training_win` | Smash Lab, 15 → 30 Drops, 3 → 6 tinh thạch, giữ +2 XP, +12 Strength và +3 Endurance |
| `boost` | Khiên thêm ba lần đỡ, không tiêu lượt nâng miễn phí |
| `revive` | Sau laser ở C12 trở về bệ an toàn, vẫn 94 năng lượng |
| `energy` | 3 → 33 năng lượng |
| `sleep` | Hết giấc, sang ngày 4, 3 → 100 năng lượng |
| `incubator` | E4 → E5 giảm 300 giây cộng với thời gian đã trôi khi xem |

## Đọc số lượt chơi trong Firebase

1. Lọc ứng dụng Android, phiên bản `2.0.0`, `build_channel=store` khi đã có dữ liệu. [DebugView](https://firebase.google.com/docs/analytics/debugview) phục vụ kiểm tra theo thời gian thực. Dữ liệu gỡ lỗi không đại diện lưu lượng cửa hàng.
2. Đếm `level_start` theo `campaign` và `level_id`. Campaign có `pet_campaign` và mã `pet_C01` đến `pet_C50`. Mini game có `pet_arcade`, mã bắt đầu `pet_G`. Bài tập còn lại có `pet_training`, mã bắt đầu `pet_T`.
3. Mỗi lần thắng có `level_end` với `outcome=win` và `level_complete`. Thua có `level_end` với `outcome=lost` và `level_fail`. Chọn một nhóm để tính, không cộng hai nhóm. `level_retry` tham chiếu lượt cũ, lượt tiếp theo có mã mới. Hồi sinh ghi `reason=revive`. Rời bài ghi `level_abandon` khi game nhận được thao tác rời. Tắt cưỡng bức có thể không có sự kiện kết thúc.
4. Đo tỷ lệ thắng trên các lượt đã có kết quả bằng số `level_complete` chia cho tổng `level_complete` và `level_fail`. Để đo từ lúc bắt đầu, chia cho `level_start` rồi tách bỏ cuộc và lượt đang chơi. Khi có dữ liệu thô, dùng `attempt_id` để nối sự kiện, tránh đăng ký chuỗi ngẫu nhiên này làm chiều báo cáo có quá nhiều giá trị.
5. Đối chiếu `reason`, `duration_seconds`, `replay`, `attempt` và `game_name`. Thời gian chơi loại trừ lúc tạm dừng, ứng dụng ở nền hoặc xem quảng cáo. `pet_run_resume` giúp nhận biết ván được mở lại.
6. Theo dõi `tutorial_begin`, `tutorial_complete`, `pet_care`, `pet_evolution`, `daily_gift`, `style_inject`, `style_rinse`, `drops_earn` và `drops_spend`. `item_buy` dùng Drops trong game, không phải doanh thu mua hàng.
7. Phân tích vị trí bằng `ad_show`, `ad_tap`, `ad_load_fail`, `ad_fail`, `ad_closed`, `ad_complete` và `rewarded_earned`. Sự kiện chẩn đoán `ad_revenue` chỉ phát từ callback OnPaid của bản thật được phép đo, có `value`, `currency`, `precision`, nguồn, định dạng và vị trí. Không cộng với `ad_impression` tự động. Đối soát bằng báo cáo AdMob.

**Giới hạn mẫu**. Các lượt chơi của nhóm 9–15 tuổi, người không khai tuổi hoặc từ chối Analytics không có trong thống kê. Số liệu Firebase không phải tổng số lượt cài của Google Play. Nhóm chỉ bật quảng cáo không gửi sự kiện chơi hay sự kiện doanh thu tùy chỉnh đến Firebase.

## Kiểm tra tại máy ngày 25/12/2026

[Kết quả rút gọn và SHA-256](checks.json) chỉ lưu tên ca, số đếm và kết quả. Không lưu ID phiên chơi, thông tin đăng nhập, log thiết bị hay khóa ký ở đây.

| Nhóm | Kết quả |
|---|---|
| Logic | 12 bộ kiểm thử qua. Có 119.043 kiểm tra trong PetPlay, 777 ca tín hiệu TCF, 501 kiểm tra thưởng, 177 kiểm tra quy tắc quảng cáo và 22.969 kiểm tra Campaign |
| Android | Android 11, 13 và 16 trên máy giả lập ARM64. Mỗi máy thử dưới 13, 13–17, không khai tuổi, tắt cả hai, chỉ Analytics, chỉ quảng cáo và thu hồi quyền |
| UMP | Dùng tùy chọn giả lập EEA của Google. Từ chối không tải quảng cáo. Cho phép lại từ Settings tải banner, xen kẽ và video. Từ chối lần hai hủy cả ba, không bật Analytics |
| Firebase | Đã thấy ở DebugView mã `pet_C04`, lý do `laser`, bốn lần vào, bốn kết thúc, hai thua, hai chơi lại và hai thắng. Thử thêm vào chính C01 bằng thao tác chạm, qua màn, khởi động lại, bỏ bài và chơi lại mini game |
| Kết nối | Không có mạng thì vẫn chơi được. Khi kết nối lại, ba định dạng quảng cáo thử tải được. Android 11 với Play services 20.18.17 chặn gửi trong điều kiện quyền chặt. Cùng máy khi Play services lên 26.49.34 đã gửi đủ chuỗi và nhận HTTP 204, không cấp thêm quyền quảng cáo |
| Cập nhật | Android 11 đi từ 1.0.9 đã hoàn thành C01, bật Analytics tới bản 2.0.0 gồm hai APK theo thiết bị. Bảng quyền mới có cả hai công tắc tắt. Tablet Android 16 dùng APK tổng hợp, sau khi mở lại vẫn ở C02 của Pet Life, tệp đánh dấu giữ nguyên SHA-256. Cả hai giữ UID và thời gian cài đầu |
| Kiểm tra gói | bundletool validate, chữ ký, application ID, versionCode, target SDK, manifest sau hợp nhất, ba mã đơn vị đúng kênh, không có Billing, không có khởi tạo tự động, kiểm tra thư viện ARM64 và căn trang 16 KB |

**Giới hạn kiểm chứng**. Gói tải lên dùng chứng chỉ thật. Bundletool ký lại các APK cục bộ bằng cùng khóa debug cho bản cũ và mới để thử Android. Chưa cài từ máy chủ Play cho bản này. Các lượt quảng cáo dùng [đơn vị thử của Google](https://developers.google.com/admob/android/test-ads), không bấm liên kết quảng cáo, không tạo doanh thu thử. Các tình huống được dựng sẵn bằng hồ sơ trong bộ nhớ trên máy giả lập, điều khiển xem và đóng dùng UI thật của SDK. Thiết bị thật, độ phủ quảng cáo ở từng nước, doanh thu và quá trình phân phối của Play cần đối chiếu sau. Nếu thiết bị có Play services rất cũ, xem [cách cập nhật](https://support.google.com/googleplay/answer/9037938?hl=vi).

## Chạy lại

Chạy từ thư mục gốc. Dùng Unity 6000.3.19f1 có Android Build Support và OpenJDK, Android SDK, Python 3, Mono và csc. Máy đóng gói cần cấu hình khóa tải lên cũ bên ngoài Git. Các lệnh clip, iOS, Ad Lab và Android cục bộ cũ vẫn hoạt động tách biệt. Chỉ `--android --play production` tạo AAB phát hành với AdMob thật.

```sh
bash Tools/Tests/PetPlay.sh
python3 Tools/build-pet-life.py --android --play qa
python3 Tools/build-pet-life.py --android --play production --play-code 13 --play-version 2.0.0
```

APK QA có tên `PetLife-services-qa.apk`, dùng đơn vị thử. Trên máy giả lập chỉ dành cho QA, đã cài APK này, thay số máy nếu cần. Đặt Android ở chế độ gỡ lỗi Firebase trước khi bắt đầu và tắt khi kết thúc.

```sh
SERIAL=emulator-5572
adb -s "$SERIAL" shell setprop debug.firebase.analytics.app com.gravityboxlab.venom
adb -s "$SERIAL" shell setprop log.tag.FA VERBOSE
adb -s "$SERIAL" shell setprop log.tag.FA-SVC VERBOSE
python3 Tools/Tests/PetPlayAndroid.py --device "$SERIAL"
adb -s "$SERIAL" shell setprop debug.firebase.analytics.app .none.
adb -s "$SERIAL" shell setprop log.tag.FA INFO
adb -s "$SERIAL" shell setprop log.tag.FA-SVC INFO
```

Để thử [biểu mẫu EEA của UMP](https://developers.google.com/admob/android/privacy) trên hồ sơ người lớn tạm thời, dùng hai tham số `-e pet_case adsonly --ez pet_eea_test true` khi khởi chạy Activity trên máy giả lập QA. Luồng này không đi vào AAB. Biến thể `--play internal` ký AAB với đơn vị thử, dùng mã riêng rồi phải tăng mã lần nữa cho Production. Nếu thử chính gói Production, đăng ký thiết bị thử trước trong AdMob và không tương tác với quảng cáo thật.
