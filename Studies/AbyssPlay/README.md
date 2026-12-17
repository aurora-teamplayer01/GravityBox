# COghe · Đèn vực sâu trong màn Slime

[Bảng so sánh trong phòng chơi](../../Docs/Verification/COgheAbyssPlay/review.html) · [Phòng nuôi](../Abyss/README.md)

Chạy `python3 Tools/build-abyss-play.py` từ gốc dự án trên macOS có Unity 6000.3.19f1. Công cụ lấy có chọn lọc mã và tài nguyên Slime ở commit `8223e30e9354100915e439121fa9e1d95ab98720` bằng git archive. Cần commit này trong kho Git cục bộ. Thư mục `Artifacts/AbyssPlayUnity` là bản dựng tạm, có thể bị ghi đè. Ứng dụng nằm ở `Builds/COghePetLife/COghe - Abyss Play.app`.

## Cách thử

- **1 / 2 / 3** mở S1 (bật và bám kính), S5 (chui khe), S6 (nảy trên dải xanh). Nhấn trong vùng chơi, kéo ngược hướng muốn bật rồi buông. **R** thử lại, **P** tạm dừng.
- **A** chọn thân có lớp da định hình và đầu tạo sẵn. **B** chọn bề mặt dựng từ 32 hạt Slime. Hai ô phóng to luôn hiển thị hai cách tạo hình của cùng một thời điểm khi bật so sánh. **V** ẩn hoặc bật hai ô khi đã thả tay.
- **E** đổi mốc E0, E3, E9. **X** hiện 32 tâm vật lý và các liên kết trên sân. Hạt màu cam đang bám. Thử đổi A/B khi đang giữ cú kéo hoặc tạm dừng.
- S1, S5 và S6 vẫn là ba scene Slime Trial. Chỉ có trong bản dựng riêng. Chúng dùng chung bộ điều khiển, quỹ đạo, vị trí lỗ, các mặt kính và vật liệu gốc. Bản thử giữ kết quả sau khi thắng, tắt lưu tiến trình và cho phép thả ngoài vùng chơi sau khi đã bắt đầu kéo ở bên trong.

## Phạm vi

`Cloud` đọc cơ thể thật trong màn chơi và đưa cả hai bộ vẽ về cùng hệ toạ độ. Phần A dùng đầu và lưới cổ của bản thử Đèn vực sâu đầu tiên, đặt trong khung kích thước cơ thể khi chơi. Phần B dùng `LiquidField` của bản Liquid với bán kính ảnh hưởng lấy từ cấu hình vật lý của màn. Mỗi mẫu chính tương ứng một hạt thật. Mẫu phụ nội suy dọc liên kết khi hạt xa nhau. Cấu trúc đầu và cổ giữ tư thế trong phòng nuôi không sinh lực ở sân tập. Mắt, miệng và màng vây theo tư thế lúc chơi. Các chi chỉ dùng để biểu diễn, không kích hoạt đệm hay chặn cửa. Không có táo, cho ăn, tăng XP hay ghi dữ liệu nuôi thú trong ba phòng này.

## Chạy kiểm tra

Truyền biến môi trường `ABYSS_PLAY_QA` là đường dẫn tuyệt đối tới thư mục ảnh khi mở tệp `Contents/MacOS/Abyss Play`. Bộ kiểm tra gọi đường nhập con trỏ của Slime, tự qua ba phòng và thoát. Các tuỳ chọn gồm `ABYSS_PLAY_STYLE=A` hoặc `B`, `ABYSS_PLAY_STAGE=0`, `3` hoặc `9`, `ABYSS_PLAY_FPS=30` (mặc định 60), `ABYSS_PLAY_RETRY=1` cho cú thả ngoài và thử lại, `ABYSS_PLAY_MOVIE=1` cho chuỗi khung phim. Nhịp mô phỏng cố định dùng để đối chiếu, không phải phép đo hiệu năng.


