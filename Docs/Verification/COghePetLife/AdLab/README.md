# COghe · Ad Lab

[Giao diện trong game](review.html) · [Bố trí bệ trợ lực](../../../LevelDesign/COghe/PetFoundry/EARLY.md) · [Kế hoạch và thay đổi so với bản 02](../../../../PLANS/pet-life/campaign-ads/PLAN.md)

Ad Lab mô phỏng quảng cáo **Orbit Bloom** trực tiếp trên máy. Không gắn SDK quảng cáo, gửi dữ liệu, tạo doanh thu hay thu tiền. Bản thử giúp đánh giá thời điểm xuất hiện, mức độ gián đoạn và giá trị phần thưởng. Thời gian tải, tỉ lệ có quảng cáo và doanh thu thực tế cần đo riêng khi có nhà cung cấp.

## Photo Studio

[Xem bốn hoạt cảnh và so sánh hai phiên bản](PhotoStudio/index.html) · [Video Unity 14 giây](PhotoStudio/Studio.mp4) · [Ảnh xuất từ Studio](PhotoStudio/portrait.png) · [Kiểm tra](PhotoStudio/QA.md)

Với hồ sơ người lớn trong Ad Lab, sau khi hoàn thành hướng dẫn và đạt E2, vào **Album → Camera → Solo → Studio** khi không ủ hoặc mở trứng. Chọn một hình thái đã có trong Album, kể cả E0. Chạm vào khung để diễn lại. Dùng nút dưới bên trái để chuyển tiết mục. Nhấn **Freeze** để dừng chuyển động, vuốt ngang để đổi góc rồi nhấn **Save photo**. Nhấn **Play** để diễn tiếp. Nếu bật giảm chuyển động, Studio giữ khoảnh khắc chính và ẩn nút Freeze.

| Bộ ảnh | Hoạt cảnh | Quyền dùng thử |
|---|---|---|
| Original | Chân dung phòng thí nghiệm | Miễn phí, cho lưu ảnh |
| First Light | Star chase đuổi theo sao băng, Heart nova nhảy hai nhịp giữa vòng trái tim | Xem cả hai, mở khóa thử trên máy để lưu |
| Tide | Reef dance bơi cùng cá đuối, Bubble kiss thổi bong bóng từ miệng đến cá | Xem cả hai, mở khóa thử trên máy để lưu |

Ảnh PNG dọc 2:3 giữ ngoại hình và dấu mốc tiến hoá của COghe. Video minh họa ghép từ 4 lượt quay trong Unity Player trên Mac, mỗi lượt 105 khung hình. Âm thanh dùng các tệp hiệu ứng của game, đặt lại theo thời điểm phát. Game hiện lưu ảnh tĩnh. **Restore local** đọc quyền mở khóa thử trên thiết bị. Không có giao dịch thật.

## Xem nhanh cả 8 vị trí

Với hồ sơ người lớn đã hoàn thành hướng dẫn, vào **Home → Settings → Reward videos**. Chạm từng hàng để xem thử. Cột **Played / earned** đếm số video thực sự mở trong game và số lần đã nhận thưởng từ khi khởi động. Xem thử tại Settings không cộng bộ đếm, trừ hạn mức hoặc thay đổi tiến độ. Nếu không mở được bản xem thử, kiểm tra **Fill · On** trong Ad Lab.

| Vị trí | Cách thử trong game | Thưởng khi xem hết |
|---|---|---|
| Booster pad | Đáp xuống đúng bệ rồi đứng yên 3 giây. Thử C06 bệ 4 hoặc C08 bệ 2. | Tùy vật phẩm, dự báo 5 lần đáp, thêm 3 lớp khiên hoặc dùng 1/4 oxy gốc. |
| Campaign win | Từ C04, thắng và nhận Drops. Thử lấy đủ 3 sao để thấy **2× Drops** trên kết quả. | Nhận thêm đúng lượng Drops vừa kiếm, ví dụ 3 thành 6. XP giữ nguyên. |
| Mini game win | Hoàn thành bài luyện có thưởng rồi chọn nhân đôi ở màn kết quả. | Nhân đôi Drops và tinh thạch thực nhận. XP và chỉ số luyện tập giữ nguyên. |
| Low energy | Khi năng lượng dưới 6, mở bản đồ Campaign hoặc phần nghỉ ngơi. | +30 năng lượng, tối đa một lần mỗi ngày. Không chuyển ngày nuôi. |
| Sleep pod | Cho COghe ngủ khi thời gian còn lại dài hơn video. | Kết thúc giấc ngủ hiện tại và sang ngày nuôi tiếp theo. |
| Daily gift | Ở Home, chạm **Gift** rồi nhận 10 Drops miễn phí. | Thêm 10 Drops, tổng 20 trong ngày. |
| Safe return | Sau khi bị laser, cá cắn hoặc hết oxy, đợi hiện **Revive on ledge** nếu còn bệ an toàn. | Quay lại bệ hợp lệ gần nhất đã đi qua, tối đa một lần trong cùng vé. Có thể chọn Retry miễn phí. |
| Incubator | Từ E5, chọn **−5 min** khi còn ít nhất 300 giây ủ. | Bớt 300 giây trên đúng quả trứng đang ủ. |

