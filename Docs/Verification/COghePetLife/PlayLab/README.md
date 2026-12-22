# COghe · Play Lab

17/12/2026 · Bản thử bốn mini game trên nhánh Pet Life. Mở COghe để chọn ngay một trò. Chạm vào bé ở sảnh để nghe bé trả lời. Nốt nhạc bật tắt cả hiệu ứng và nhạc. Nút Pause mở Continue, Restart và All games. Sau khi thắng có thể chơi lại với bố cục biến thể hoặc chuyển trò.

![Sảnh chọn bốn trò](menu.png)

| [Sức mạnh · Smash Lab](../../../LevelDesign/COghe/PetSmashLab/README.md) | [Linh hoạt · Candy Vault](../../../LevelDesign/COghe/PetCandyVault/README.md) |
|---|---|
| ![Phá giáp](game-0-436.png) | ![Ngắm trước khi thả](game-1-10.png) |
| Chọn cột, kéo xuống để nén COghe. Kéo xa hơn rồi thả để phá nhiều tầng. Thử kích hoạt ô cam trước và canh tia sáng ở đợt cuối. | Đặt ngón ở vùng chơi, kéo ngược hướng viên kẹo và nhả. Canh đường chấm xuyên vòng, dùng tường và trống nảy để ghi thêm điểm. |

| [Sáng tạo · Living Bridge](../../../LevelDesign/COghe/PetLivingBridge/README.md) | [Sức bền · Bubble Dive](../../../LevelDesign/COghe/PetBubbleDive/README.md) |
|---|---|
| ![Uốn tua qua vòng](game-2-141.png) | ![Luồn khe](game-3-436.png) |
| Kéo từ COghe qua sao, dùng vòng tím để tránh gai rồi nối tới kẹo. Có thể chạm từng điểm. Kẹo sẽ lăn theo tua xuống miệng bé. | Rê ngang để đổi làn, giữ tay để thu hẹp cơ thể khi qua khe. Nhả tay để bắt bong bóng dễ hơn ở đoạn rộng. Khi hết hơi, nghỉ rồi tiếp tục. |

![Kết quả và chơi lại](win-2.png)

## Thử cảm giác

Các trò chơi tự do không dùng năng lượng, không cộng XP hay vật phẩm. Kỷ lục giữ trong phiên. Nút Pet Life từ sảnh mở trò nuôi pet bình thường. Thoát hẳn và mở lại ứng dụng thử để quay về Play Lab. Bộ 31 bài gốc giữ nguyên. COghe dùng tạo hình 3D E0 và biến dạng theo động tác. Mỗi trò có mô phỏng riêng trong mặt phẳng, không dùng va chạm 32 hạt của phòng kính để tính điểm.

Khi thử lần đầu, xem có hiểu cách chạm trước khi đọc lời nhắc không. Sau khi chơi mỗi trò một lượt, quan sát trò nào tự muốn chơi thêm, lúc nào di chuyển hụt và âm nào lặp nhiều. Chưa có dữ liệu người chơi để xác nhận mức độ hấp dẫn.

## Phạm vi kiểm tra

Ảnh ở trên lấy từ Unity macOS với khung dọc mô phỏng. Kiểm tra 384 đường chơi ở 13, 15, 30, 60, 90 và 120 Hz, gồm 40 biến thể đầu vào Candy Vault và 8 cho từng trò còn lại. Chạy bốn luồng đầy đủ với điều khiển mô phỏng trên từng tỷ lệ 430 × 932 và 768 × 1024. Có kiểm tra ngắt thao tác, tạm dừng, chơi lại, chuyển trò, điểm, không trừ năng lượng và tắt bật âm. Tần số thử là nhịp đưa lệnh mô phỏng. Không suy ra FPS iPhone từ các số đó.

Đã kiểm tra 27 clip hiệu ứng, giọng và âm nhạc cụ trong tài nguyên iOS, kiểm tra clip nạp được và phát lệnh đúng lúc trong player. Bài tự động tắt tiếng đầu ra. Mức âm trên loa máy, cảm giác vuốt, mức độ dễ hiểu và độ thích thú cần chơi trực tiếp.

Bản iPhone 13 Pro Max **2026121706**, Release. Đã xác minh chữ ký, gỡ bản thử cũ, kiểm tra ứng dụng đã được gỡ, cài mới và kiểm tra không còn tệp tiến độ trong Documents trước khi mở. Không đưa dữ liệu riêng của thiết bị vào báo cáo.

[Kết quả](checks.txt) · [Mã nguồn](../../../../Studies/PetLife/Assets/Arcade)

```sh
python3 -B Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh arcade
open -n Builds/COghePetLife/COghe.app --args -pet-arcade
python3 -B Tools/build-pet-life.py --ios --arcade-lab --ios-folder COghe-PlayLab-iOS
```

Lệnh cuối xuất dự án Xcode. Định danh và chữ ký cho thiết bị thử được cấu hình trong bản xuất cục bộ. Các bản game thường không dùng cờ Play Lab.