Dùng `ABYSS_PLAY_XRAY=1` để xem hạt, `ABYSS_PLAY_SINGLE=1` để ẩn hai ô phóng to hoặc `ABYSS_PLAY_SWAP=1` để kiểm tra đổi lớp da khi đang bay. Trong chế độ QA, mỗi khung kiểm tra vị trí và vận tốc của cả 32 hạt trước và sau phần vẽ. Kết quả nằm ở các dòng `ABYSS_PLAY_COMPARE`.

## Bản chơi chuyển hình

[Xem Đèn vực sâu khi nghỉ, bay và bám lại](../../Docs/Verification/COgheAbyssShift/review.html)

Chạy `python3 Tools/build-abyss-play.py --hybrid` để tạo `Builds/COghePetLife/COghe - Abyss Shift.app`. Có thể giữ bản A/B và bản này cạnh nhau. Chọn mốc bằng E, xem hạt vật lý bằng X, bật hoặc tắt ô phóng to bằng V. Các phím 1, 2, 3, P và R như bản A/B. Chưa lưu kết quả chơi.

Bản này dùng chung kích thước, vị trí nghỉ và sắc tố của các cụm đầu, cổ, đế với phòng nuôi qua `Anatomy.cs`. `HybridSkin` đọc các hạt của Slime để đặt chân, tìm mặt bám và đo chuyển động. Hình thái nghỉ là tư thế đồ họa, vì thế tâm hạt thật có thể ở thấp sau khi đi qua hầm. Khi bật, trọng số của tư thế nghỉ giảm và trọng số của 32 điểm đang mô phỏng tăng trong cùng trường mật độ. Vây và râu thu vào đầu. Khi bay tự do, phần hiển thị được làm tròn và có một đuôi mực ngắn theo quán tính. Sát mặt kính và trong khe, bề mặt lấy hình trực tiếp từ các hạt và liên kết. Sau khi dừng, COghe chỉ lên dáng khi đủ chỗ và có điểm bám. Không thêm thân vật lý, collider, lực, điều kiện thua hay nhánh phụ thuộc số màn.

Để chạy bộ kiểm tra, dùng hai biến `ABYSS_PLAY_HYBRID=1` và `ABYSS_PLAY_QA` khi chạy `Contents/MacOS/Abyss Shift`. Bộ kiểm tra ghi thêm `ABYSS_PLAY_PHASE` và `ABYSS_PLAY_HYBRID`. Giới hạn thời gian là tham số của bài thử. Game chỉ nhận lệnh kéo thả và kết quả của mô phỏng như lúc chơi bình thường.

## Thử tiến hóa E0–E9

[Bảng ảnh và kết quả](../../Docs/Verification/COgheAbyssEvolution/README.md) · [Phòng so sánh](../../Docs/Verification/COgheAbyssEvolution/review.html)

Dựng từ gốc kho trên macOS. Lệnh này tạo ứng dụng riêng và dùng lại dự án Unity tạm của Slime. Các phép đo hình cần Python 3.10 trở lên, ffmpeg và màn hình chạy Metal. Mỗi lệnh chụp tạo tiến trình rồi tự đóng.