Quà ngày và nạp năng lượng tính theo ngày UTC, độc lập với ngày nuôi. Khi video có thể chạy qua nửa đêm UTC, hai vị trí này tạm ẩn lựa chọn xem. Nút nhân đôi chỉ áp dụng trên màn kết quả hiện tại. Đóng video sớm sẽ giữ phần thưởng cơ bản.

## Thử bệ trợ lực và tần suất

1. Trên Mac mở `Builds/COghePetLife/COghe - Ad Lab.command`, trên iPhone dùng bản Ad Lab. Tiến độ thử lưu riêng trong `AdLab`. Khi tạo hồ sơ, chọn đúng nhóm tuổi. Người lớn có thể chọn **Try 30 rooms · E4** để vào ngay bản đủ phòng và đủ điều kiện ủ E5 hoặc **Play the demo from birth** để đi theo hướng dẫn.
2. C03 cho nhặt sức mạnh miễn phí. Ở C04, đáp xuống bệ 2. Thử kéo khi đang đếm rồi thả tại chỗ. Đồng hồ phải chạy lại đủ 3 giây. Chọn **Keep basic boost** để dành lượt nâng miễn phí. Nếu dùng **Use free charge**, nhận 5 lần dự báo điểm đáp ngay.
3. Vào C08, đáp bệ 2 và đứng yên đủ 3 giây. Nếu còn lượt miễn phí và đủ điều kiện xem, thử **Video ad · Save charge**. Sau khi xem hết, chọn **Resume**. Lượt miễn phí vẫn còn. Nếu đã dùng lượt miễn phí, chọn **Watch video ad**. Không cần chờ thêm 5 giây. Vật lý chỉ tạm dừng khi bảng lựa chọn mở, video chỉ phát khi bấm đồng ý.
4. Thử khiên ở C12 bệ 3 và bình oxy ở C16 bệ 2. Chọn giữ trợ lực cơ bản hoặc thử đóng video sớm. Kiểm tra số lớp khiên và chỉ báo tiêu hao oxy trước và sau Retry. Checkpoint luôn miễn phí.
5. Thử một lượt thắng Campaign từ C04, bỏ qua nhân đôi và rời màn kết quả. Nếu đủ điều kiện, quảng cáo xen kẽ sẽ hiện. Sau khi đóng quảng cáo xen kẽ đầu tiên, chọn **Not now** trên lời mời mua. Thắng hai bài Mini Games để kiểm tra nhịp Training.
6. Trong **Home → Settings → Ad Lab**, xem giới hạn, thời gian chờ và lý do bỏ qua. Chọn **Fill · Off** để mô phỏng hết quảng cáo. Nút **Video** đổi giữa 15, 30 và 6 giây. **Remove ads** mô phỏng mua một lần giá 2,99 USD, ẩn banner và xen kẽ, vẫn giữ video tự chọn. **Reset demo** đặt lại bộ đếm, lượt nâng và giao dịch thử, giữ tiến độ pet, tài nguyên và thời gian ủ.
7. Từ E2 có thể thử Studio ở **Album → camera → Solo → Studio**. Ảnh gốc miễn phí. Thử mở khóa và khôi phục First Light hoặc Tide trước khi bắt đầu ủ. Khi ủ E5, thời gian ban đầu là 6 phút nên nút trừ 5 phút chỉ xuất hiện trong phút đầu.

## Nhịp xuất hiện

