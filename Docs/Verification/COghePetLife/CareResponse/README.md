# Chăm sóc và biến hình

**[Xem hai lần tiến hoá E0 → E1 và E9 → E10](emergence.mp4)** · [Hình thái E10](molt-E10-195.png)

Sau khi vỏ trứng vỡ, COghe vươn lên với hình dạng cũ rồi cuộn lại thành một giọt chất lỏng. Hai hình thái dùng chung lõi 32 hạt ở giữa chuyển động. Cơ thể mới mở dần từ dưới lên, bật lên, đáp đất và chào người chơi. Máy quay hạ thấp, đổi hướng quan sát và trở về chính diện. Cảnh kéo dài 9,3 giây, có thể bỏ qua hoặc xem lại trong album. Chế độ giảm chuyển động giữ góc nhìn ổn định.

Video ghép hai đoạn nguyên tốc độ từ 3.930 khung hình của bản Unity macOS chạy qua 10 lần tiến hoá. Phần xem thử gồm 652 khung hình ở 430 × 932, 30 hình/giây, dài 21,73 giây tính cả bảng kết quả. Âm thanh được ghép lại từ 26 tín hiệu của game theo thời điểm ghi trong log.

## Quan sát khi chăm COghe

| Tình huống | Kết quả trên bản thử |
| --- | --- |
| [Vuốt ve tại Home](e0-happy.png) | COghe nhắm mắt, cười và nhận 20 điểm vui. Camera lùi nhẹ để có thêm chỗ bò qua lại. |
| [Ăn táo](meal-0.png) | Mức no từ 40 lên 75. Số +35 nằm sát trên đầu, tách khỏi XP trên thanh thông báo. |
| [Tắm xong](clean-0-40.png) | COghe sạch bóng. Khi còn thiếu 30 điểm, bảng báo đúng 30. |
| [Phơi nắng](solar-gain.png) | Năng lượng tăng thêm 30. Số điểm né vùng sáng đang di chuyển. |
| [Phòng ngủ](pod.png) | Chạm giường hoặc nút Sleep một lần để ngủ. Người chơi vẫn có thể kéo chăn. |

Ở mức no từ 90 trở lên, COghe nhận thêm ba món, phồng bụng sau mỗi lần ăn rồi lắc đầu khi được mời món thứ tư. Món trả phí trừ Drops khi được ăn. Ba món thêm không cho điểm no, XP hay lợi thế tiến hoá. Lượt bị từ chối giữ nguyên ví. Số lần ăn thêm được lưu qua lần mở game tiếp theo trong dữ liệu phiên bản 13 và đặt lại khi COghe ăn bữa tiếp theo dưới ngưỡng no.

## Xác minh

- Ba bộ kiểm thử `PetLife.sh`, `PetCareHistory.sh` và `PetCampaign.sh` lần lượt đạt 202.399, 403 và 11.854 kiểm tra. Có kiểm tra lưu giữa các bữa ăn, hoàn tác khi lỗi ghi, đọc dữ liệu cũ và tiếp tục phòng nước.
- Trên bản macOS dùng hồ sơ tạm, `motionchecks` kiểm tra 10 lần biến hình, thứ tự hình cũ và mới, hai góc máy, bỏ qua, xem lại, chế độ giảm chuyển động, sáu loại đồ ăn và giới hạn ăn thêm. `roam-checks` kiểm tra biểu cảm vui và số điểm khi vuốt ve. `wash-checks` kiểm tra tắm. `growth-reel` chạy đủ E0–E10.
- Các lượt kiểm tra bổ sung gồm `pet-days`, `rhythm`, `toy-checks` với 27 lượt tương tác, `orbit-checks` với 504 góc nhìn và `memories` với 1.056 góc nhìn. Cần đánh giá cảm giác chạm và âm lượng trên thiết bị thật riêng.

Sau khi dựng bản macOS bằng `python3 Tools/build-pet-life.py`, có thể tạo lại đoạn xem thử từ gốc kho mã.

```sh
out="$PWD/Artifacts/PetLifeRuns/growth-reel"
mkdir -p "$out"
PET_QA="$out" Builds/COghePetLife/COghe.app/Contents/MacOS/COghe \
    -screen-fullscreen 0 -screen-width 430 -screen-height 932 -logFile "$out.log"
python3 Tools/Tests/PetMotion.py emergence
```