```sh
python3 Tools/build-abyss-play.py --evolution
app="$PWD/Builds/COghePetLife/COghe - Abyss Evolution.app/Contents/MacOS/Abyss Evolution"
out="$PWD/Artifacts/EvolutionCheck"
mkdir -p "$out"
csc -nologo -r:System.Numerics.dll -out:"$out/Lineage.exe" Studies/AbyssPlay/Assets/Lineage.cs Studies/AbyssPlay/Assets/StudyHistory.cs Tools/Tests/AbyssLineage.cs
mono "$out/Lineage.exe"
ABYSS_PORTRAITS="$out/detail" "$app" -screen-fullscreen 0 -screen-width 480 -screen-height 840 -logFile "$out/detail.log"
python3 Tools/abyss-shape-check.py "$out/detail" --output "$out/detail.json"
ABYSS_POPULATION=1 ABYSS_PORTRAITS="$out/population" "$app" -screen-fullscreen 0 -screen-width 480 -screen-height 840 -logFile "$out/population.log"
python3 Tools/abyss-population.py "$out/population" --output "$out/population.json"
ABYSS_POPULATION=peers ABYSS_PORTRAITS="$out/peers" "$app" -screen-fullscreen 0 -screen-width 480 -screen-height 840 -logFile "$out/peers.log"
python3 Tools/abyss-population.py "$out/peers" --peers --output "$out/peers.json"
ABYSS_LAB_PROOF="$out/panel" "$app" -screen-fullscreen 0 -screen-width 720 -screen-height 1280 -logFile "$out/panel.log"
ABYSS_PLAY_COURSE=7 ABYSS_PLAY_STAGE=9 ABYSS_PLAY_NUMBER=0 ABYSS_PLAY_CARE=0 ABYSS_PLAY_QA="$out/slime" ABYSS_PLAY_HYBRID=1 ABYSS_PLAY_FPS=60 "$app" -screen-fullscreen 0 -screen-width 720 -screen-height 1280 -logFile "$out/slime.log"
```

Tên các lượt trong [nhật ký](../../Docs/Verification/COgheAbyssEvolution/results.txt) lần lượt ghi mã lịch tập, kỳ tiến hóa, số cá thể tính từ 0, lịch chăm và nhịp mô phỏng.

### Phiên bản phân hóa hình thể

Lệnh `--evolution` hiện dựng [bản 11 hình thể](../../Docs/Verification/COgheAbyssSpecies/README.md) vào cùng đường dẫn ứng dụng. Gói ZIP của lượt thử trước vẫn giữ riêng. Lựa chọn của bản mới nằm dưới khóa `EvolutionStudy.species.v1`. Các bước đo ở trên dùng được cho cả bản mới. Sau khi chụp bằng `ABYSS_PORTRAITS`, chạy thêm lệnh sau để so bóng từng môn và bốn mức luyện tập.

```sh
python3 Tools/abyss-family-check.py "$out/detail" --output "$out/families.json"
```

Có thể thêm `--before Artifacts/AbyssEvolutionRuns/final` nếu máy còn bộ bóng gốc của lần thử trước. Xem kết quả đối chiếu đã lưu trong [families.json](../../Docs/Verification/COgheAbyssSpecies/families.json). Nút MIX hoặc M và Shift + M đổi phân bố lượt thắng ở bốn môn thuần từ E1. Tỷ lệ trên nút là trọng số tính từ hồ sơ, có thể thay đổi khi cộng lượt bằng tay. Các thiết lập thử tự động có thể dùng `ABYSS_PLAY_MIX=0` đến `3`. Chế độ `ABYSS_LAB_PROOF` kiểm tra từ trạng thái mặc định.

## Đèn vực sâu · E7–E9, thử trên điện thoại

[Thư viện 11 họ](../../Docs/Verification/COgheAbyssCrown/review.html) · [Cách đọc kết quả](../../Docs/Verification/COgheAbyssCrown/README.md)

Bản **Abyss Evolution** chạy độc lập với game phát hành. Vào Lab chọn họ và chuyển E6 → E7 → E8 → E9 để xem 64 → 72 → 80 → 96 điểm. Kéo ngang chân dung để xoay. Bấm Play with COghe để thử ở S1, S5, S6. Trên điện thoại mặc định thu khung Close-up, có thể mở lại. X-ray chỉ hiện 32 hạt điều khiển. Khi nghỉ, cả vây và giáp có chuyển động riêng. Khi hóa lỏng hoàn toàn, toàn bộ các chuỗi phụ ngừng mô phỏng và ẩn đi. Số hạt tính cả phần lõi và các điểm tự do, loại trừ gốc neo, đỉnh lưới và mẫu nội suy.