| Vị trí | Điều kiện |
|---|---|
| Banner | Sau hướng dẫn từ E1 trên Home, Album, bản đồ, danh sách, thành tích, trang kết quả và một số trang chăm sóc còn đủ chỗ. Ẩn khi chơi trực tiếp, lúc ủ, chụp ảnh, khi có hộp thoại quảng cáo và ở kết quả C01–03. |
| Xen kẽ Campaign | Xét mỗi lượt thắng hợp lệ C04–30 khi rời kết quả. Thua, bỏ lượt, Retry, hướng dẫn và chơi tập không tính. |
| Xen kẽ Training | Xét mỗi hai bài thắng đã nhận thưởng, tính chung cả bốn môn. Bội số thưởng không tăng số bài. Lưu bài lẻ qua phiên. |
| Giới hạn xen kẽ | Sau quảng cáo toàn màn phải có 90 giây chơi chủ động và ít nhất hai hành động trước lần xen kẽ tiếp theo. Tối đa 4 lần/phiên, 10 lần/24 giờ. Vắng 30 phút bắt đầu phiên mới. |
| Nâng trợ lực | Từ C04 có một lượt nâng miễn phí ban đầu. Dùng xong, thắng ba phòng khác nhau từ C04 để nạp lại. Tích tối đa một lượt. Từ C06 có thể chọn xem video để giữ lượt miễn phí. |
| Video booster | Tối đa một đề nghị mỗi vé, ba video mỗi phiên và sáu trong 24 giờ. Nếu chưa mở video booster nào trong 24 giờ vừa qua, có thể xem lần đầu dù vừa có quảng cáo toàn màn khác. Các lần tiếp theo cần 90 giây chơi chủ động từ quảng cáo toàn màn gần nhất. |
| Tránh xem liên tiếp | Mở video booster trong lượt, hồi sinh thành công hoặc mở video nhân đôi lúc nhận thưởng sẽ loại xen kẽ cuối lượt tương ứng. |
| Ủ trứng | E1–E10 lần lượt chờ 15, 30, 90, 180, 360, 600, 900, 1.500, 2.400, 3.600 giây. Từ E5, nếu còn ít nhất 300 giây, có thể giảm 300 giây/lần, tối đa 1 lần ở E5, 2 ở E6, 3 ở các cấp sau. |
| Toàn bộ video thưởng | Tối đa tám/24 giờ, gồm cả video đã hiện nhưng bị đóng sớm. Chỉ cấp quà sau khi xem đủ. |
| Nhóm được bảo vệ | Dưới 18 tuổi hoặc chưa khai tuổi không có quảng cáo, mua thử hay lời mời trả tiền. Vẫn dùng được booster miễn phí và tiến hoá theo thời gian. |

Các hạn mức 24 giờ tính theo khoảng thời gian trượt. Thử đối chiếu [luật tần suất](../../../../Studies/PetLife/Assets/Model/PetAdPolicy.cs), [điều kiện phát video](../../../../Studies/PetLife/Assets/LifeRewardVideo.cs) và [cấp thưởng](../../../../Studies/PetLife/Assets/Model/PetRewards.cs).

## Kiểm tra lại

Từ thư mục gốc chạy các lệnh sau trên Mac có Unity.

```sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetAdPolicy.sh
bash Tools/Tests/PetRewards.sh
bash Tools/Tests/PetIncubation.sh
bash Tools/Tests/PetCampaign.sh
bash Tools/Tests/PetGlassIntro.sh
bash Tools/Tests/PetLife.sh
bash Tools/Tests/PetPlayer.sh ad-lab
bash Tools/Tests/PetPlayer.sh continuity
bash Tools/Tests/PetPlayer.sh ui
python3 Tools/build-pet-life.py --ios --ad-lab --ios-folder COghe-AdLab-iOS
```

### Phạm vi thử hiện tại

- 17/17 kịch bản quảng cáo trong Unity Player trên Mac đã đạt, gồm lượt chạy lại tablet. Có [36 ảnh giao diện](review.html). Bộ kiểm tra dùng tiến độ dựng sẵn, kết quả mô phỏng và thao tác kéo thả. Không dùng bộ đếm này để suy ra tỷ lệ xem của người chơi thật.
- Khi cửa sổ thử nghiệm mất tiêu điểm, trạng thái tạm dừng và giữ ngón có thể gián đoạn. Đã kiểm tra riêng thời gian trong nền và chạy lại bài giữ trên tablet. Giao diện và quay lại Campaign sau chăm sóc đều đạt ở hai kích thước khi cửa sổ hoạt động.

- Đã chạy 171 kiểm tra chính sách quảng cáo và 167 kiểm tra cấp thưởng. Các bộ kiểm tra khác gồm 430 về ủ trứng, 693 về ngày nuôi, 13.364 về Campaign, 9.258 về hướng dẫn, 211.163 về mô hình Pet Life.
- Bản thử iPhone 13 Pro Max được cập nhật tại chỗ từ 2026122209 lên 2026122210. Tên tệp, kích thước và thời gian sửa các tệp lưu trong Ad Lab giữ nguyên. Ảnh minh hoạ giao diện và kiểm tra tự động các vị trí thưởng chạy trong Unity Player trên macOS.

- `placements-ads` kiểm tra kết quả Campaign và Training, quà ngày, nạp năng lượng, giấc ngủ. Bài thử tạo sẵn kết quả rồi thao tác qua giao diện, kiểm tra không cộng thưởng sớm hoặc cộng trùng.
- Ba ca `bare-revive-ads`, `bare-fish-revive-ads` và `bare-air-revive-ads` thử hồi sinh ở C12 và C16 với laser, cá và cạn oxy. Mỗi vé chỉ được hồi sinh một lần.
- Tám ca bệ trợ lực dùng thao tác kéo thả trong C04, C06, C08–12 và C16. Ca `reserve-booster-ads` ở C08 đặt trước một lượt xen kẽ để kiểm tra quyền giữ lượt miễn phí khi chọn xem video đầu tiên. [Xem bố trí và chi tiết kiểm tra](../../../LevelDesign/COghe/PetFoundry/EARLY.md).

### Kiểm tra 8 vị trí trên iPhone 13 Pro Max · 22/12/2026

[Xem biểu đồ và kết quả](iPhoneRewardPads/index.html) · [Nhật ký sự kiện](iPhoneRewardPads/events.txt) · [Mốc thời gian](iPhoneRewardPads/timeline.csv)

- Bản đo 2026122211 dùng 5 hồ sơ E4 tạm. Bốn lượt đầu mở 10 video demo, 8 lần xem hết nhận đúng phần thưởng ở 8 vị trí và 2 lần đóng sớm không nhận thêm. Lượt riêng mở rồi đóng sớm 8 lần ở Gift, lần thứ 9 bị chặn và Energy cũng hết lượt.
- Trong chuỗi C01–04 và 4 bài tập, hai quảng cáo xen kẽ mở cách nhau 136,58 giây. Lần đầu khi rời kết quả C04, lần sau khi rời kết quả Bubble Dive. Lời mời Remove Ads tự động chỉ hiện sau lần đầu. Lần mở thủ công từ Settings thuộc hồ sơ thử ủ trứng.
- **Sai lệch còn tồn tại ở Recharge.** Sau khi đóng video, để yên Home 3,25 giây thì đồng hồ vẫn ở 90. Bấm mặt trăng rồi giữ nguyên bảng chọn Sleep/Sunlight 5,25 giây, đồng hồ từ 90 còn 85. [TickAdPolicy](../../../../Studies/PetLife/Assets/LifeAdLab.cs) đang tính cả [bảng chọn nghỉ](../../../../Studies/PetLife/Assets/LifeCare.cs) là thời gian phơi nắng. Khi sửa cần loại trừ `choosingRest` khỏi `Page.Sun`, rồi kiểm tra lại cả lúc đứng ở bảng chọn và lúc vào phơi nắng.
- Đã cài lại tại chỗ bản chơi 2026122210. Trước khi mở lại game, đối chiếu SHA-256 của cả bốn tệp lưu đều khớp với trước khi đo.

### Kết quả lịch sử trước bản 8 vị trí

[Đo trên iPhone 13 Pro Max](iPhone/index.html) · [Nhật ký và giới hạn phép đo](iPhone/README.md). Các số liệu, ảnh và mã bản dựng dưới đây thuộc lượt thử cũ với hai vị trí video.

- 167 kiểm tra quy tắc quảng cáo, 430 kiểm tra ủ và cấp thưởng, 13.364 kiểm tra Campaign, 9.258 kiểm tra hướng dẫn và 211.163 kiểm tra mô hình Pet Life đều đạt.
- 10 lượt kiểm tra trong Unity Player macOS đạt. Có lưu và mở lại E4, các nhóm tuổi, hết quảng cáo, 30 quyền vào phòng, xem thử và luồng kết quả ở 430×932, 375×667 và 768×1024, thử C09, C10, C11, C12, C16 và Studio. C09 dùng nâng miễn phí. C10 khởi tạo riêng sổ quảng cáo đã dùng lượt miễn phí và đủ thời gian nghỉ. Cả hai dùng thao tác kéo thả qua các chốt để kiểm tra thẻ. Bài kiểm tra tần suất dùng kết quả thắng và đồng hồ giả lập có kiểm soát. Không suy ra rằng cả 30 phòng đều đã được chơi hết trong lần này.
- iPhone 13 Pro Max đã cập nhật tại chỗ từ 2026122208 lên 2026122209 và mở được game. Đối chiếu tệp trước và sau cho thấy tiến độ, lượt miễn phí và bộ đếm quảng cáo còn nguyên. Các ảnh và kiểm tra nhận thưởng trên đây chạy bằng Unity Player macOS.
- Chế độ thường qua kiểm tra giao diện và tiếp tục chơi trên hai kích thước, cùng các bài kiểm tra khiên C12, nước C16 và Retry C18.
- iPhone 13 Pro Max đã cài và mở bản thử 2026122205 tại vị trí ứng dụng thử. Xác nhận tiến trình chạy và hai tệp lưu mới trong AdLab. Dung lượng và thời gian sửa của hai tệp tiến độ cũ không đổi. Các ảnh ở trên được chụp từ Mac.