Trong thư mục gốc, dùng Unity đúng phiên bản dự án cùng bộ hỗ trợ build tương ứng.

```sh
python3 Tools/build-abyss-play.py --evolution
python3 Tools/build-abyss-play.py --evolution --android
ABYSS_IOS_TEAM="$TEAM" ABYSS_IOS_DEVICE="$PHONE" bash Tools/build-abyss-iphone.sh
```

Android ARM64 dùng khóa thử và mã ứng dụng riêng `house.suri.coghe.abyss.evolution`. iOS dùng cùng mã cho ứng dụng riêng, cần team ký và iPhone ghép đôi. Không có cửa hàng hay sản phẩm thật trong bản thử. Không mở project game đang phát hành để build các mẫu này.

### So hiệu năng trên cùng máy

Mỗi lượt gồm 6 đoạn, mỗi đoạn bỏ 90 khung khởi động và lấy 300 khung. Bốn đoạn E9 theo thứ tự Bastion, Ironjaw, Inkbloom, Silkwing, sau đó Bastion E6 và Bastion E9 trên S1. Đoạn S1 dùng hai cú kéo qua đường nhận thao tác của game. Xem dòng ABYSS_TRIAL để biết số cú nhận được và số hạt thoát. Chế độ soak lặp khoảng 20 phút, S1 giữ tư thế nghỉ để quay lại Lab. Bề mặt nghỉ, lưới vây, khung cận cảnh và tối ưu camera cùng đổi trong phép đo này nên không quy toàn bộ chênh lệch cho số hạt.

- `before` khôi phục hình và chi phí của mẫu 64 điểm. `auto` dùng cấu hình thật trên thiết bị và bật theo dõi khung trễ. `mobile` và `eco` ép hai mức chất lượng để chẩn đoán, không tự điều chỉnh. `ABYSS_BUDGET=mobile` trên Mac cho phép thử chất lượng khi chơi hoặc xuất ảnh.
- `fps` là nghịch đảo thời gian khung trung bình. `p95` và `p99` là khoảng cách giữa các khung hình theo đồng hồ thực, tính bằng ms. `cpu50` và `cpu95` đo thời gian thực của khối cập nhật tạo hình và giao diện trong LateUpdate, bao gồm thời gian chờ lệnh dựng hình. `gc` là số lần thu gom thế hệ 0. `allocMB` là bộ nhớ Unity đang dùng cuối đoạn, không đo số byte cấp phát mỗi khung.
- Bài đo không bật captureFramerate và không lưu lịch sử mẫu nuôi. Nên giữ máy ở tiền cảnh, không chạm khi đo. Khởi động lại ứng dụng bình thường sau lượt đo iOS.

```sh
bash Tools/abyss-iphone-bench.sh "$PHONE" before
bash Tools/abyss-iphone-bench.sh "$PHONE" auto
# Android, chạy từng lượt riêng rồi lấy dòng Unity ABYSS_MEASURE trong logcat
id=house.suri.coghe.abyss.evolution
adb shell am start -S -n "$id/com.unity3d.player.UnityPlayerGameActivity" --es abyssBench auto
# Trên macOS
ABYSS_BENCH=mobile "Builds/COghePetLife/COghe - Abyss Evolution.app/Contents/MacOS/Abyss Evolution" -screen-fullscreen 0 -screen-width 720 -screen-height 1280 -logFile "$PWD/Artifacts/mobile-profile.log"
```

Nếu chủ máy đã chọn cập nhật tại chỗ bản Slime Compare và đã ký đúng profile tương ứng, đặt `ABYSS_SLIME_SLOT=1` khi gọi script đo. Biến này chỉ chọn ứng dụng thử để mở và đọc log. Lệnh build chuẩn vẫn xuất ID mới riêng. Không dùng bản thử này thay cho ứng dụng đang phát hành.
